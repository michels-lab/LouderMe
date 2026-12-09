package com.michelslab.louderme.update

import android.app.Activity
import android.app.PendingIntent
import android.content.Intent
import android.content.pm.PackageInstaller
import android.content.pm.PackageManager
import android.net.Uri
import android.os.Build
import android.os.Handler
import android.os.Looper
import android.provider.Settings
import com.michelslab.louderme.BuildConfig
import java.io.File
import java.net.HttpURLConnection
import java.net.URL
import java.security.MessageDigest
import java.util.concurrent.Executors
import java.util.concurrent.atomic.AtomicBoolean

class DirectUpdateController(
    private val activity: Activity,
    private val onStatusChanged: (UpdateStatus) -> Unit,
) {
    private val mainHandler = Handler(
        Looper.getMainLooper()
    )
    private val closed = AtomicBoolean(false)
    private val checkInFlight = AtomicBoolean(false)

    private fun submit(operation: () -> Unit) {
        if (closed.get() || !checkInFlight.compareAndSet(false, true)) return
        executor.execute {
            try {
                if (!closed.get()) operation()
            } catch (error: Exception) {
                postStatus(UpdateStatus.Error(error.message ?: error::class.java.simpleName))
            } finally {
                checkInFlight.set(false)
            }
        }
    }

    @Volatile
    private var pendingManifest:
        DirectUpdateManifest? = null

    fun checkForUpdates(allowAutomaticPrompt: Boolean) = submit {
        postStatus(UpdateStatus.Checking)
        val manifest = fetchManifest()
        requireActive()
        if (manifest.versionCode <= BuildConfig.VERSION_CODE.toLong()) {
            clearStaleCandidate()
            postStatus(UpdateStatus.UpToDate)
            return@submit
        }
        pendingManifest = manifest
        postStatus(UpdateStatus.UpdateAvailable(manifest.versionName, "Michel's Lab Direct"))
        if (allowAutomaticPrompt) {
            val cache = loadCachedManifest()
            val matching = cache != null && cache.versionCode == manifest.versionCode &&
                cache.sha256.equals(manifest.sha256, true) && cachedApk(manifest).exists() &&
                runCatching { verifyCandidate(manifest, cachedApk(manifest)) }.isSuccess
            val pending = activity.packageManager.packageInstaller.mySessions.any {
                it.appPackageName == activity.packageName
            }
            when (VerifiedApkTransfer.autoAction(matching, pending)) {
                AutoUpdateAction.INSTALL_IN_PROGRESS -> postStatus(UpdateStatus.Installing(manifest.versionName))
                AutoUpdateAction.CACHE_READY -> postStatus(
                    if (activity.packageManager.canRequestPackageInstalls())
                        UpdateStatus.ReadyToInstall(manifest.versionName)
                    else UpdateStatus.InstallPermissionRequired(manifest.versionName))
                AutoUpdateAction.DOWNLOAD_NEW -> downloadCandidate(manifest, autoInstall = true)
            }
        }
    }

    fun installAvailableUpdate() = submit {
        val cached = loadCachedManifest()
        val manifest = pendingManifest ?: fetchManifest()
        requireActive()
        if (manifest.versionCode <= BuildConfig.VERSION_CODE.toLong()) {
            clearStaleCandidate()
            postStatus(UpdateStatus.UpToDate)
            return@submit
        }
        if (cached != null && cached.versionCode == manifest.versionCode &&
            cached.sha256.equals(manifest.sha256, true) && cachedApk(manifest).exists()) {
            val file = cachedApk(manifest)
            if (runCatching { verifyCandidate(manifest, file) }.isSuccess) {
                installVerifiedCandidate(manifest, file)
                return@submit
            }
        }
        pendingManifest = manifest
        downloadCandidate(manifest, autoInstall = true)
    }

    fun resumeInterruptedUpdate() = submit {
        val prefs = activity.getSharedPreferences(UpdateInstallReceiver.PREFS, Activity.MODE_PRIVATE)
        val result = runCatching { prefs.getString(UpdateInstallReceiver.KEY_LAST_INSTALL_RESULT, null) }.getOrNull()
        if (!result.isNullOrBlank()) {
            prefs.edit().remove(UpdateInstallReceiver.KEY_LAST_INSTALL_RESULT).apply()
            if (result == "Update installed successfully.") postStatus(UpdateStatus.UpToDate)
            else {
                postStatus(UpdateStatus.Error(result))
                return@submit
            }
        }
        val cached = loadCachedManifest() ?: return@submit
        if (cached.versionCode <= BuildConfig.VERSION_CODE.toLong() || !cachedApk(cached).exists()) {
            clearStaleCandidate()
            return@submit
        }
        verifyCandidate(cached, cachedApk(cached))
        if (activity.packageManager.packageInstaller.mySessions.any { it.appPackageName == activity.packageName }) {
            postStatus(UpdateStatus.Installing(cached.versionName))
            return@submit
        }
        // Returning from Settings/cancellation is not a new install request.
        postStatus(if (activity.packageManager.canRequestPackageInstalls())
            UpdateStatus.ReadyToInstall(cached.versionName)
            else UpdateStatus.InstallPermissionRequired(cached.versionName))
    }

    fun shutdown() {
        closed.set(true)
    }

    private fun fetchManifest(): DirectUpdateManifest =
        fetchManifestAt(DirectUpdateConfig.MANIFEST_URL)

    private fun fetchManifestAt(
        feedUrl: String,
    ): DirectUpdateManifest {
        val connection =
            (
                URL(feedUrl).openConnection()
                    as HttpURLConnection
                ).apply {
                    requestMethod = "GET"
                    instanceFollowRedirects = false
                    connectTimeout =
                        DirectUpdateConfig
                            .HTTP_CONNECT_TIMEOUT_MS
                    readTimeout =
                        DirectUpdateConfig
                            .HTTP_READ_TIMEOUT_MS
                    setRequestProperty(
                        "User-Agent",
                        "LouderMe/" +
                            BuildConfig.VERSION_NAME,
                    )
                }

        return try {
            val code = connection.responseCode

            if (code !in 200..299) {
                error(
                    "Update feed returned HTTP " +
                        code
                )
            }

            val body = connection.inputStream.use { input ->
                val bytes = java.io.ByteArrayOutputStream()
                val buffer = ByteArray(4096)
                while (true) {
                    requireActive()
                    val count = input.read(buffer)
                    if (count < 0) break
                    require(bytes.size() + count <= 64 * 1024) { "Update manifest exceeds size limit." }
                    bytes.write(buffer, 0, count)
                }
                bytes.toString("UTF-8")
            }

            DirectUpdateManifest.fromJson(body)
        } finally {
            connection.disconnect()
        }
    }

    private fun downloadCandidate(
        manifest: DirectUpdateManifest,
        autoInstall: Boolean,
    ) {
        manifest.requireTrustedPublisher()
        if (
            manifest.apkUrl.isBlank() ||
            manifest.sha256.isBlank()
        ) {
            error(
                "Update feed is missing APK URL " +
                    "or checksum."
            )
        }

        require(manifest.versionCode > BuildConfig.VERSION_CODE.toLong()) { "Update is not newer." }
        val file = targetApk(manifest)
        requireNotNull(file.parentFile).mkdirs()

        val connection = openAssetConnection(manifest.apkUrl)
        try {
            require(connection.responseCode == 200) { "APK download returned HTTP ${connection.responseCode}" }
            connection.inputStream.use { input ->
                VerifiedApkTransfer.save(input, file, connection.contentLengthLong,
                    manifest.sha256, ::requireActive,
                    { percent -> postStatus(UpdateStatus.Downloading(manifest.versionName, percent)) },
                    { candidate -> verifyCandidate(manifest, candidate) })
            }
            // Publish the new cache pointer only after the complete APK is
            // verified. The previous version remains intact if commit fails.
            requireActive()
            saveCachedManifest(manifest)
            pruneOwnedCacheExcept(file)
        } finally {
            connection.disconnect()
        }

        postStatus(
            UpdateStatus.ReadyToInstall(
                manifest.versionName
            )
        )

        if (autoInstall) {
            installVerifiedCandidate(
                manifest,
                file,
            )
        }
    }

    private fun requireActive() {
        check(!closed.get() && !Thread.currentThread().isInterrupted) { "Update operation cancelled." }
    }

    private fun openAssetConnection(initial: String): HttpURLConnection {
        var current = initial
        repeat(6) {
            requireActive()
            val url = URL(current)
            require(url.protocol == "https" && url.port == -1 && url.userInfo == null &&
                (current == initial || url.host in setOf("release-assets.githubusercontent.com", "objects.githubusercontent.com"))) {
                "APK redirect left the official GitHub asset hosts."
            }
            val connection = (url.openConnection() as HttpURLConnection).apply {
                requestMethod = "GET"
                instanceFollowRedirects = false
                connectTimeout = DirectUpdateConfig.HTTP_CONNECT_TIMEOUT_MS
                readTimeout = DirectUpdateConfig.HTTP_READ_TIMEOUT_MS
                setRequestProperty("User-Agent", "LouderMe/" + BuildConfig.VERSION_NAME)
            }
            try {
                if (connection.responseCode !in listOf(301, 302, 303, 307, 308)) return connection
                val next = connection.getHeaderField("Location") ?: error("APK redirect missing location.")
                current = URL(url, next).toString()
            } catch (error: Exception) {
                connection.disconnect()
                throw error
            }
            connection.disconnect()
        }
        error("APK redirect limit exceeded.")
    }

    private fun verifyAndInstall(
        manifest: DirectUpdateManifest,
        file: File,
    ) {
        verifyCandidate(
            manifest,
            file,
        )

        installVerifiedCandidate(
            manifest,
            file,
        )
    }

    private fun verifyCandidate(
        manifest: DirectUpdateManifest,
        file: File,
    ) {
        manifest.requireTrustedPublisher()
        require(file.isFile && file.length() in 1..VerifiedApkTransfer.MAX_BYTES) { "Invalid cached APK size." }
        val actualSha = sha256(file)

        if (
            !actualSha.equals(
                manifest.sha256,
                ignoreCase = true,
            )
        ) {
            file.delete()
            error(
                "Downloaded APK checksum does not " +
                    "match the official feed."
            )
        }

        @Suppress("DEPRECATION")
        val archiveInfo =
            activity.packageManager
                .getPackageArchiveInfo(
                    file.absolutePath,
                    PackageManager
                        .GET_SIGNING_CERTIFICATES,
                )
                ?: error(
                    "Android could not inspect " +
                        "the downloaded APK."
                )

        if (
            archiveInfo.packageName !=
            activity.packageName
        ) {
            file.delete()
            error(
                "Downloaded APK package ID does " +
                    "not match LouderMe."
            )
        }

        if (
            archiveInfo.longVersionCode != manifest.versionCode ||
            archiveInfo.versionName != manifest.versionName
        ) {
            file.delete()
            error(
                "Downloaded APK version does not " +
                    "match the update manifest."
            )
        }

        if (
            archiveInfo.longVersionCode <=
            BuildConfig.VERSION_CODE.toLong()
        ) {
            file.delete()
            error(
                "Downloaded APK is not newer than " +
                    "this installation."
            )
        }

        @Suppress("DEPRECATION")
        val ownInfo =
            activity.packageManager.getPackageInfo(
                activity.packageName,
                PackageManager
                    .GET_SIGNING_CERTIFICATES,
            )

        val ownSigners =
            signerFingerprints(
                ownInfo.signingInfo
            )

        val candidateSigners =
            signerFingerprints(
                archiveInfo.signingInfo
            )

        if (
            !VerifiedApkTransfer.sameCurrentSigners(ownSigners, candidateSigners)
        ) {
            file.delete()
            error(
                "Downloaded APK is not signed by " +
                    "this LouderMe release key."
            )
        }
    }

    private fun installVerifiedCandidate(
        manifest: DirectUpdateManifest,
        file: File,
    ) {
        requireActive()
        verifyCandidate(manifest, file)
        if (
            Build.VERSION.SDK_INT >= 26 &&
            !activity.packageManager
                .canRequestPackageInstalls()
        ) {
            postStatus(
                UpdateStatus
                    .InstallPermissionRequired(
                        manifest.versionName
                    )
            )

            mainHandler.post {
                if (closed.get() || activity.isFinishing || activity.isDestroyed) return@post
                activity.startActivity(
                    Intent(
                        Settings
                            .ACTION_MANAGE_UNKNOWN_APP_SOURCES,
                        Uri.parse(
                            "package:" +
                                activity.packageName
                        ),
                    )
                )
            }
            return
        }

        postStatus(
            UpdateStatus.Installing(
                manifest.versionName
            )
        )

        val packageInstaller =
            activity.packageManager
                .packageInstaller

        require(packageInstaller.mySessions.none { it.appPackageName == activity.packageName }) {
            "An installation session already exists. Finish or cancel it before retrying."
        }
        val params =
            PackageInstaller.SessionParams(
                PackageInstaller
                    .SessionParams
                    .MODE_FULL_INSTALL
            ).apply {
                setAppPackageName(
                    activity.packageName
                )
                setOriginatingUri(
                    Uri.parse(manifest.apkUrl)
                )
                if (Build.VERSION.SDK_INT >= 31) {
                    setRequireUserAction(PackageInstaller.SessionParams.USER_ACTION_REQUIRED)
                }

                if (
                    Build.VERSION.SDK_INT >= 33
                ) {
                    setPackageSource(
                        PackageInstaller
                            .PACKAGE_SOURCE_DOWNLOADED_FILE
                    )
                }
            }

        val sessionId =
            packageInstaller
                .createSession(params)

        var committed = false
        try {
        packageInstaller
            .openSession(sessionId)
            .use { session ->
                session.openWrite(
                    "base.apk",
                    0,
                    file.length(),
                ).use { output ->
                    file.inputStream().use { input ->
                        VerifiedApkTransfer.copyChecked(input, output, file.length(),
                            manifest.sha256, ::requireActive, {})
                    }

                    session.fsync(output)
                }

                val callbackIntent =
                    Intent(
                        activity,
                        UpdateInstallReceiver::class.java,
                    ).putExtra(
                        "version_name",
                        manifest.versionName,
                    )

                val pendingFlags =
                    PendingIntent
                        .FLAG_UPDATE_CURRENT or
                        if (
                            Build.VERSION.SDK_INT >= 31
                        ) {
                            PendingIntent.FLAG_MUTABLE
                        } else {
                            0
                        }

                val statusReceiver =
                    PendingIntent.getBroadcast(
                        activity,
                        sessionId,
                        callbackIntent,
                        pendingFlags,
                    )

                requireActive()
                session.commit(statusReceiver.intentSender)
                committed = true
            }
        } finally {
            if (!committed) runCatching { packageInstaller.abandonSession(sessionId) }
        }
    }

    private fun signerFingerprints(
        signingInfo:
            android.content.pm.SigningInfo?,
    ): Set<String> {
        if (signingInfo == null) {
            return emptySet()
        }

        val certificates = signingInfo.apkContentsSigners ?: return emptySet()

        return certificates
            .map { certificate ->
                val digest =
                    MessageDigest
                        .getInstance("SHA-256")
                        .digest(
                            certificate
                                .toByteArray()
                        )

                digest.joinToString("") {
                    "%02x".format(it)
                }
            }
            .toSet()
    }

    private fun sha256(
        file: File,
    ): String {
        val digest =
            MessageDigest.getInstance(
                "SHA-256"
            )

        file.inputStream().use { input ->
            val buffer =
                ByteArray(
                    DEFAULT_BUFFER_SIZE
                )

            while (true) {
                requireActive()
                val read =
                    input.read(buffer)

                if (read <= 0) {
                    break
                }

                digest.update(
                    buffer,
                    0,
                    read,
                )
            }
        }

        return digest.digest()
            .joinToString("") {
                "%02x".format(it)
            }
    }

    private fun cacheDirectory() = File(activity.filesDir, "updates")

    private fun targetApk(manifest: DirectUpdateManifest): File =
        File(cacheDirectory(), VerifiedApkTransfer.cacheName(manifest.versionCode, manifest.sha256))

    private fun cachedApk(manifest: DirectUpdateManifest): File {
        val target = targetApk(manifest)
        // Upgrade from the old fixed filename only after verifying its bytes.
        return if (target.exists()) target else File(cacheDirectory(), "louderme-update.apk")
    }

    private fun pruneOwnedCacheExcept(keep: File?) {
        cacheDirectory().listFiles()?.forEach { file ->
            if (file != keep && VerifiedApkTransfer.isOwnedCacheName(file.name) && file.isFile) file.delete()
        }
    }

    private fun saveCachedManifest(manifest: DirectUpdateManifest) {
        check(activity.getSharedPreferences(PREFS, Activity.MODE_PRIVATE).edit()
            .putLong(KEY_VERSION_CODE, manifest.versionCode)
            .putString(KEY_VERSION_NAME, manifest.versionName)
            .putString(KEY_APK_URL, manifest.apkUrl)
            .putString(KEY_SHA256, manifest.sha256)
            .putString(KEY_RELEASE_NOTES, manifest.releaseNotes)
            .commit()) { "Could not save verified update cache metadata." }
    }

    private fun loadCachedManifest(): DirectUpdateManifest? {
        val prefs = activity.getSharedPreferences(PREFS, Activity.MODE_PRIVATE)
        return runCatching {
            val versionCode = prefs.getLong(KEY_VERSION_CODE, -1L)
            if (versionCode <= 0L) return null
            DirectUpdateManifest(
                versionCode = versionCode,
                versionName = prefs.getString(KEY_VERSION_NAME, "").orEmpty(),
                apkUrl = prefs.getString(KEY_APK_URL, "").orEmpty(),
                sha256 = prefs.getString(KEY_SHA256, "").orEmpty(),
                releaseNotes = prefs.getString(KEY_RELEASE_NOTES, "").orEmpty(),
            ).also { it.requireTrustedPublisher() }
        }.getOrElse {
            // A corrupt preference must not permanently block a fresh check.
            prefs.edit().clear().commit()
            null
        }
    }

    private fun clearStaleCandidate() {
        val prefs = activity.getSharedPreferences(PREFS, Activity.MODE_PRIVATE)
        if (prefs.edit().clear().commit()) pruneOwnedCacheExcept(null)
        pendingManifest = null
    }

    private fun postStatus(
        status: UpdateStatus,
    ) {
        mainHandler.post {
            if (!closed.get() && !activity.isDestroyed) onStatusChanged(status)
        }
    }

    companion object {
        // One cache writer across Activity recreation; a closed instance
        // cannot post UI or commit another install session.
        private val executor = Executors.newSingleThreadExecutor()
        private const val PREFS =
            "louderme_direct_update_cache"

        private const val KEY_VERSION_CODE =
            "version_code"
        private const val KEY_VERSION_NAME =
            "version_name"
        private const val KEY_APK_URL =
            "apk_url"
        private const val KEY_SHA256 =
            "sha256"
        private const val KEY_RELEASE_NOTES =
            "release_notes"
    }
}

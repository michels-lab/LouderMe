package com.michelslab.louderme.update

import org.junit.Assert.*
import org.junit.Test
import java.io.ByteArrayOutputStream
import java.io.File
import java.security.MessageDigest

class VerifiedApkTransferTest {
    private val good = byteArrayOf(1, 2, 3, 4)
    private val hash = MessageDigest.getInstance("SHA-256").digest(good).joinToString("") { "%02x".format(it) }
    private fun reject(block: () -> Unit) {
        try { block(); fail("Unsafe transfer accepted") } catch (_: IllegalArgumentException) {}
    }

    @Test fun failedTransferPreservesPriorCandidate() {
        val dir = java.nio.file.Files.createTempDirectory("louderme-transfer").toFile()
        try {
            val target = File(dir, "candidate.apk")
            target.writeBytes(byteArrayOf(9))
            for ((data, length) in listOf(good to 3L, good to 5L, byteArrayOf(9) to 1L,
                good to (VerifiedApkTransfer.MAX_BYTES + 1), byteArrayOf() to -1L)) {
                reject { VerifiedApkTransfer.save(data.inputStream(), target, length, hash, {}, {}, {}) }
                assertArrayEquals(byteArrayOf(9), target.readBytes())
                assertEquals(listOf("candidate.apk"), dir.list()!!.toList())
            }
            reject { VerifiedApkTransfer.save(good.inputStream(), target, 4, hash, {}, {},
                { throw IllegalArgumentException("wrong archive identity") }) }
            assertArrayEquals(byteArrayOf(9), target.readBytes())
            reject { VerifiedApkTransfer.save(good.inputStream(), target, 4, hash,
                { throw IllegalArgumentException("cancelled") }, {}, {}) }
            assertArrayEquals(byteArrayOf(9), target.readBytes())
            val progress = mutableListOf<Int>()
            VerifiedApkTransfer.save(good.inputStream(), target, 4, hash, {}, { progress += it }, {})
            assertArrayEquals(good, target.readBytes())
            assertEquals(100, progress.last())
            assertEquals(listOf("candidate.apk"), dir.list()!!.toList())
        } finally { dir.deleteRecursively() }
    }

    @Test fun installerSessionCopyRejectsChangedBytesAndSignerIntersection() {
        reject { VerifiedApkTransfer.copyChecked(byteArrayOf(4,3,2,1).inputStream(),
            ByteArrayOutputStream(), 4, hash, {}, {}) }
        assertTrue(VerifiedApkTransfer.sameCurrentSigners(setOf("A"), setOf("A")))
        assertFalse(VerifiedApkTransfer.sameCurrentSigners(setOf("A"), setOf("A", "B")))
        assertFalse(VerifiedApkTransfer.sameCurrentSigners(emptySet(), emptySet()))
        assertFalse(VerifiedApkTransfer.sameCurrentSigners(setOf("A","B"), setOf("B","C")))
    }
    @Test fun versionAndDigestAddressSeparateCacheCandidates() {
        val old = VerifiedApkTransfer.cacheName(16, hash)
        val next = VerifiedApkTransfer.cacheName(17, hash)
        assertNotEquals(old, next)
        assertNotEquals(old, VerifiedApkTransfer.cacheName(16, "f".repeat(64)))
        assertEquals(old, VerifiedApkTransfer.cacheName(16, hash.uppercase()))
        assertTrue(VerifiedApkTransfer.isOwnedCacheName(old))
        assertTrue(VerifiedApkTransfer.isOwnedCacheName("louderme-update.apk"))
        assertFalse(VerifiedApkTransfer.isOwnedCacheName("other-app.apk"))
        assertFalse(VerifiedApkTransfer.isOwnedCacheName("../" + old))
        reject { VerifiedApkTransfer.cacheName(-1, hash) }
        reject { VerifiedApkTransfer.cacheName(16, "../../invalid") }
    }
    @Test fun automaticCheckDoesNotReopenCachedOrPendingInstall() {
        assertEquals(AutoUpdateAction.DOWNLOAD_NEW, VerifiedApkTransfer.autoAction(false, false))
        assertEquals(AutoUpdateAction.CACHE_READY, VerifiedApkTransfer.autoAction(true, false))
        assertEquals(AutoUpdateAction.INSTALL_IN_PROGRESS, VerifiedApkTransfer.autoAction(true, true))
        assertEquals(AutoUpdateAction.INSTALL_IN_PROGRESS, VerifiedApkTransfer.autoAction(false, true))
    }
}

#!/usr/bin/env bash
# Exact-artifact, disposable emulator only. Never invoke on an owner's phone.
set -euo pipefail
[[ "${GITHUB_ACTIONS:-}" == true ]]
[[ "${GITHUB_SHA:-}" =~ ^[0-9a-fA-F]{40}$ ]]
mapfile -t DEVICES < <(adb devices | awk 'NR>1 && NF {print $1}')
[[ "${#DEVICES[@]}" -eq 1 && "${DEVICES[0]}" =~ ^emulator-[0-9]+$ ]]
export ANDROID_SERIAL="${DEVICES[0]}"
[[ "$(adb shell getprop ro.kernel.qemu | tr -d '\r')" == 1 ]]
PKG=com.michelslab.louderme
RUNNER=com.michelslab.louderme.test/com.michelslab.louderme.qa.PreferencePersistenceInstrumentation
mapfile -t APKS < <(find visual-input -type f -name '*sideload-debug.apk')
[[ "${#APKS[@]}" -eq 1 ]]
APK="${APKS[0]}"
TEST=persistence-input/louderme-persistence-test.apk
test -s "$APK" && test -s "$TEST"
# The earlier installed UI capture already installed this exact debug APK.
mapfile -t INSTALLED < <(adb shell pm path "$PKG" | tr -d '\r' | sed -n 's/^package://p')
[[ "${#INSTALLED[@]}" -eq 1 ]]
EXPECTED="$(sha256sum "$APK" | awk '{print $1}')"
ACTUAL="$(adb exec-out cat "${INSTALLED[0]}" | sha256sum | awk '{print $1}')"
[[ "$EXPECTED" == "$ACTUAL" ]]
OUT=artifacts/persistence/android
mkdir -p "$OUT"
printf 'source_sha=%s\ninstalled_apk_sha256=%s\ntest_apk_sha256=%s\n' \
  "$GITHUB_SHA" "$ACTUAL" "$(sha256sum "$TEST" | awk '{print $1}')" > "$OUT/provenance.txt"
adb install -r "$TEST"
for PHASE in seed clean remove recover interrupt rollback import verify; do
  adb shell am force-stop "$PKG"
  adb shell am instrument -w -e phase "$PHASE" "$RUNNER" | tee "$OUT/$PHASE.txt"
  grep -Fx "INSTRUMENTATION_RESULT: persistence=PASS:$PHASE" "$OUT/$PHASE.txt"
  grep -Fx "INSTRUMENTATION_CODE: -1" "$OUT/$PHASE.txt"
done
adb shell am force-stop "$PKG"
echo 'ANDROID_PREFERENCES_CACHE_AND_RELAUNCH_PASS'
echo 'ANDROID_PREFERENCES_GENERATIONS_IMPORT_ROLLBACK_PASS'

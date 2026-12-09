package com.michelslab.louderme.audio

/** Vendor setters may throw. Do not apply requested gain until the
 * protection profile (including explicit disable) has been configured.
 * Caller releases the effect on failure; this is not acoustic verification.
 */
internal object DynamicsGainTransition {
    fun apply(percent: Int, setGainDb: (Float) -> Unit,
              setProtection: (PeakProtectionProfile) -> Unit) {
        setGainDb(0f)
        setProtection(PeakProtectionPolicy.forPercent(percent))
        setGainDb(BoostLevelPolicy.targetGainDb(percent).toFloat())
    }
}

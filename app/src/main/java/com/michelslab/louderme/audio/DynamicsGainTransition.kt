package com.michelslab.louderme.audio

/** Vendor setters may throw. Do not apply requested gain until the
 * protection profile (including explicit disable) has been configured.
 * Caller releases the effect on failure; this is not acoustic verification.
 */
internal object DynamicsGainTransition {
    fun apply(percent: Int, setGainDb: (Float) -> Unit,
              setProtection: (PeakProtectionProfile) -> Unit) {
        require(percent in BoostLevelPolicy.MIN_PERCENT..BoostLevelPolicy.MAX_PERCENT)
        setGainDb(0f)
        setProtection(PeakProtectionPolicy.forPercent(percent))
        setGainDb(BoostLevelPolicy.targetGainDb(percent).toFloat())
    }
}

package com.michelslab.louderme.audio

import kotlin.math.roundToInt

internal data class EqualizerBandAssignment(
    val band: Int,
    val millibels: Int,
    val requestedHz: List<Int>,
)

/** A complete plan before hardware writes. Unmapped bands are neutral,
 * not stale gains from a previous preset or vendor default.
 */
internal object EqualizerBandPlan {
    fun build(bandCount: Int, minMb: Int, maxMb: Int,
              gainsDb: List<Float>, mappedBands: List<Int>): List<EqualizerBandAssignment> {
        require(bandCount in 1..256 && minMb in Short.MIN_VALUE.toInt()..0 &&
            maxMb in 0..Short.MAX_VALUE.toInt()) { "Invalid device EQ layout" }
        require(mappedBands.size == EqualizerPresets.frequenciesHz.size &&
            mappedBands.all { it in 0 until bandCount }) { "Invalid device band mapping" }
        val desired = EqualizerPresets.sanitize(gainsDb)
        return List(bandCount) { band ->
            val indices = mappedBands.indices.filter { mappedBands[it] == band }
            val millibels = if (indices.isEmpty()) 0 else
                (indices.map { desired[it] }.average() * 100).roundToInt().coerceIn(minMb, maxMb)
            EqualizerBandAssignment(band, millibels, indices.map { EqualizerPresets.frequenciesHz[it] })
        }
    }
}

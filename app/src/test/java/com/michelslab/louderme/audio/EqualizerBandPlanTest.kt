package com.michelslab.louderme.audio

import org.junit.Assert.*
import org.junit.Test

class EqualizerBandPlanTest {
    @Test fun everyDeviceBandHasAnAssignmentAndUnmappedBandsAreNeutral() {
        val plan = EqualizerBandPlan.build(5, -500, 500,
            listOf(10f, 4f, -2f, -2f, 0f, 4f, 8f),
            listOf(0, 0, 1, 1, 3, 4, 4))
        assertEquals(listOf(0, 1, 2, 3, 4), plan.map { it.band })
        assertEquals(listOf(500, -200, 0, 0, 500), plan.map { it.millibels })
        assertEquals(listOf(60, 150), plan[0].requestedHz)
        assertTrue(plan[2].requestedHz.isEmpty())
    }

    @Test fun invalidLayoutsAreRejectedBeforeAnyDeviceWrite() {
        val gains = List(7) { 0f }
        fun reject(block: () -> Unit) {
            try { block(); fail("Unsafe mapping accepted") }
            catch (_: IllegalArgumentException) {}
        }
        reject { EqualizerBandPlan.build(0, -500, 500, gains, List(7) { 0 }) }
        reject { EqualizerBandPlan.build(5, 100, 500, gains, List(7) { 0 }) }
        reject { EqualizerBandPlan.build(5, -500, 500, gains, List(6) { 0 }) }
        reject { EqualizerBandPlan.build(5, -500, 500, gains, List(7) { 5 }) }
        reject { EqualizerBandPlan.build(5, -500, 500, gains, List(7) { -1 }) }
    }
}

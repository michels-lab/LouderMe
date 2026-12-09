package com.michelslab.louderme.audio

import org.junit.Assert.*
import org.junit.Test

class DynamicsGainTransitionTest {
    @Test fun highGainIsAppliedOnlyAfterLimiterConfiguration() {
        for (level in listOf(175, 225, 250, 275, 300)) {
            val calls = mutableListOf<String>()
            DynamicsGainTransition.apply(level,
                { calls += "gain:$it" },
                { calls += "limiter:${it.enabled}:${it.label}" })
            assertEquals("gain:0.0", calls[0])
            assertTrue(calls[1].startsWith("limiter:true:"))
            assertEquals("gain:${BoostLevelPolicy.targetGainDb(level).toFloat()}", calls[2])
        }
    }

    @Test fun failedLimiterNeverRaisesGainAndLoweringExplicitlyDisablesLimiter() {
        val gains = mutableListOf<Float>()
        try {
            DynamicsGainTransition.apply(300, { gains += it },
                { throw IllegalStateException("vendor rejected limiter") })
            fail("Expected vendor failure")
        } catch (_: IllegalStateException) {}
        assertEquals(listOf(0f), gains)
        val enabled = mutableListOf<Boolean>()
        DynamicsGainTransition.apply(300, {}, { enabled += it.enabled })
        DynamicsGainTransition.apply(150, {}, { enabled += it.enabled })
        assertEquals(listOf(true, false), enabled)
    }
    @Test fun invalidGainDoesNotTouchEffect() {
        var calls = 0
        try {
            DynamicsGainTransition.apply(999, { calls++ }, { calls++ })
            fail("Invalid gain accepted")
        } catch (_: IllegalArgumentException) {}
        assertEquals(0, calls)
    }
}

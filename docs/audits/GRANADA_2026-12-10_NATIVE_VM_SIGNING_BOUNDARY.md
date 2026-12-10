# Granada 2026-12-10 — native VM signing boundary

Base: 601e0e79742df5a09bb8bfd9b2c63d10e60c422f. Windows-first, native audio owner request. Separate scope from #214 (bridge/session and A/B); no overlapping implementation paths. Unsigned WDK artifact is not a production driver.

Findings: bind ZIP checksum and parsing to one read-only handle; enforce expansion budget and exact entry length; reject non-Boolean lab flags. Verify trusted Microsoft Authenticode and executable metadata for SignTool, reuse bounded owned-process runner and compare executable digest after use. Stage privately, verify package, move to new output without replacement. These guards are not proof against every privileged filesystem race.

Tests: existing device-free catalog guard gains SDK identity negatives, re-sealed non-Boolean manifest and source wiring checks. Hosted exact-head PowerShell CI required. No actual signing, driver installation, audio endpoint or VM accessed. Production signing and physical acceptance pending. No release or independent agent run. Progress 33% (4/12) unchanged.

Reentry: verify exact catalog/WDK/native workflow results, merge drift and independent review. Verify real SDK signing/staging in an authorized disposable VM before physical claims.

## Follow-through

Predecessor e1a4ee7 catalog trust CI 48566331821 succeeded; no transfer to the new SHA. Bind the separate signing extraction to the same approved archive digest and handle, reuse the bounded reader and add actual synthetic staging collision plus exact driver byte fixtures. No certificate or VM exercised.

# Build the owned DSP from this exact source before normal-product packaging.
$ErrorActionPreference = 'Stop'
$build = Join-Path $PWD 'desktop/artifacts/native-direct-build'
cmake -S native/audio-engine -B $build -A x64 -DBUILD_TESTING=ON -DCMAKE_MSVC_RUNTIME_LIBRARY=MultiThreaded
if ($LASTEXITCODE -ne 0) { throw 'Native direct DSP configure failed.' }
cmake --build $build --config Release --parallel
if ($LASTEXITCODE -ne 0) { throw 'Native direct DSP build failed.' }
ctest --test-dir $build -C Release --output-on-failure
if ($LASTEXITCODE -ne 0) { throw 'Native direct C++ PCM/ABI tests failed.' }
$files = @(Get-ChildItem -LiteralPath $build -Filter louderme_audio_c.dll -File -Recurse)
if ($files.Count -ne 1) { throw 'Exactly one compiled native DSP library expected.' }
if (-not $env:GITHUB_ENV) { throw 'Native direct build must export its exact library to CI.' }
"NativeDspLibrary=$($files[0].FullName)" | Out-File -FilePath $env:GITHUB_ENV -Append -Encoding utf8
Write-Host "Native C++ library built; SHA256 $((Get-FileHash -LiteralPath $files[0].FullName -Algorithm SHA256).Hash)"

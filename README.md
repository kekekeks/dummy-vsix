# DummyVsix

A minimal Visual Studio (VSSDK) extension that exists only to produce a `.vsix`
build artifact for CI demonstrations. The extension does nothing — it registers
an empty `AsyncPackage`.

## CI

`.github/workflows/build.yml` builds the extension on a `windows-latest` GitHub
runner (which ships with Visual Studio 2022 and MSBuild). The VSSDK build tooling
is supplied entirely by the `Microsoft.VSSDK.BuildTools` NuGet package, so no
extra workload install is required.

The resulting `DummyVsix.vsix` is published as a workflow artifact named
**DummyVsix**. Trigger it via push to `main` or the **Run workflow** button
(`workflow_dispatch`), then download the artifact from the run summary.

## Local build

```pwsh
nuget restore DummyVsix.sln
msbuild DummyVsix.sln /p:Configuration=Release /p:DeployExtension=false
```

Output: `bin/Release/DummyVsix.vsix`.

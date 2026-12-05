# SkyCD.Plugin.Feature.Translation

Adds the **Translations** provider to SkyCD 3.0. GenDesc uses it to translate generated
descriptions, and the plugin contributes the **Translations** page to **Options → Plugins**.

Install **Translation** from **Options → Plugins → Browse** and restart SkyCD.

## Build

The plugin uses the host-supplied `SkyCD.UI` assembly, so a SkyCD checkout must be available
at `.host/SkyCD` or through the `SkyCDHostRoot` MSBuild property. The translation contracts
(`SkyCD.Plugin.Feature.Translation.Contracts`) live in `src/` beside the plugin. Install the
.NET 10 SDK and configure the SkyCD GitHub Packages source with a credential that has
`read:packages` access.

```sh
git clone https://github.com/SkyCD/SkyCD .host/SkyCD
dotnet restore src/SkyCD.Plugin.Feature.Translation/SkyCD.Plugin.Feature.Translation.csproj --locked-mode
dotnet pack src/SkyCD.Plugin.Feature.Translation/SkyCD.Plugin.Feature.Translation.csproj -c Release --no-restore
```

## Standalone tests

~~~sh
dotnet test tests/SkyCD.Plugin.Feature.Translation.Tests/SkyCD.Plugin.Feature.Translation.Tests.csproj -c Release
~~~

## Host integration tests

The **SkyCD host integration** workflow runs on pull requests and can also be started from the
Actions tab. It builds this checkout and runs the corresponding SkyCD host tests.

To run locally, check out SkyCD beside this repository. From this repository:

```sh
pwsh -File ../SkyCD/tools/scripts/ci/test-standalone-plugin.ps1 -PluginProject src/SkyCD.Plugin.Feature.Translation/SkyCD.Plugin.Feature.Translation.csproj
```

## Releases

The plugin and its contracts package version together. After a version bump merges, tag the
commit with the package version prefixed by `v`. GitHub Actions builds both packages, publishes
them to GitHub Packages, and attaches them to the GitHub Release. The Pages workflow regenerates
the marketplace manifest and the NuGet registration feed from published releases; the feed only
lists the installable plugin package, not the contracts library.

[Marketplace manifest](https://skycd.github.io/SkyCD.Plugin.Feature.Translation/plugins.json) · [NuGet service index](https://skycd.github.io/SkyCD.Plugin.Feature.Translation/index.json)

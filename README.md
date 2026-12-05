# SkyCD.Plugin.Feature.Translation

Adds the **Translations** provider to SkyCD 3.0. GenDesc uses it to translate generated
descriptions, and the plugin contributes the **Translations** page to **Options → Plugins**.

Install **Translation** from **Options → Plugins → Browse** and restart SkyCD.

## Packages

This repository publishes two packages from one tag:

- `SkyCD.Plugin.Feature.Translation` — the plugin, listed in **Options → Plugins → Browse**.
- `SkyCD.Plugin.Feature.Translation.Contracts` — the dependency-free `ITranslator` and
  `ITranslationConsumer` seam. It is a plugin-to-plugin contract, so the provider owns it rather than
  `SkyCD.SDK`, and SkyCD ships it into the default load context so a provider plugin and its consumers
  bind one copy. It is not a plugin and never appears in the marketplace feed.

## Build

The plugin uses the host-supplied `SkyCD.UI` assembly, so a SkyCD checkout must be available at
`.host/SkyCD` or through the `SkyCDHostRoot` MSBuild property. The translation contract lives in this
repository. Install the .NET 10 SDK and configure the SkyCD GitHub Packages source with a credential
that has `read:packages` access.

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

`TranslationPackageVersion` in `Directory.Build.props` is the only version to change: both packages
pack it, and the shared release workflow rejects a tag that is not `v<PackageVersion>`. After the bump
merges, tag the commit with that version prefixed by `v`. The **Plugin NuGet** workflow builds the
plugin and the **Translation Contracts NuGet** workflow builds the contract; each publishes its package
to GitHub Packages and attaches it to the GitHub Release. The Pages workflow regenerates the marketplace
manifest and the NuGet registration feed from published releases, and it only ever reads the
`SkyCD.Plugin.Feature.Translation` asset, so the contract stays out of the marketplace.

[Marketplace manifest](https://skycd.github.io/SkyCD.Plugin.Feature.Translation/plugins.json) · [NuGet service index](https://skycd.github.io/SkyCD.Plugin.Feature.Translation/index.json)

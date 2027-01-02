# NobKit

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/logo-dark.png">
  <img alt="NobKit" src="assets/logo-light.png" width="240">
</picture>

NobKit is a collection of ready-made gameplay modules for the voxel game engine
[Nobara](https://github.com/NobaraEngine/nobara.engine). Each one works on its own.

## Status

The repository has its build and its checks. It holds no module yet.

## Building

Requirements: Git, the .NET SDK pinned in `global.json`, and a clone of the
engine in a folder named `nobara`, next to this one.

```sh
git clone https://github.com/NobaraEngine/nobara.engine.git ../nobara
dotnet pack ../nobara/tools/Nobara.Sdk -c Release -o ../nobara/artifacts/packages
dotnet run --project ../nobara/tools/Nobara.Cli -- generate
dotnet build NobKit.slnx
```

[AGENTS.md](AGENTS.md) lists the tests and the other checks.

## Contributions

Outside contributions are not accepted. The repository is public to be read.

## License

[Mozilla Public License 2.0](LICENSE).

The license grants no right to the Nobara name or logo.

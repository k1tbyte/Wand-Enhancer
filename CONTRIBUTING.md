# Contributing to WandEnhancer

## Development

The solution builds a single WPF window and the Impulse downloader in `WandEnhancer/Impulse/`. Keep the historical patcher, AsarSharp and web panel out of the project. No build option should restore them.

Follow the [build instructions](README.md#build). Use `build.cmd -Configuration Debug` for a debug build. Open `Wand-Enhancer.sln` in Visual Studio or Rider to edit the project.

## Testing

Run `build.cmd` before submitting a pull request. It compiles the desktop app and runs `scripts/test-impulse.ps1` in Windows PowerShell. The tests use synthetic releases, temporary files and a fake process starter. They never run downloaded code or interact with Wand.

Keep all languages in sync. Before release, check that the notice fits at high display scaling and that a failed download leaves the button available for retry. Don't include personal paths or executables in bug reports.

## Release process

1. Update both version attributes in `WandEnhancer/Properties/AssemblyInfo.cs`.
2. Add a matching top section to `CHANGELOG.md`.
3. Configure local hooks once with `git config core.hooksPath .githooks`.
4. Commit and push the version and changelog changes.
5. Create and push the matching tag, for example `git tag 1.0.8.0` and `git push origin 1.0.8.0`.
6. GitHub Actions validates the version, builds and tests the project, then publishes the release notes. Do not attach executables. Build artifacts are for forks only.

## License

Contributions are licensed under the [Apache License 2.0](LICENSE.md).

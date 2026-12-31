# Wand Enhancer

The WPF (.NET Framework 4.8) solution builds only the retirement notice and Impulse downloader. It never interacts with Wand. Keep the historical patcher, AsarSharp and web panel out of the build. README.md owns user docs, CONTRIBUTING.md the release process.

## Commands

- `build.cmd` (`build.ps1 -Configuration Release`) - run after any code change. Builds the WPF app and runs offline tests against temporary fixtures.
- `build.cmd -Configuration Debug` - debug build with the same tests.

## Rules

`.claude/rules/` holds the working rules. Claude Code loads each one when you touch a file matching its `paths`; other agents read the ones that match the files in their task.

- `update-notifications.md` covers the one user-initiated Impulse download, not a background update check.
- `testing.md` covers offline verification.
- `patch-engine.md`, `asar-pipeline.md`, `auto-apply.md`, `remote-bridge.md` and `web-panel.md` describe historical sources only.

Rules describe the code as it is. A change that adds, renames or retires a mechanism, convention or path updates every rule that names it, in the same commit: grep `.claude/` for the old name before finishing. `web-panel/scripts/docs-refs.test.ts` fails when a rule names a path that no longer exists.

## Comments

Explain only a non-obvious reason, invariant, compatibility constraint or operational quirk, in 1-2 lines. Never narrate names, types or the code below. Use `-`, not a long dash.

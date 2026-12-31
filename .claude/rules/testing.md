---
paths:
  - 'scripts/**'
  - 'build.ps1'
  - 'web-panel/**/*.test.ts'
  - 'web-panel/**/*.test.tsx'
---

# Testing

- `build.cmd` runs `scripts/test-impulse.ps1` against the compiled executable. Keep the build offline. Exercise the WPF window without showing it, and use `scripts/tests/impulse.cs` for synthetic HTTP responses and process starts.
- Add a regression check with each fix. Use temporary fixtures only. Never run downloaded code or touch a real Wand installation.
- Historical patch and panel tests are not part of the desktop build. Never commit extracted bundles.
- `web-panel/scripts/docs-refs.test.ts` fails when a rule names a missing file or a `paths` glob matches nothing. Update references with the files.

---
paths:
  - 'WandEnhancer/App.xaml*'
  - 'WandEnhancer/Impulse/**'
  - 'WandEnhancer/WandEnhancer.csproj'
  - '.github/workflows/build.yml'
---

# Impulse download

- No background checks or alternate startup modes. Only the download button fetches a release. The repository link opens the public Impulse page in the default browser.
- Verify the latest stable Impulse asset's size and SHA-256 before extracting the single root executable. Preserve Windows internet-zone checks. Never overwrite or launch an existing file.
- Keep all translations in the executable. Use the Windows UI language with English fallback.
- Only forks upload build artifacts. Releases never include executables.

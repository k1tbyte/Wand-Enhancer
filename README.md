<div align="center">

![logo](./assets/icon.svg)

# WandEnhancer

</div>

> [!TIP]
> **This project will no longer be maintained. Continuation of the project:**
> 
> https://github.com/tweak-for-me/impulse 

> [!WARNING]
> **Wand Enhancer no longer patches Wand.** On 2026-11-10 GitHub received a DMCA takedown notice. The files named in the notice were removed from this repository and its history. Building a fork does not restore the patcher.

For single-player games, try [Impulse](https://github.com/tweak-for-me/impulse). You can use Wand trainers and Cheat Engine tables together, save sets of mods, and control them from the overlay or your phone. Place [3D pins directly in the game](https://github.com/tweak-for-me/impulse/wiki/Pins-in-the-game) and see how far away they are.

**[Download Impulse for Windows 10/11 x64](https://github.com/tweak-for-me/impulse/releases/latest)**. You don't need to build Wand Enhancer to use Impulse.

## What a fork builds

`WandEnhancer.exe` shows a notice in your Windows language and one button: **Download and launch Impulse**. It doesn't read or modify Wand, and it makes no network requests on startup.

Clicking the button fetches `Impulse.zip` from the latest stable GitHub release of `tweak-for-me/impulse`. Wand Enhancer checks the size and SHA-256 against GitHub's release metadata, extracts `Impulse.exe` beside itself and asks Windows to launch it. If the name is taken, it uses `Impulse (1).exe` or the next free name. It closes once Impulse starts.

## Build

- **In your fork:** enable GitHub Actions, open **Actions > Build executable > Run workflow**, then download `WandEnhancer-unsigned` from that run.
- **Locally:** install Visual Studio or Build Tools with .NET desktop development and the .NET Framework 4.8 targeting pack. Run `build.cmd` on Windows. The output is `WandEnhancer\bin\Release\WandEnhancer.exe`.

Use a writable folder on NTFS so Windows can keep the downloaded file's internet security zone. The build and tests run offline.

**We don't publish Wand Enhancer executables or video tutorials.** Releases contain notes only. Treat binaries from videos, mirrors and other people's forks as untrusted.

## License

Apache-2.0, see [LICENSE](LICENSE.md).

## Support

If you find this project useful, you can support its development with any option below.

[![GitHub Sponsors](https://img.shields.io/static/v1?label=GitHub%20Sponsors&message=sponsor&style=flat-square&logo=githubsponsors)](https://github.com/sponsors/k1tbyte)
[![Buy Me a Coffee](https://img.shields.io/static/v1?label=Buy%20Me%20a%20Coffee&message=donate&style=flat-square&logo=buymeacoffee)](https://buymeacoffee.com/kitbyte)
[![Patreon](https://img.shields.io/static/v1?label=Patreon&message=donate&style=flat-square&logo=patreon)](https://www.patreon.com/kitbyte/gift)
[![USDT TRC20](https://img.shields.io/static/v1?label=USDT%20TRC20&message=donate&style=flat-square&logo=tether)](https://tronscan.org/#/address/TQdvau8pAy5Tg1Aa588tTcPCFgbcHtuoxc)
[![BTC](https://img.shields.io/static/v1?label=BTC&message=donate&style=flat-square&logo=bitcoin)](https://www.blockchain.com/explorer/addresses/btc/1EZKDcyU8REm9JW5xwXJqSpn5Xaq5yAWWX)
[![ETH](https://img.shields.io/static/v1?label=ETH&message=donate&style=flat-square&logo=ethereum)](https://etherscan.io/address/0xd904d9d0557f88bbb1c4ab3582b4ca0d8a730e8d)

Wand Enhancer is an independent project and is not affiliated with Wand.

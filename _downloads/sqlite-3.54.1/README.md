# SQLite 3.54.1 for issue #31 (Asset Usages)

Downloaded 2026-12-01 from sqlite.org, with the owner's approval (option 1: current SQLite for both CPUs).

| File | Source | Bytes | SHA3-256 (checked against sqlite.org's download page) |
|---|---|---|---|
| sqlite-dll-win-x64-3540100.zip | https://www.sqlite.org/2026/sqlite-dll-win-x64-3540100.zip | 1450919 | c2d09c8babb9399277055c057c97a53f1ffd7c5f11d0c1f2118ffdfa39f2daa4 |
| sqlite-dll-win-arm64-3540100.zip | https://www.sqlite.org/2026/sqlite-dll-win-arm64-3540100.zip | 1095550 | 58a563f64ba4c5df34c3ce667175678e2c1df503b264cd600200eb37aa334201 |

Unpacked: `x64/sqlite3.dll` (PE machine x64, 3519488 bytes) and `arm64/sqlite3.dll` (PE machine ARM64, 3424768 bytes), both version 3.54.1. Each zip held only sqlite3.dll and sqlite3.def.

Licence: SQLite is in the public domain.

Use: the #31 builder copies both DLLs into the Tools package and sets each in Unity's plugin settings to load only in the Editor on its own CPU (x64: x86_64; arm64: ARM64). They replace CoreUtils' sqlite3.dll, which is SQLite 3.6.23 from 2010, x64 only. The Unity editor on this machine is an x64 program running under emulation, so it loads the x64 DLL.

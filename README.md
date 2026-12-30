# RotF Exalted

A 3D client for the private server RotF Reborn, made with Unity. It speaks the same language as the original client: positions, hit areas, timing and what is sent to the server are the same. What changes is how it looks.

**Download:** the newest zip is under [Releases](../../releases).

## Start
1. Unzip the whole folder. Do not start it from inside the zip.
2. Open `RotfExalted.exe`. Windows 64-bit, nothing to install.
3. The program is not signed, so Windows may show "Windows protected your PC" the first time: More info, then Run anyway.
4. Sign in with your normal RotF Reborn account. Sign out of the normal client first, so that the account is not in the game twice.

## Four views
| Key | What it does |
|---|---|
| H | steps through the views: Flat Original, Flat Magic, 3D from above, First Person |
| C | first person on and off |
| Alt (held) | the mouse for the panel while in first person |
| Ctrl + mouse wheel, `]` and `[` | zoom |
| F11 | full screen |

Every key can be changed in Options. The keys for the views are on the Controls page, the switches for other players' shots on the Misc page, everything about pictures and speed on the Display page.
For the old look: Options, Display, Camera View "Flat, Original" and Interface Look "Classic".

## If it runs slowly
Options, Display: 3D World Detail to Medium or Low, or a flat view. The 3D views want a real graphics card and about 3 GB of free memory. So far it was measured on one fast gaming laptop only, and not yet on a PC with a single processor core. Please tell how it runs on yours.

## Good to know
- Like the normal client, it sends the e-mail and password to the game server over plain http, unencrypted. Use a password you use nowhere else. "Remember me" keeps the login encrypted for your Windows user.
- Keep `client.swf` beside the program: the server checks it at login. After an update of the normal client this version may be refused until there is a new one.
- Music is off until you turn it on in Options, Sound.
- Finished models are kept on your disk, up to about 500 MB. To remove everything: delete the folder and `%USERPROFILE%\AppData\LocalLow\RotfReborn\RotF Exalted`.
- If something breaks, the log is `Player.log` in that same folder. It holds no password.

## Known
- Trading, the market, guild actions and buying are little tried in this client.
- That another player's model changes at once when they change their gear was only seen in tests, not yet live.
- What players reported, and what became of it, is in [docs/BUGS.md](docs/BUGS.md). To report something: the name of the enemy or item, which of the four views, and a screenshot if you can.

## Building it
Unity 6000.6.12f1; open `client`. The game needs a `client.swf` beside the program, unpacked from your own copy of the original client with `tools/unswf.py`. Tests run without Unity: `dotnet run --project tests/Figures.Tests -- . all`, and the others under `tests`. How the parts fit together: [docs/EXALTED.md](docs/EXALTED.md).

This is a fan project. The game, its art, sounds and names belong to their owners.

# Bugs reported by players

One entry each: what was seen, by whom, in which view, what is known, what became of it. Newest first.

| No | Reported | View | What was seen | State |
|---|---|---|---|---|
| 6 | 2026-12-30, a player with the Classic interface | all, both interfaces | On the minimap a quest's red dot hid the players standing on it: the tooltip and the click were for the quest. | mended after v2.3, seen in both interfaces |
| 5 | 2026-12-30, found while recording scenes for the critics | all | Leaf Bow, Heavy Bow of the Asgard Guardian, Quiver of Elvish Mastery and Peppermint Wakizashi had neither a model in the hand nor a picture of it in the interface (v2 to v2.3). | mended after v2.3 |
| 4 | 2026-12-30, play test of v2 | all | Enter sends the chat line, but the chat field stays open and the keys keep typing. | mended in v2.1, seen with real key presses from above and in first person |
| 3 | 2026-12-30, a player | the dungeon Illusion; perhaps 3D | "Uvuewe boss sometimes disappears and starts lagging, and all boss illusions too can't see and bunch of lags." (There is also a realm boss `uvuvwevwevwe`.) | rebuilt as a scene; bosses were buried under their own shots: mended. The lag: this fight is drawn faster since v2 (3D 188 fps where it was 129 to 161, Magic 552 where it was 281 to 346, with three times the shots, on one fast laptop). The server's own fight has not been seen: to be confirmed by the player |
| 2 | 2026-12-30, a player | Magic (flat, with real shots) | Some bosses disappear; in the 3D view they are there. | cause found and mended 2026-12-30, seen in a test; to be confirmed by the player |
| 1 | 2026-12-30, a player | Classic (Normal, flat) | In the realm tiles begin to show the wrong tile, after some time of play. | very likely the same cause, mended 2026-12-30; to be confirmed by the player |

## 6: the quest before the players
Since 2.8.0 the owner's client shows only one tooltip where a quest and players overlap, by the option Minimap Tooltip Priority, and its default is Quest. Ours is now Players, for the tooltip and the click alike. Files saved by v2.3 hold
"Quest" though nobody chose it, so they change over once (`minimapPlayersOnce`); who picks Quest on the Graphics page afterwards keeps it.
Test: `-replay -socialdemo minimap {dir}` (add `-set uiStyle 1` for Classic) puts four players and a quest on one spot, hovers and clicks.

## 5: corners that are no number
A sine that ends a hair below zero (`Sn(3.1416)`) has no broken power: a few corners of these models were no number. The tests run on .NET, which reads that as 0 and went on; Mono, in the game, makes a far negative index of it and the
model failed. Now the models use `Sure.Pow` and the like (`FiguresSure.cs`), which always give a number, `Statue.Dark` skips what is none, and `Icons.Tests . numbers` and `Figures.Tests . all` look for such corners in every item and enemy.

## 4: the chat field that stayed open
The field sent and closed when Enter went up. Unity hands a key to the GUI before the game's own `Tick` of the same frame, so `Tick` found the field closed, saw the same Enter go up, which is also the key that opens the chat, and opened
it again in the next frame. Now the line goes out when Enter goes down, and that Enter's way up is not reported to anybody (`IInput.Spend`). A key pressed right after it plays already.
Test: `tools/side/keys.ps1 -Out _local/keys` presses real keys in the real game: before, the field was open again one frame later and W wrote into it; after, W walks.
The plain client (`main`, the owner's zip) has the same fault.

## 3: the Illusion fight
The dungeon `Illusion` has four bosses of its own (`Breathing`, `Smashing`, `Flying` and `Shadow Encounter`, 0x8291 to 0x8294); their shots live ten seconds, so very many are in the air. What the server does there is not known
to us; the scene `-theatre illusion` (`-dense 3` for three times the shots, `-fps` to measure, `-view 0` to `3`) is made up from the data: ten figures that change size at every tick, 167 shots a second (500 with `-dense 3`).
Seen: under so many shots the bosses could not be made out in Magic and hardly in 3D. Now a shot leaves its boss small and faint and is itself after a tile and a half, wakes are thinner where very many fly, and in the flat views
a boss is laid thinly over the glare once more.
Seen: another size at every tick made a new picture for every step in the flat views (356 pictures and 2,424 of the sheet's 4,096 rows within seconds). Now such a creature gets one of a few sizes and is stretched.
Speed on this PC, 1600 x 900, `-dense 3`: Classic 1,095 fps, Magic 281 to 346, 3D 129 to 161; with the normal number of shots 3D 259. A weaker PC may lag where this one does not.
That a boss vanished in 3D for another reason than the glare could not be made to happen.

## 2 and 1: the full picture sheet
The flat views draw everything from one sheet of 4096 x 4096 (`WorldAtlas`), in rows of fixed height. After about 136 kinds of enemies (an estimate from their sizes, 63 to 189) it is full.
From then on a picture only found room in one old row at least as high as itself. The 34 or so tallest (Oryx the Mad God 3, TN Thusala, Ortar, LOD Pyyr, Arcanica, IP Molten Flamekeeper...) found none and were left out
without a word. The 3D views use models, so nobody was missing there.
A refused arrow or label also broke off the drawing of the whole frame (2798 errors in a test of half a minute): the last frame stayed on the screen while the sheet under it was written anew, so old tiles showed other pictures, and
tiles that found no room stayed black. That a player saw exactly this is not proven, only that it happens.

Mended: rows beside each other are joined for a tall picture and split for a low one; if what is in use lies scattered, the sheet is laid out anew after the frame; a frame that breaks off is shown as far as it came, never the old one;
staging textures are not written again before the GPU has read them.
Test: `-replay ... -view 0 -atlas 1024 -atlascheck` (a sheet of a sixteenth, compared with the GPU's copy) and `-theatre row -view 1 -cast "..." -atlas 1024 -atlascheck`: before, thousands of refusals and errors; after, 0 errors, 0 wrong pictures, all there.

The plain client (`main`, the owner's zip) has the same `WorldAtlas` and therefore the same two bugs.

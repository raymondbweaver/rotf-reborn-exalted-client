# RotF Exalted (branch `magic`)

The same client with other shots: looks only. Positions, hits, timing and packets are the plain client's.

- `Magic/ShotStyle.cs` sorts every projectile into an element (what it is made of) and a form (its outline) from its name, the weapon that fires it and
  its picture's size and colours. No Unity in it; `tests/Magic.Tests` runs it over all projectiles of the game (`-- . list` prints them).
  A wrong one is fixed by a word in its lists.
- `Magic/MagicView.cs` draws: heads, trails (worked out from the shot's path, nothing is stored), sparks, blasts, light on the ground.
  Every shot draws its size (92 to 109 %), proportions, hue, flicker and trail from its own seed. Enemy shots are drawn last, on top.
- `Resources/Magic.shader` works out every element per pixel; `MagicLight` tints the ground; `MagicBloom` makes what is brighter than white glow.
- The world is drawn in two parts (`WorldBatch.Split`) so that shots lie between the objects and the names, bars and arrows.
- Options, Display tab: Projectile Style (Real, Classic) and Projectile Glow.
- Interface: option Interface Style (Display tab, `uiStyle`): Modern (default) or Classic, the AIR client's drawing pixel for pixel. Both looks run through
  the same `Ui` helpers and the same click areas. Modern:
  - `Hud/Ui.Modern.cs` is the kit (`Card`, `Tile`, `SlotBox`, `ButtonFace`, `Bar`, `Mark`, `Caps`, `Scene`, `Tone` for the old pure colours) and says what each picture of the old
    UI sheet became; `Ui.Tex` instead of `GUI.DrawTexture`, because everything goes into one ordered list (`UiBatch`, drawn at the end of `GameApp.OnGUI` by `Resources/UiModern.shader`).
  - `UiIcons` with `UiIcon.shader` turns a sheet picture into a smooth lit icon, once per size, kept in one 4096 x 2048 texture. `UiGlyphs.cs` holds the drawn signs and which cells they replace.
  - `UiGlass` copies the world's picture small and blurred for the panels; it finds the world's camera by layer 31.
  - `StreamingAssets/Modern`: `art.png` (potions, coins), `logo.png`, `scene.jpg` (menus), all made by the scripts in `tools/modern-art`.
  - `-optionsfile path` keeps a test run's options away from the player's; `-stats` logs what the interface costs.
- First person has its own display (`Hud/HudSystem.Slim.cs`): bars, worn items, potions, a round map. `HudSystem.Shown` says how far the side panel is there; the Switch Tabs key opens it, Alt while held.
  `FirstPerson.PanelRoom` is what the panel takes from the view. Warnings: `FirstPerson.Watch` (arcs, by damage and time left) and `Wounds` (red edges, only for health lost), drawn by `Ui.Arc`, `Ui.Edges`.
- Option foldPanel (off): the slim row from above too; `FirstPerson.Folded` tells. heroRing: the ring at our feet. `CombatSystem.WoundAt`, `WoundFrom`, `StruckAt` feed the red arcs and the hit strokes in `FirstPerson`.
- Names, bars, signs and numbers of the 3D views: `WorldView/WorldLabels.cs`, drawn by the interface, what matters most placed first, nothing on top of each other. The flat views keep the old drawing.
- Menus of characters, classes and skins: `Screens/HeroStage` shows the chosen one through `Figures.Stage` (the portrait until it is there). Bronze frames and leather: `Ui.Card`, `Ui.Pane`, `Ui.Hide` (kind 3 in UiModern.shader). Loot light: `DrawLoot`.
- Item icons: `Icons/IconArt` picks a model (`IconForms`, `WeaponsForge`) or carves the item's own picture (`IconRelief`); `IconPainter` paints either without the graphics card; `Hud/IconStore` makes them on
  quiet threads, keeps them in the player's `icons` folder (raise its Version when a look changes) and in one texture. `tests/Icons.Tests <repo> sheet out.png 128 10 0 40 6,7,14` shows them. `Hud/Portraits` shows the figures' portraits.
- To look at it offline, with `-replay -ghost frames conn`: `-gallery` (all), `-gallery 1` to `5` (close up), `-arm 0xb08` (we fire that weapon),
  `-ill 512` (our conditions), `-set key value` (an option), `-stats` (speed, and how each shot was sorted).
- Settings and login are kept apart from the plain client's; the first start copies its settings.
- Trees, stones, portals and things: `World3D/Prop*.cs`. `PropStyle` names a form for every object by its name (a table, then words); `PropForms.*` build the mesh with the kit
  in `PropMaker` (tubes, turned shapes, boxes, struck stones, leaf cards) in the colours `PropInk` reads from the sprite, five variants of each; `PropLeaves` draws the leaf picture;
  `Props` builds on other threads, keeps at most 420 models and draws equal ones in one call, their shadows and far ones from a coarse twin; `Prop3D.shader` knows 17 materials.
  What blocks a tile stands on its middle and fills about that tile (`PropForms.Fit`); crowns may reach over it and thin out in front of the player.
  `Props.FlamesOf(def, cell, size)` and `WorldObjects.FlamesOf(view, list)` tell where a thing burns; size 0 is a light without a flame.
  `-props "#0-3" folder zoom` (pages of all kinds) or `-props "Tree A*3,Rock Grey" folder 2` saves pictures of a gallery, with `-first` from the ground, `-hold` keeps a page for measuring.
- Players, monsters and shopkeepers: `World3D/Figures*.cs`. `FiguresNotes` reads `StreamingAssets/Data/Figures.tsv`, made by `tools/make_figures.py` from the design sheets, which says for an enemy
  its body plan, features and colours; who is not in it goes by the words of its name, then its picture (`FiguresPlan`). `Sculptor` (`FiguresHuman`, `Limbs`, `Beast`, `Strange`, `Gear`) models it from
  rounded lumps (`FiguresClay`), `FiguresThin` takes away what nobody sees (`Statue.Finish`: which nets there are). `FiguresRig` holds the bones and all motion, worked out from speed, attack and ability.
  `FiguresStore` keeps finished ones on disk: **raise `FigureStore.Version` whenever a model changes**. `Figure3D.shader` knows 21 materials; dyes and states only change colours in the buffer (`FigureInk`).
  How they are fetched (`FiguresStock`): a figure is two files, coarse (bones, colours, middle and small net) and fine (whole and half), packed by `FiguresPack` (about 35 and 300 KB). A quick line of helpers fetches what comes with the game or was
  made before, a slow one models the rest, nearest first; the fine half is only asked for above 150 pixels and dropped when unused. A player in clothes nobody has made yet is seen in his skin alone (`Shown.Bare`) until they are.
  **The stock**: `StreamingAssets/World3D/figures.stock` (147 MB, not in git) holds every enemy in every form, every class in every armour, every skin and most pets, coarse, and classes and shopkeepers fine, and how cloth hangs. `tools/side/stock.ps1` makes it in a
  minute and a half without Unity; `tools/build-client.ps1` calls it when models are younger. Of another `FigureStore.Version` it stays unused. Its keys come from `FigureStore.Name`: what the game asks for and what the tool makes must describe a subject alike (`Shipped.Of`);
  with `-stats` every figure that had to be made says why (`[...]` in the log). `-nostock` goes without, `-cold` without compiling ahead. `Helpers` keeps all helpers below the game and leaves it a core.
  Measuring: `-stats` prints a line a second and sums (`meter`, `FiguresMeter`): longest frames, and how long people were nothing, puffed, grey, a stand-in or bare before they were themselves. `Figures.Tests . speed|sizes|lod|streams people|enemies` tells what making costs, how small and how true the packing is, where triangles go.
  Every enemy with a picture has a body. `FiguresThings`: a table by name for what is no creature (towers, eggs, turrets, hands, statues), `@Chest` and the like send it to the props' models; what nobody knows becomes a rune stone.
  `FiguresAhead`: models are made before they are needed, for those met in this world before (`figures/worlds.txt`) and those who belong to it; who is not ready yet shows a grey body of his plan at once.
  Poses are worked out by a few threads beside the game and shown a frame later; the main thread never waits for them. `FigureInk` draws each mesh once for all who show it. Large arrays come from `Scratch`: garbage made by any thread stops the whole game.
  People: `FiguresHead` sculpts heads in millimetres (fourteen faces, chosen by class and seed in `Planner.Heads`; hair and beards in flat locks whose hairs the shader draws), `FiguresHands` closes HandRig's grips round what is held, `FiguresCloth` makes clothes that hang on
  bones pushed by the knees. Build and stance of each class: `builds` in `FiguresPlan`. Heads and hands are netted once for all who share them. Four meshes each: small (2400 triangles) below 62 pixels and for shadows, middle (6500) to 210, for heavy ones a half (never farther off than half a pixel) to 430, whole above.
  Items in the hand: `WeaponsForge`, `Weapons`. `Figures.Portrait(type, size, bust)` gives a picture for the interface, null while it is made. `Figures.Stage(in Figures.Role who, RenderTexture to, float time)` draws a living one (skin, dyes, gear, turn, idle, walk, attack or ability) every frame it is called, false while it is made.
  `-figures page folder` (classes, gods, beasts, bosses, strike, use, portraits, crowd, or `=Exact Name,=Other`) with `-pose`, `-zoom`, `-first` saves pictures of a gallery;
  `tests/Figures.Tests` draws them without Unity (`. draw`, `. who`, `. plans`).
  `FiguresDrape` lets robes, skirts, cowls and capes fall over the body until they rest; the result is kept per cut and build. The shader finds a face by the size of its skin slot (2 to 3 a man, 4 to 5 a woman, the rest his age)
  and paints lips, brows, lashes and stubble in millimetres. A player's skin decides robe and hood, armour adds kind and trim (`Planner.Own`). Who is not modelled yet wears one of five bodies in his own colours (`Planner.DummyOf`).
  The stage has a shadow map of its own (pass 2, LightMode Stage). `tests/Figures.Tests <root>` also knows `wear` (classes by armour tier), `skins`, `heads` and `shot` (a blow and a walk in steps).
- Monsters: `FiguresFiend` holds what they share (trunk, clawed arms, heads of thirteen kinds with open mouths, horns, scales that follow a body), `FiguresGorgon` medusas and sea dragons on their coil, `FiguresHulk` everything on two legs
  that is no person (`Monstrous` decides), `FiguresCrawl` eight legs, `FiguresGods` the great eye, wraiths, cube and hermit. Their materials are Stuff 30 and up in `Resources/World3D/Hide3D.cginc`. `FiguresMonsterMoves` poses them;
  `FiguresMonsterMind` (part of WorldObjects) learns from the shots how regularly each kind strikes, so that it draws back up to 0.46 s before the next one, tells where it looks, which way a hit throws it, what flies off, where feet fall and how it ends.
  Every second one is its mirror image (`Life.Flip`). `tests/Figures.Tests <root> all` models and poses every enemy; gallery switches `-pose hurt`, `-pace ms`, `-many n`, `-every ms`.
- The 3D world: `World3D/Scene3D` owns camera, lights and the drawing into an HDR target that `Post3D.shader` turns into the picture (sky, far mountains, shadows in corners, haze, sun shafts, glow). Two views: from above
  (56 degrees) and first person; option View (Normal, Magic, 3D, First Person) and its keys switch at any time. `Scene3D.At(x, y, z)` is the one place where map positions become places in the world; the picture never moves what the server hits:
  `-hitboxes` draws the true areas over any view.
  - Ground: `Soil3D.cginc` (which land lies over which), `Ground3D.shader` (heights, stuff, puddles, snow heaped on boards, an old road where sand is about; `closely` adds grit and sunken stones near the eye in first person).
    What stays the same is baked once per tile into two maps (pass Bake), so a frame only lights it. `FineTiles` paints the tiles' pictures on other threads. Every pass that is not for the world needs its own LightMode tag, or Unity draws it over everything.
  - Grass and stones stand in buffers (`Growth3D.compute`). `Wild.cs` lays scenes, landmarks, herbs and what lies at a plant's foot, all from the map alone and low enough to walk over, and the woods and ruins beyond sight. `Tracks3D` presses feet into soft land.
  - Far mountains: `tools/horizon.py` makes the panoramas in `Resources/World3D/Horizon`.
  - First person: `Hands*`, `HandForge`, `HandMoves` (arms, weapons, a motion for every kind of weapon and ability), `FirstPerson` (cross, warnings of shots from behind).
  - Speed: `-stats` names the parts of slow frames, `-ab ground,props,figures,hands,wild,sheet` turns parts off and on in turn and says what each costs. Measure with one client running.
- Sculpted people (so far only the Wizard: the gate is in `Sculptor.FaceOf`; whoever has `Rig.Eyes >= 0` also moves by `Motion.Acted`). Sources lie in `_local/assets` and are not in the repository; `client/Assets/StreamingAssets/World3D/LICENCES.txt` must ship.
  - `tools/people/heads.py` makes `heads.bin` (14 faces on one net, in the order of men[] and women[]) and the skins from MakeHuman, `moves.py` (with `clips.py`) makes `moves.bin` from Rocketbox and Quaternius, `cloth.py` computes the wrinkles.
  - `FiguresFace` sets the head on, with bones for eyes and lids; `FiguresMoves` mixes the clips and lays aim, blows and held things over them; Stuff 40 to 42 in `Figure3D.shader` are skin, hairs on a sheet and the eyeball; `wrinkled` gives all cloth its folds.
  - `tests/Figures.Tests <root> people` puts him through 2160 poses. `_local/hidden.ps1` runs clients on a desktop nobody sees, so that tests never take the player's focus.

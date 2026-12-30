# The theatre: living scenes for people who judge the game

    powershell -NoProfile -ExecutionPolicy Bypass -File tools/side/theatre.ps1 -Out _local/theatre -Both

plays every scene from above and through our own eyes, two at a time, on a desktop nobody sees. Each leaves a folder `scene-above` or `scene-first`: stills (`t07.90.png` is the picture at 7.9 s), `clip\f*.jpg`
(15 a second, 1920x1080, the interface on; the number is the moment), `strip-1.jpg`... (twelve frames a page, half a second apart) and `clip.webp`.

Scenes play in real time. When the PC is too busy a clip has holes: with more than an eighth missing the script plays the scene again, up to four times, and says so. Do not build while it records.

- `-Scenes gods,town` only these; `-First` or `-Both` for the view (without: from above); `-NoBuild` when no script changed.
- `-Cast "Medusa,Djinn"` puts other enemies in, in the order the scene names them (in `row`: exactly these, one after the other). `-Boss "Lord Ruthven"` for `crypt` and `throne`. An enemy that comes this way keeps the
  attack numbers of the one it stands in for; an attack it does not have is left out.
- `-Gear "Knight=Sword of the Colossus;Shield of Ogmur;Acropolis Armor;Ring of Unbound Defense|Wizard=..."` dresses a class otherwise, by the items' exact names.

Everybody and everything is called by its name in the data, so a new model shows by itself.

## What it is
`World3D/Theatre.cs` is the server of a made-up world. It hands the client the packets a server would send (MapInfo, CreateSuccess, Update, NewTick every 200 ms, EnemyShoot, AllyShoot, Damage, ShowEffect, Aoe, Text...), so
session, movement, combat, sounds, bars, numbers and pictures are the game's own. Our character walks through `MovementSystem.SetInput` and shoots and casts through `CombatSystem`, as the keys do. There is no connection: what the client
sends goes nowhere. Attack patterns and ability effects of the gods and the Wizard follow recorded sessions; the rest follows the data (speed, range, damage of each shot) with patterns made up in its spirit.
The places are laid out for the theatre from the game's ground and objects; they are no copies of real maps. `TheatreAbilities.cs` is what a server answers to an ability, `TheatreScenes.cs` the scenes, `ClipRecorder.ThRoll` the camera.

What is not as in play: the enemies' behaviour is simple (near, away, round); ours are never killed unless the scene wants it (they drink potions, and the last thirty points stay); the great one in `throne` begins with a part of his health left, and so do those in `forms`;
the figures in `abilities` have more health than real ones; in `row` nobody fights. The window has no focus there, so the theatre turns the head itself.

Before the curtain opens, everybody who will appear stands in sight until his model is made (up to 110 s the first time, seconds later: `_local\store` keeps them until the next build).

## A new scene
Add a line to `Scenes()` in `TheatreScenes.cs` and a method. Places are tiles east and south of the middle; north is ahead.

    private void Marsh()
    {
        length = 14; Land(24, (x, y) => Rough(x, y, 6, 3) > 0.5f ? "Dark Grass" : "Shallow Water");       // ground by name; null: nothing is there
        Scatter(23, 3, (x, y) => Mathf.Abs(x) > 7, "Tree Dead", "Rock Grey"); Put("Rock Grey", 4, -5);     // three in a hundred tiles, not where the fight is
        var me = Hero("Archer", "Wren", 0, 6, ArcherGear); me.Home = new Vector2(CX, CY + 1); me.Leash = 3; // where he stays while he dodges, and how far he goes
        var friend = Person("Knight", "Brannoc", -3, 4, KnightGear); Uses(friend, 2000, 6000);              // his ability at 2 s, then every 6
        var foe = Tall(Enemy(Cast(0, "Slime God"), 0, -6, 0, S(0, 5, 10, 1000, 900)), 1.5f);                // 0: health of the data. S(shot, how many, degrees apart, every ms, first ms, spin)
        var late = Later(Enemy("Ghost God", 1, 9, 0, S(0, 7, 14, 900, 5000)));                              // not there at first
        Watch(foe); At(1, () => Attack(foe)); At(1.4f, () => dodging = true); At(3, () => Use(foe)); At(4, () => Enter(late)); At(8, () => Hunt(true));
        Stills(1.8f, 3.1f, 6);
    }

- `Look(who, picture, S(...))` changes somebody's picture as the server does (AltTexture) and, if given, how he fights: scene `forms`.
- `Attack(x)` turns to it and fires, `Hunt(true)` takes the nearest one after the other, `Watch` only looks, `Go(x, y, x, y)` walks a way, `Use(at)` is the ability key, `Bomb` a thrown blast, `Speak`, `Ill(who, condition, ms)`, `Drop(bag, x, y, items)`, `Close(seconds)` ends the scene early, for a boss that fell sooner than planned.
- Regular gaps between shots let a monster draw back before it strikes; the game learns them. `Tall` is for where our eyes look. `mapName` must be one of `outdoors` in `WorldViewSystem` for daylight, anything else is under a roof.
- `zoom` is from above only. Keep enemies within five tiles north of him or the picture's edge cuts them; keep friends out of the middle, or in first person they stand in the way. Something from behind at half time makes the warning show.
- Then look at the strips, at every one.

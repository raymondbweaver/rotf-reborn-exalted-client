using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using UnityEngine;

namespace RotfReborn.Data
{
    /// <summary>
    /// The game's XML and art (AssetLoader.load). All files are read and worked out on worker threads; the main thread only makes textures,
    /// a few each frame. Also gives IGameData; the art is in SpriteStore.
    /// </summary>
    [GameSystem(0)]
    public sealed class DataSystem : GameSystem, IGameData
    {
        private Task<Library> library; private Task<Sheets> sheets; private Task colors;
        private SpriteStore sprites; private string root; private int done, total; private bool ready;

        public bool Ready => ready;
        public float Progress => ready ? 1 : Math.Min(0.99f, 0.8f * done / Math.Max(1, total) + 0.2f * sprites.Made);

        protected override void Init()
        {
            root = Application.streamingAssetsPath;
            total = DataFiles.Grounds.Length + DataFiles.Objects.Length + 4 + 230; // files, near enough for a progress bar
            library = Task.Run(() => Library.Load(name => Read("Data/" + name + ".xml"), Step));
            sheets = Task.Run(() => Sheets.Load(Read, Step));
            // Both together: the minimap's colour of each tile
            colors = Task.Run(() => { foreach (var g in library.Result.Grounds.Values) g.MapColor = MapColor(g, sheets.Result); });
            sprites = new SpriteStore(sheets, Read);
            Ctx.Provide<IGameData>(this); Ctx.Provide<ISprites>(sprites);
        }

        private byte[] Read(string path) => File.ReadAllBytes(Path.Combine(root, path));
        private void Step() => Interlocked.Increment(ref done);

        /// <summary>GroundLibrary.getColor.</summary>
        public static int MapColor(GroundDef g, Sheets sheets)
        {
            if (g.Xml.Has("Color")) return g.Xml.Int("Color") & 0xFFFFFF;
            return sheets.Locate(g.Texture.Pick(0), out var p, out var at) ? p.CommonColor(at.X, at.Y, at.W, at.H) : 0;
        }

        public override void Tick(int now, int dt)
        {
            if (ready || !colors.IsCompleted) return;
            if (colors.IsFaulted) { ready = true; Debug.LogException(colors.Exception.Flatten().InnerException); return; }
            if (!sprites.MakeSome(8)) return;
            ready = true;
            foreach (string e in library.Result.Errors) Debug.LogError("Data: " + e);
            foreach (string e in sheets.Result.Errors) Debug.LogError("Sheets: " + e);
            Debug.Log($"Data ready at {now} ms: {library.Result.Objects.Count} objects, {library.Result.Grounds.Count} tiles, {sheets.Result.Plain.Count + sheets.Result.Animated.Count} sheets");
        }

        private Library Lib => library.Result; // waits when it is not done yet

        public ObjectDef Object(int type) => Lib.Objects.TryGetValue(type, out var d) ? d : null;
        public ObjectDef Object(string id) => id != null && Lib.ObjectsById.TryGetValue(id, out var d) ? d : null;
        public GroundDef Ground(int type) { if (!colors.IsCompleted) colors.Wait(); return Lib.Grounds.TryGetValue(type, out var d) ? d : null; }
        public GroundDef Ground(string id) { if (!colors.IsCompleted) colors.Wait(); return id != null && Lib.GroundsById.TryGetValue(id, out var d) ? d : null; }
        public IEnumerable<ObjectDef> Objects => Lib.Objects.Values;
        public IEnumerable<GroundDef> Grounds => Lib.Grounds.Values;
        public IReadOnlyList<ObjectDef> Classes => Lib.Classes;
        public IReadOnlyList<ObjectDef> Hexable => Lib.Hexable;
        public IReadOnlyList<SkinDef> Skins => Lib.Skins;
        public IReadOnlyList<SkillNodeDef> SkillNodes => Lib.SkillNodes;
        public XElement EquipmentSet(int type) => Lib.EquipmentSets.TryGetValue(type, out var x) ? x : null;
        public XElement PetXml(int type) => Lib.PetXml.TryGetValue(type, out var x) ? x : null;
        public RegionDef Region(int type) => Lib.Regions.TryGetValue(type, out var r) ? r : null;
        public ParticleDef Particle(string id) => id != null && Lib.Particles.TryGetValue(id, out var p) ? p : null;
        public ObjectDef DungeonPortal(string dungeon) => dungeon != null && Lib.DungeonPortals.TryGetValue(dungeon, out var d) ? d : null;
        public List<ObjectDef> UsableBy(ObjectDef item) => Lib.UsableBy(item);

        public XElement Xml(string name)
        {
            string path = Path.Combine(root, "Data", name + ".xml");
            return File.Exists(path) ? XElement.Load(path) : null;
        }
    }
}

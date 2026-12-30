using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace RotfReborn.Data
{
    /// <summary>
    /// The game XML as defs: ObjectLibrary, GroundLibrary, RegionLibrary, ParticleLibrary, the skins, equipment sets and skill tree nodes.
    /// Plain C#, made on a worker thread; read only afterwards.
    /// </summary>
    public sealed class Library
    {
        public readonly Dictionary<int, ObjectDef> Objects = new Dictionary<int, ObjectDef>();
        public readonly Dictionary<string, ObjectDef> ObjectsById = new Dictionary<string, ObjectDef>();
        public readonly Dictionary<int, GroundDef> Grounds = new Dictionary<int, GroundDef>();
        public readonly Dictionary<string, GroundDef> GroundsById = new Dictionary<string, GroundDef>();
        public readonly Dictionary<int, RegionDef> Regions = new Dictionary<int, RegionDef>();
        public readonly Dictionary<string, ParticleDef> Particles = new Dictionary<string, ParticleDef>();
        /// <summary>Objects with PetBehavior or PetAbility: the AIR client keeps them apart, they are no objects of the world.</summary>
        public readonly Dictionary<int, XElement> PetXml = new Dictionary<int, XElement>();
        public readonly Dictionary<int, XElement> EquipmentSets = new Dictionary<int, XElement>();
        public readonly Dictionary<string, ObjectDef> DungeonPortals = new Dictionary<string, ObjectDef>();
        public readonly List<ObjectDef> Classes = new List<ObjectDef>(), Hexable = new List<ObjectDef>();
        public readonly List<SkinDef> Skins = new List<SkinDef>();
        public readonly List<SkillNodeDef> SkillNodes = new List<SkillNodeDef>();
        /// <summary>Files that could not be read, with the error. Empty for the shipped data.</summary>
        public readonly List<string> Errors = new List<string>();

        /// <summary>read gives a file of StreamingAssets/Data by its name without ".xml". step is told each file done.</summary>
        public static Library Load(Func<string, byte[]> read, Action step = null)
        {
            var lib = new Library();
            var names = DataFiles.Grounds.Concat(DataFiles.Objects).Concat(new[] { "RegionsCXML", "particlesEmbed", "EquipmentSetsCXML", "SkillTreeNodes" }).Distinct().ToArray();
            var roots = new Dictionary<string, XElement>();
            // The files are parsed side by side, then taken in the AIR client's order.
            Parallel.ForEach(names, name =>
            {
                XElement root = null; string error = null;
                try { using (var r = XmlReader.Create(new MemoryStream(read(name)), new XmlReaderSettings { IgnoreComments = true, IgnoreWhitespace = true, DtdProcessing = DtdProcessing.Ignore })) root = XElement.Load(r); }
                catch (Exception e) { error = name + ": " + e.Message; }
                lock (roots) { if (error != null) lib.Errors.Add(error); else roots[name] = root; }
                step?.Invoke();
            });

            XElement Root(string name) => roots.TryGetValue(name, out var x) ? x : new XElement("None");
            foreach (string f in DataFiles.Grounds) lib.AddGrounds(Root(f));
            foreach (string f in DataFiles.Objects) lib.AddObjects(Root(f));
            foreach (var x in Root("RegionsCXML").Elements("Region")) { var r = new RegionDef { Type = x.IntAttr("type"), Id = x.Attr("id"), Color = (uint)x.Int("Color") }; lib.Regions[r.Type] = r; }
            foreach (var x in Root("particlesEmbed").Elements("Particle")) { var p = DefReader.Particle(x); lib.Particles[p.Id] = p; }
            foreach (var x in Root("EquipmentSetsCXML").Elements("EquipmentSet")) lib.EquipmentSets[x.IntAttr("type")] = x;
            foreach (var x in Root("SkillTreeNodes").Elements("Rune")) lib.SkillNodes.Add(DefReader.SkillNode(x));
            foreach (var x in Root("SkinsCXML").Elements("Object")) lib.Skins.Add(DefReader.Skin(x, lib.Objects.TryGetValue(x.IntAttr("type"), out var o) ? o : null));
            return lib;
        }

        /// <summary>GroundLibrary.parseFromXML.</summary>
        public void AddGrounds(XElement root) { foreach (var x in root.Elements("Ground")) { var g = DefReader.Ground(x); Grounds[g.Type] = g; GroundsById[g.Id] = g; } }

        /// <summary>ObjectLibrary.parseFromXML.</summary>
        public void AddObjects(XElement root)
        {
            foreach (var x in root.Elements("Object"))
            {
                int type = x.IntAttr("type");
                if (x.Has("PetBehavior") || x.Has("PetAbility")) { PetXml[type] = x; continue; }
                var d = DefReader.Object(x);
                if (x.Text("Group") == "Hexable") Hexable.Add(d);
                if (x.Has("Pet")) PetXml[type] = x;
                Objects[type] = d; ObjectsById[d.Id] = d;
                if (d.Class == "Player") { int at = Classes.FindIndex(c => c.Type == type); if (at >= 0) Classes[at] = d; else Classes.Add(d); }
                if (x.Has("IntergamePortal") && x.Has("DungeonName")) DungeonPortals[x.Text("DungeonName")] = d;
            }
        }

        /// <summary>
        /// ObjectLibrary.usableBy: the classes whose slots take this item; null for no slot type, a consumable (10) or a ring (9), which all can use.
        /// </summary>
        public List<ObjectDef> UsableBy(ObjectDef item)
        {
            if (item == null || !item.Xml.Has("SlotType") || item.SlotType == 10 || item.SlotType == 9) return null;
            return Classes.Where(c => c.SlotTypes != null && Array.IndexOf(c.SlotTypes, item.SlotType) >= 0).ToList();
        }
    }
}

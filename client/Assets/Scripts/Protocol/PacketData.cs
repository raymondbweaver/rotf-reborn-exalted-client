using System.Collections.Generic;

namespace RotfReborn.Protocol
{
    public struct WorldPos
    {
        public float X, Y;
        public WorldPos(float x, float y) { X = x; Y = y; }
        public static WorldPos Read(WireReader r) => new WorldPos(r.F32(), r.F32());
        public void Write(WireWriter w) { w.F32(X); w.F32(Y); }
    }

    public struct SlotObject
    {
        public int ObjectId; public byte SlotId; public int ObjectType;
        public SlotObject(int objectId, int slotId, int objectType) { ObjectId = objectId; SlotId = (byte)slotId; ObjectType = objectType; }
        public static SlotObject Read(WireReader r) => new SlotObject(r.I32(), r.U8(), r.I32());
        public void Write(WireWriter w) { w.I32(ObjectId); w.U8(SlotId); w.I32(ObjectType); }
    }

    public struct GroundTile { public short X, Y; public int Type; }

    /// <summary>One stat: exactly one of Int, Float and Text is meant, by the stat's type.</summary>
    public struct StatValue { public byte Type; public int Int; public float Float; public string Text; }

    public sealed class ObjectStatus
    {
        public int ObjectId; public WorldPos Pos; public StatValue[] Stats;
        public static ObjectStatus Read(WireReader r)
        {
            var s = new ObjectStatus { ObjectId = r.I32(), Pos = WorldPos.Read(r) };
            s.Stats = new StatValue[Packet.Count(r)];
            for (int i = 0; i < s.Stats.Length; i++)
            {
                var v = new StatValue { Type = r.U8() };
                if (StatType.IsFloat(v.Type)) v.Float = r.F32();
                else if (StatType.IsString(v.Type)) v.Text = r.Utf();
                else v.Int = r.I32();
                s.Stats[i] = v;
            }
            return s;
        }
    }

    public sealed class NewObject { public int ObjectType; public ObjectStatus Status; }
    public struct MoveRecord { public int Time; public float X, Y; }

    public sealed class TradeItem
    {
        public int Item, SlotType; public bool Tradeable, Included; public string ItemData;
        public static TradeItem Read(WireReader r) => new TradeItem { Item = r.I32(), SlotType = r.I32(), Tradeable = r.Bool(), Included = r.Bool(), ItemData = r.Utf() };
    }

    public sealed class MarketOffer
    {
        public int Id, ItemType, SellerId, Currency, Price, StartTime, TimeLeft; public string SellerName, ItemData;
        public static MarketOffer Read(WireReader r) => new MarketOffer
        {
            Id = r.I32(), ItemType = r.U16(), SellerName = r.Utf(), SellerId = r.I32(), Currency = r.I32(),
            Price = r.I32(), StartTime = r.I32(), TimeLeft = r.I32(), ItemData = r.Utf(),
        };
    }
}

using System.Collections.Generic;

namespace RotfReborn.Protocol
{
    // Client to server. Field order and types are the AIR client's writeToOutput (docs/air/kabam/rotmg/messaging/impl/outgoing).
    public sealed class Create : OutPacket
    {
        public int ClassType;
        public int SkinType;
        public string Signature;
        public override PacketId Id => PacketId.Create;
        public override void Write(WireWriter w)
        {
            w.I16(ClassType);
            w.I16(SkinType);
            w.Utf(Signature);
        }
    }

    public sealed class PlayerShoot : OutPacket
    {
        public int Time;
        public int BulletId;
        public int ContainerType;
        public WorldPos StartingPos;
        public float Angle;
        public int CameraAngle;
        public int MouseX;
        public int MouseY;
        public override PacketId Id => PacketId.PlayerShoot;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
            w.I32(BulletId);
            w.I32(ContainerType);
            StartingPos.Write(w);
            w.F32(Angle);
            w.U8(CameraAngle);
            w.U8(MouseX);
            w.U8(MouseY);
        }
    }

    public sealed class PlayerText : OutPacket
    {
        public string Text;
        public override PacketId Id => PacketId.PlayerText;
        public override void Write(WireWriter w)
        {
            w.Utf(Text);
        }
    }

    public sealed class UpdateAck : OutPacket
    {
        public override PacketId Id => PacketId.UpdateAck;
        public override void Write(WireWriter w) { }
    }

    public sealed class InvSwap : OutPacket
    {
        public SlotObject Slot1;
        public SlotObject Slot2;
        public override PacketId Id => PacketId.InvSwap;
        public override void Write(WireWriter w)
        {
            Slot1.Write(w);
            Slot2.Write(w);
        }
    }

    public sealed class UseItem : OutPacket
    {
        public int Time;
        public SlotObject Slot;
        public WorldPos UsePos;
        public int UseType;
        public float Angle;
        public override PacketId Id => PacketId.UseItem;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
            Slot.Write(w);
            UsePos.Write(w);
            w.U8(UseType);
            w.F32(Angle);
        }
    }

    public sealed class InvDrop : OutPacket
    {
        public SlotObject Slot;
        public override PacketId Id => PacketId.InvDrop;
        public override void Write(WireWriter w)
        {
            Slot.Write(w);
        }
    }

    public sealed class Pong : OutPacket
    {
        public int Serial;
        public int Time;
        public override PacketId Id => PacketId.Pong;
        public override void Write(WireWriter w)
        {
            w.I32(Serial);
            w.I32(Time);
        }
    }

    public sealed class Load : OutPacket
    {
        public int CharId;
        public string Signature;
        public override PacketId Id => PacketId.Load;
        public override void Write(WireWriter w)
        {
            w.I32(CharId);
            w.Utf(Signature);
        }
    }

    public sealed class Teleport : OutPacket
    {
        public int ObjectId;
        public override PacketId Id => PacketId.Teleport;
        public override void Write(WireWriter w)
        {
            w.I32(ObjectId);
        }
    }

    public sealed class UsePortal : OutPacket
    {
        public int ObjectId;
        public override PacketId Id => PacketId.UsePortal;
        public override void Write(WireWriter w)
        {
            w.I32(ObjectId);
        }
    }

    public sealed class Buy : OutPacket
    {
        public int ObjectId;
        public override PacketId Id => PacketId.Buy;
        public override void Write(WireWriter w)
        {
            w.I32(ObjectId);
        }
    }

    public sealed class GroundDamage : OutPacket
    {
        public int Time;
        public WorldPos Position;
        public override PacketId Id => PacketId.GroundDamage;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
            Position.Write(w);
        }
    }

    public sealed class PlayerHit : OutPacket
    {
        public int BulletId;
        public int ObjectId;
        public override PacketId Id => PacketId.PlayerHit;
        public override void Write(WireWriter w)
        {
            w.I32(BulletId);
            w.I32(ObjectId);
        }
    }

    public sealed class EnemyHit : OutPacket
    {
        public int Time;
        public int BulletId;
        public int TargetId;
        public override PacketId Id => PacketId.EnemyHit;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
            w.I32(BulletId);
            w.I32(TargetId);
        }
    }

    public sealed class AoeAck : OutPacket
    {
        public int Time;
        public WorldPos Position;
        public override PacketId Id => PacketId.AoeAck;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
            Position.Write(w);
        }
    }

    public sealed class ShootAck : OutPacket
    {
        public int Time;
        public override PacketId Id => PacketId.ShootAck;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
        }
    }

    public sealed class OtherHit : OutPacket
    {
        public int Time;
        public int BulletId;
        public int ObjectId;
        public int TargetId;
        public override PacketId Id => PacketId.OtherHit;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
            w.I32(BulletId);
            w.I32(ObjectId);
            w.I32(TargetId);
        }
    }

    public sealed class SquareHit : OutPacket
    {
        public int Time;
        public int BulletId;
        public int ObjectId;
        public override PacketId Id => PacketId.SquareHit;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
            w.I32(BulletId);
            w.I32(ObjectId);
        }
    }

    public sealed class GotoAck : OutPacket
    {
        public int Time;
        public override PacketId Id => PacketId.GotoAck;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
        }
    }

    public sealed class EditAccountList : OutPacket
    {
        public int ListId;
        public bool Add;
        public int ObjectId;
        public override PacketId Id => PacketId.EditAccountList;
        public override void Write(WireWriter w)
        {
            w.I32(ListId);
            w.Bool(Add);
            w.I32(ObjectId);
        }
    }

    public sealed class ChooseName : OutPacket
    {
        public string Name;
        public override PacketId Id => PacketId.ChooseName;
        public override void Write(WireWriter w)
        {
            w.Utf(Name);
        }
    }

    public sealed class CreateGuild : OutPacket
    {
        public string Name;
        public override PacketId Id => PacketId.CreateGuild;
        public override void Write(WireWriter w)
        {
            w.Utf(Name);
        }
    }

    public sealed class GuildRemove : OutPacket
    {
        public string Name;
        public override PacketId Id => PacketId.GuildRemove;
        public override void Write(WireWriter w)
        {
            w.Utf(Name);
        }
    }

    public sealed class GuildInvite : OutPacket
    {
        public string Name;
        public override PacketId Id => PacketId.GuildInvite;
        public override void Write(WireWriter w)
        {
            w.Utf(Name);
        }
    }

    public sealed class RequestTrade : OutPacket
    {
        public string Name;
        public override PacketId Id => PacketId.RequestTrade;
        public override void Write(WireWriter w)
        {
            w.Utf(Name);
        }
    }

    public sealed class ChangeTrade : OutPacket
    {
        public bool[] Offer;
        public override PacketId Id => PacketId.ChangeTrade;
        public override void Write(WireWriter w)
        {
            w.I16(Offer.Length); foreach (bool v in Offer) w.Bool(v);
        }
    }

    public sealed class AcceptTrade : OutPacket
    {
        public bool[] MyOffer;
        public bool[] YourOffer;
        public override PacketId Id => PacketId.AcceptTrade;
        public override void Write(WireWriter w)
        {
            w.I16(MyOffer.Length); foreach (bool v in MyOffer) w.Bool(v);
            w.I16(YourOffer.Length); foreach (bool v in YourOffer) w.Bool(v);
        }
    }

    public sealed class CancelTrade : OutPacket
    {
        public override PacketId Id => PacketId.CancelTrade;
        public override void Write(WireWriter w) { }
    }

    public sealed class Escape : OutPacket
    {
        public override PacketId Id => PacketId.Escape;
        public override void Write(WireWriter w) { }
    }

    public sealed class JoinGuild : OutPacket
    {
        public string GuildName;
        public override PacketId Id => PacketId.JoinGuild;
        public override void Write(WireWriter w)
        {
            w.Utf(GuildName);
        }
    }

    public sealed class ChangeGuildRank : OutPacket
    {
        public string Name;
        public int GuildRank;
        public override PacketId Id => PacketId.ChangeGuildRank;
        public override void Write(WireWriter w)
        {
            w.Utf(Name);
            w.I32(GuildRank);
        }
    }

    public sealed class PartyInvite : OutPacket
    {
        public string Name;
        public override PacketId Id => PacketId.PartyInvite;
        public override void Write(WireWriter w)
        {
            w.Utf(Name);
        }
    }

    public sealed class JoinParty : OutPacket
    {
        public string Leader;
        public int PartyId;
        public override PacketId Id => PacketId.JoinParty;
        public override void Write(WireWriter w)
        {
            w.Utf(Leader);
            w.I32(PartyId);
        }
    }

    public sealed class PotionStorageInteraction : OutPacket
    {
        public int Type;
        public int Action;
        public override PacketId Id => PacketId.PotionStorageInteraction;
        public override void Write(WireWriter w)
        {
            w.U8(Type);
            w.U8(Action);
        }
    }

    public sealed class MarketSearch : OutPacket
    {
        public int ItemType;
        public override PacketId Id => PacketId.MarketSearch;
        public override void Write(WireWriter w)
        {
            w.I32(ItemType);
        }
    }

    public sealed class MarketBuy : OutPacket
    {
        public int OfferId;
        public override PacketId Id => PacketId.MarketBuy;
        public override void Write(WireWriter w)
        {
            w.I32(OfferId);
        }
    }

    public sealed class MarketAdd : OutPacket
    {
        public byte[] Slots;
        public int Price;
        public int Currency;
        public int Hours;
        public override PacketId Id => PacketId.MarketAdd;
        public override void Write(WireWriter w)
        {
            w.U8(Slots.Length); w.Bytes(Slots);
            w.I32(Price);
            w.I32(Currency);
            w.I32(Hours);
        }
    }

    public sealed class MarketRemove : OutPacket
    {
        public int OfferId;
        public override PacketId Id => PacketId.MarketRemove;
        public override void Write(WireWriter w)
        {
            w.I32(OfferId);
        }
    }

    public sealed class MarketMyOffers : OutPacket
    {
        public override PacketId Id => PacketId.MarketMyOffers;
        public override void Write(WireWriter w) { }
    }

    public sealed class BreakdownSlot : OutPacket
    {
        public int Time;
        public int Slot;
        public int ObjectId;
        public override PacketId Id => PacketId.BreakdownSlot;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
            w.U8(Slot);
            w.I32(ObjectId);
        }
    }

    public sealed class ActivateTeleporter : OutPacket
    {
        public int Time;
        public WorldPos Position;
        public override PacketId Id => PacketId.ActivateTeleporter;
        public override void Write(WireWriter w)
        {
            w.I32(Time);
            Position.Write(w);
        }
    }

    public sealed class SaveSelectedRunes : OutPacket
    {
        public int[] CoreRuneIds;
        public int[] MiniRuneIds;
        public override PacketId Id => PacketId.SaveSelectedRunes;
        public override void Write(WireWriter w)
        {
            foreach (int v in CoreRuneIds) w.I32(v);
            foreach (int v in MiniRuneIds) w.I32(v);
        }
    }

    public sealed class SaveSkillTreeNodes : OutPacket
    {
        public int MainNode;
        public int[] Nodes;
        public override PacketId Id => PacketId.SaveSkillTreeNodes;
        public override void Write(WireWriter w)
        {
            w.I32(MainNode);
            w.I32(Nodes.Length); foreach (int v in Nodes) w.I32(v);
        }
    }

    public sealed class GuildUpgrade : OutPacket
    {
        public int UpgradeId;
        public override PacketId Id => PacketId.GuildUpgrade;
        public override void Write(WireWriter w)
        {
            w.I32(UpgradeId);
        }
    }

    public sealed class SetQuest : OutPacket
    {
        public int QuestObjectId;
        public override PacketId Id => PacketId.SetQuest;
        public override void Write(WireWriter w)
        {
            w.I32(QuestObjectId);
        }
    }

    public sealed class Reskin : OutPacket
    {
        public int SkinId;
        public int PetId = -1;
        public override PacketId Id => PacketId.Reskin;
        public override void Write(WireWriter w) { w.I32(SkinId); w.I32(PetId); }
    }

    public sealed class Hello : OutPacket
    {
        public const string Build = "2.7.0";
        /// <summary>Guid and Password are already RSA encrypted (LoginCipher). Signature is empty here in the AIR client.</summary>
        public string BuildVersion = Build, Guid = "", Password = "", Signature = "", MapJson = "";
        public int GameId, ClientSize, KeyTime; public byte[] Key = new byte[0]; public bool AllyShots = true, OtherPlayerParticles = true;
        public override PacketId Id => PacketId.Hello;
        public override void Write(WireWriter w)
        {
            w.Utf(BuildVersion); w.I32(GameId); w.Utf(Guid); w.Utf(Password); w.Utf(Signature); w.I32(ClientSize); w.I32(KeyTime);
            w.I16(Key.Length); w.Bytes(Key); w.Bool(AllyShots); w.Bool(OtherPlayerParticles);
            var map = System.Text.Encoding.UTF8.GetBytes(MapJson); w.I32(map.Length); w.Bytes(map);
        }
    }

    /// <summary>The answer to NewTick. Packets put in Batch (shots, hits...) ride inside it instead of being sent alone.</summary>
    public sealed class Move : OutPacket
    {
        public int TickId, Time; public WorldPos NewPosition; public List<MoveRecord> Records = new List<MoveRecord>();
        public BatchQueue Batch; public int Input, CameraAngle, MouseX, MouseY;
        public override PacketId Id => PacketId.Move;
        public override void Write(WireWriter w)
        {
            w.I32(TickId); w.I32(Time); NewPosition.Write(w); w.I16(Records.Count);
            foreach (var m in Records) { w.I32(m.Time); w.F32(m.X); w.F32(m.Y); }
            if (Batch == null) w.I16(0); else Batch.WriteTo(w);
            w.U8(Input); w.U8(CameraAngle); w.U8(MouseX); w.U8(MouseY);
        }
    }

    public sealed class BatchQueue
    {
        private readonly List<KeyValuePair<byte, byte[]>> queued = new List<KeyValuePair<byte, byte[]>>();
        public int Count => queued.Count;
        public void Enqueue(OutPacket p) { var w = new WireWriter(); p.Write(w); queued.Add(new KeyValuePair<byte, byte[]>((byte)p.Id, w.ToArray())); }
        public void Clear() => queued.Clear();
        public void WriteTo(WireWriter w)
        {
            int n = System.Math.Min(255, queued.Count); w.I16(n);
            for (int i = 0; i < n; i++) { w.U8(queued[i].Key); w.Bytes(queued[i].Value); }
            queued.RemoveRange(0, n);
        }
    }
}

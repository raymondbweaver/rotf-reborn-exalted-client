using System;

namespace RotfReborn.Protocol
{
    // Server to client. Field order and types are the AIR client's parseFromInput (docs/air/kabam/rotmg/messaging/impl/incoming).
    public sealed class Failure : InPacket
    {
        public int ErrorId;
        public string Description;
        public override PacketId Id => PacketId.Failure;
        public override void Read(WireReader r)
        {
            ErrorId = r.I32();
            Description = r.Utf();
        }
    }

    public sealed class CreateSuccess : InPacket
    {
        public int ObjectId;
        public int CharId;
        public override PacketId Id => PacketId.CreateSuccess;
        public override void Read(WireReader r)
        {
            ObjectId = r.I32();
            CharId = r.I32();
        }
    }

    public sealed class Text : InPacket
    {
        public string Name;
        public int ObjectId;
        public int NumStars;
        public byte BubbleTime;
        public string Recipient;
        public string Message;
        public string CleanText;
        public int NameColor;
        public int TextColor;
        public override PacketId Id => PacketId.Text;
        public override void Read(WireReader r)
        {
            Name = r.Utf();
            ObjectId = r.I32();
            NumStars = r.I32();
            BubbleTime = r.U8();
            Recipient = r.Utf();
            Message = r.Utf();
            CleanText = r.Utf();
            NameColor = r.I32();
            TextColor = r.I32();
        }
    }

    public sealed class ServerPlayerShoot : InPacket
    {
        public int BulletId;
        public int OwnerId;
        public int ContainerType;
        public WorldPos StartingPos;
        public float Angle;
        public int Damage;
        public override PacketId Id => PacketId.ServerPlayerShoot;
        public override void Read(WireReader r)
        {
            BulletId = r.I32();
            OwnerId = r.I32();
            ContainerType = r.I32();
            StartingPos = WorldPos.Read(r);
            Angle = r.F32();
            Damage = r.I32();
        }
    }

    public sealed class Notification : InPacket
    {
        public int ObjectId;
        public string Message;
        public int Color;
        public int PlayerId;
        public int AddParticles;
        public override PacketId Id => PacketId.Notification;
        public override void Read(WireReader r)
        {
            ObjectId = r.I32();
            Message = r.Utf();
            Color = r.I32();
            PlayerId = r.I32();
            AddParticles = r.I32();
        }
    }

    public sealed class NewTick : InPacket
    {
        public int TickId;
        public int TickTime;
        public ObjectStatus[] Statuses;
        public override PacketId Id => PacketId.NewTick;
        public override void Read(WireReader r)
        {
            TickId = r.I32();
            TickTime = r.I32();
            Statuses = Array(r, ObjectStatus.Read);
        }
    }

    public sealed class ShowEffect : InPacket
    {
        public byte EffectType;
        public int TargetObjectId;
        public WorldPos Pos1;
        public WorldPos Pos2;
        public int Color;
        public int Duration;
        public ushort ObjectType;
        public override PacketId Id => PacketId.ShowEffect;
        public override void Read(WireReader r)
        {
            EffectType = r.U8();
            TargetObjectId = r.I32();
            Pos1 = WorldPos.Read(r);
            Pos2 = WorldPos.Read(r);
            Color = r.I32();
            Duration = r.I32();
            ObjectType = r.U16();
        }
    }

    public sealed class Goto : InPacket
    {
        public int ObjectId;
        public WorldPos Pos;
        public override PacketId Id => PacketId.Goto;
        public override void Read(WireReader r)
        {
            ObjectId = r.I32();
            Pos = WorldPos.Read(r);
        }
    }

    public sealed class InvResult : InPacket
    {
        public int Result;
        public override PacketId Id => PacketId.InvResult;
        public override void Read(WireReader r)
        {
            Result = r.I32();
        }
    }

    public sealed class Reconnect : InPacket
    {
        public string Name;
        public string Host;
        public int Port;
        public int GameId;
        public int KeyTime;
        public byte[] Key;
        public override PacketId Id => PacketId.Reconnect;
        public override void Read(WireReader r)
        {
            Name = r.Utf();
            Host = r.Utf();
            Port = r.I32();
            GameId = r.I32();
            KeyTime = r.I32();
            Key = r.Bytes(Count(r));
        }
    }

    public sealed class Ping : InPacket
    {
        public int Serial;
        public int RoundTripTime;
        public override PacketId Id => PacketId.Ping;
        public override void Read(WireReader r)
        {
            Serial = r.I32();
            RoundTripTime = r.I32();
        }
    }

    public sealed class MapInfo : InPacket
    {
        public int Width;
        public int Height;
        public string Name;
        public string DisplayName;
        public uint Seed;
        public sbyte Background;
        public sbyte Difficulty;
        public bool AllowPlayerTeleport;
        public bool ShowDisplays;
        public string Music;
        public bool DisableShooting;
        public bool DisableAbilities;
        public override PacketId Id => PacketId.MapInfo;
        public override void Read(WireReader r)
        {
            Width = r.I32();
            Height = r.I32();
            Name = r.Utf();
            DisplayName = r.Utf();
            Seed = r.U32();
            Background = r.I8();
            Difficulty = r.I8();
            AllowPlayerTeleport = r.Bool();
            ShowDisplays = r.Bool();
            Music = r.Utf();
            DisableShooting = r.Bool();
            DisableAbilities = r.Bool();
        }
    }

    public sealed class BuyResult : InPacket
    {
        public int Result;
        public string Message;
        public override PacketId Id => PacketId.BuyResult;
        public override void Read(WireReader r)
        {
            Result = r.I32();
            Message = r.Utf();
        }
    }

    public sealed class Aoe : InPacket
    {
        public WorldPos Pos;
        public float Radius;
        public ushort Damage;
        public byte Effect;
        public float Duration;
        public ushort OrigType;
        public int Color;
        public override PacketId Id => PacketId.Aoe;
        public override void Read(WireReader r)
        {
            Pos = WorldPos.Read(r);
            Radius = r.F32();
            Damage = r.U16();
            Effect = r.U8();
            Duration = r.F32();
            OrigType = r.U16();
            Color = r.I32();
        }
    }

    public sealed class AccountList : InPacket
    {
        public int ListId;
        public string[] AccountIds;
        public override PacketId Id => PacketId.AccountList;
        public override void Read(WireReader r)
        {
            ListId = r.I32();
            AccountIds = Array(r, x => x.Utf());
        }
    }

    public sealed class QuestObjId : InPacket
    {
        public int ObjectId;
        public override PacketId Id => PacketId.QuestObjId;
        public override void Read(WireReader r)
        {
            ObjectId = r.I32();
        }
    }

    public sealed class NameResult : InPacket
    {
        public bool Success;
        public string ErrorText;
        public override PacketId Id => PacketId.NameResult;
        public override void Read(WireReader r)
        {
            Success = r.Bool();
            ErrorText = r.Utf();
        }
    }

    public sealed class GuildResult : InPacket
    {
        public bool Success;
        public string ErrorText;
        public override PacketId Id => PacketId.GuildResult;
        public override void Read(WireReader r)
        {
            Success = r.Bool();
            ErrorText = r.Utf();
        }
    }

    public sealed class AllyShoot : InPacket
    {
        public int OwnerId;
        public int ContainerType;
        public ushort BulletId;
        public byte NumShots;
        public float StartAngle;
        public float AngleInc;
        public override PacketId Id => PacketId.AllyShoot;
        public override void Read(WireReader r)
        {
            OwnerId = r.I32();
            ContainerType = r.I32();
            BulletId = r.U16();
            NumShots = r.U8();
            StartAngle = DecodeAngle(r.U16());
            AngleInc = DecodeAngle(r.U16());
        }
    }

    public sealed class TradeRequested : InPacket
    {
        public string Name;
        public override PacketId Id => PacketId.TradeRequested;
        public override void Read(WireReader r)
        {
            Name = r.Utf();
        }
    }

    public sealed class TradeStart : InPacket
    {
        public TradeItem[] MyItems;
        public string YourName;
        public TradeItem[] YourItems;
        public override PacketId Id => PacketId.TradeStart;
        public override void Read(WireReader r)
        {
            MyItems = Array(r, TradeItem.Read);
            YourName = r.Utf();
            YourItems = Array(r, TradeItem.Read);
        }
    }

    public sealed class TradeChanged : InPacket
    {
        public bool[] Offer;
        public override PacketId Id => PacketId.TradeChanged;
        public override void Read(WireReader r)
        {
            Offer = Array(r, x => x.Bool());
        }
    }

    public sealed class TradeDone : InPacket
    {
        public int Code;
        public string Description;
        public override PacketId Id => PacketId.TradeDone;
        public override void Read(WireReader r)
        {
            Code = r.I32();
            Description = r.Utf();
        }
    }

    public sealed class TradeAccepted : InPacket
    {
        public bool[] MyOffer;
        public bool[] YourOffer;
        public override PacketId Id => PacketId.TradeAccepted;
        public override void Read(WireReader r)
        {
            MyOffer = Array(r, x => x.Bool());
            YourOffer = Array(r, x => x.Bool());
        }
    }

    public sealed class ClientStat : InPacket
    {
        public string Name;
        public int Value;
        public override PacketId Id => PacketId.ClientStat;
        public override void Read(WireReader r)
        {
            Name = r.Utf();
            Value = r.I32();
        }
    }

    public sealed class InvitedToGuild : InPacket
    {
        public string Name;
        public string GuildName;
        public override PacketId Id => PacketId.InvitedToGuild;
        public override void Read(WireReader r)
        {
            Name = r.Utf();
            GuildName = r.Utf();
        }
    }

    public sealed class PlaySound : InPacket
    {
        public int OwnerId;
        public byte SoundId;
        public override PacketId Id => PacketId.PlaySound;
        public override void Read(WireReader r)
        {
            OwnerId = r.I32();
            SoundId = r.U8();
        }
    }

    public sealed class GlobalNotification : InPacket
    {
        public int Type;
        public string Text;
        public override PacketId Id => PacketId.GlobalNotification;
        public override void Read(WireReader r)
        {
            Type = r.I32();
            Text = r.Utf();
        }
    }

    public sealed class InvitedToParty : InPacket
    {
        public string Name;
        public int PartyId;
        public override PacketId Id => PacketId.InvitedToParty;
        public override void Read(WireReader r)
        {
            Name = r.Utf();
            PartyId = r.I32();
        }
    }

    public sealed class SwitchMusic : InPacket
    {
        public string Music;
        public override PacketId Id => PacketId.SwitchMusic;
        public override void Read(WireReader r)
        {
            Music = r.Utf();
        }
    }

    public sealed class MarketSearchResult : InPacket
    {
        public MarketOffer[] Results;
        public string Description;
        public override PacketId Id => PacketId.MarketSearchResult;
        public override void Read(WireReader r)
        {
            Results = Array(r, MarketOffer.Read);
            Description = r.Utf();
        }
    }

    public sealed class MarketBuyResult : InPacket
    {
        public int Code;
        public string Description;
        public int OfferId;
        public override PacketId Id => PacketId.MarketBuyResult;
        public override void Read(WireReader r)
        {
            Code = r.I32();
            Description = r.Utf();
            OfferId = r.I32();
        }
    }

    public sealed class MarketAddResult : InPacket
    {
        public int Code;
        public string Description;
        public override PacketId Id => PacketId.MarketAddResult;
        public override void Read(WireReader r)
        {
            Code = r.I32();
            Description = r.Utf();
        }
    }

    public sealed class MarketRemoveResult : InPacket
    {
        public int Code;
        public string Description;
        public override PacketId Id => PacketId.MarketRemoveResult;
        public override void Read(WireReader r)
        {
            Code = r.I32();
            Description = r.Utf();
        }
    }

    public sealed class MarketMyOffersResult : InPacket
    {
        public MarketOffer[] Results;
        public override PacketId Id => PacketId.MarketMyOffersResult;
        public override void Read(WireReader r)
        {
            Results = Array(r, MarketOffer.Read);
        }
    }

    public sealed class ImminentArenaWave : InPacket
    {
        public int CurrentRuntime;
        public int Wave;
        public int CurrentState;
        public override PacketId Id => PacketId.ImminentArenaWave;
        public override void Read(WireReader r)
        {
            CurrentRuntime = r.I32();
            Wave = r.I32();
            CurrentState = r.I32();
        }
    }

    public sealed class PopupNotification : InPacket
    {
        public string Name;
        public override PacketId Id => PacketId.PopupNotification;
        public override void Read(WireReader r)
        {
            Name = r.Utf();
        }
    }

    public sealed class ReceiveUniversal : InPacket
    {
        public int ActionId;
        public int ActionType;
        public override PacketId Id => PacketId.ReceiveUniversal;
        public override void Read(WireReader r)
        {
            ActionId = r.I32();
            ActionType = r.I32();
        }
    }

    public sealed class Damage : InPacket
    {
        public int TargetId; public byte[] Effects; public int Amount; public bool Kill; public int BulletId, ObjectId; public bool Pierce;
        public override PacketId Id => PacketId.Damage;
        public override void Read(WireReader r)
        {
            TargetId = r.I32(); Effects = r.Bytes(r.U8()); Amount = r.I32(); Kill = r.Bool();
            BulletId = r.I32(); ObjectId = r.I32(); Pierce = r.Bool();
        }
    }

    public sealed class Update : InPacket
    {
        public GroundTile[] Tiles; public NewObject[] NewObjects; public int[] Drops;
        public override PacketId Id => PacketId.Update;
        public override void Read(WireReader r)
        {
            Tiles = Array(r, x => new GroundTile { X = x.I16(), Y = x.I16(), Type = x.I32() });
            NewObjects = Array(r, x => new NewObject { ObjectType = x.I32(), Status = ObjectStatus.Read(x) });
            Drops = Array(r, x => x.I32());
        }
    }

    public sealed class Death : InPacket
    {
        public int AccountId, CharId; public string KilledBy; public bool FakeDeath;
        public override PacketId Id => PacketId.Death;
        public override void Read(WireReader r) { AccountId = r.I32(); CharId = r.I32(); KilledBy = r.Utf(); FakeDeath = r.BytesAvailable > 0 && r.Bool(); }
    }

    public sealed class EnemyShoot : InPacket
    {
        public int BulletId, OwnerId; public byte BulletType; public WorldPos StartingPos; public float Angle; public int Damage; public byte NumShots = 1; public float AngleInc;
        public override PacketId Id => PacketId.EnemyShoot;
        public override void Read(WireReader r)
        {
            BulletId = r.I32(); OwnerId = r.I32(); BulletType = r.U8(); StartingPos = WorldPos.Read(r); Angle = r.F32(); Damage = r.I32();
            if (r.BytesAvailable > 0) { NumShots = r.U8(); AngleInc = r.F32(); }
        }
    }

    /// <summary>A picture as rows of ARGB pixels.</summary>
    public sealed class Pic : InPacket
    {
        public int Width, Height; public byte[] Argb;
        public override PacketId Id => PacketId.Pic;
        public override void Read(WireReader r) { Width = r.I32(); Height = r.I32(); Argb = r.Bytes(checked(Width * Height * 4)); }
    }

    public sealed class FileData : InPacket
    {
        public string Filename, Contents;
        public override PacketId Id => PacketId.File;
        public override void Read(WireReader r) { Filename = r.Utf(); Contents = r.UtfBytes(r.I32()); }
    }

    public static class PacketFactory
    {
        /// <summary>A blank packet to read into, or null for an id the client does not know.</summary>
        public static InPacket Incoming(byte id)
        {
            switch ((PacketId)id)
            {
                case PacketId.Failure: return new Failure();
                case PacketId.CreateSuccess: return new CreateSuccess();
                case PacketId.Text: return new Text();
                case PacketId.ServerPlayerShoot: return new ServerPlayerShoot();
                case PacketId.Notification: return new Notification();
                case PacketId.NewTick: return new NewTick();
                case PacketId.ShowEffect: return new ShowEffect();
                case PacketId.Goto: return new Goto();
                case PacketId.InvResult: return new InvResult();
                case PacketId.Reconnect: return new Reconnect();
                case PacketId.Ping: return new Ping();
                case PacketId.MapInfo: return new MapInfo();
                case PacketId.BuyResult: return new BuyResult();
                case PacketId.Aoe: return new Aoe();
                case PacketId.AccountList: return new AccountList();
                case PacketId.QuestObjId: return new QuestObjId();
                case PacketId.NameResult: return new NameResult();
                case PacketId.GuildResult: return new GuildResult();
                case PacketId.AllyShoot: return new AllyShoot();
                case PacketId.TradeRequested: return new TradeRequested();
                case PacketId.TradeStart: return new TradeStart();
                case PacketId.TradeChanged: return new TradeChanged();
                case PacketId.TradeDone: return new TradeDone();
                case PacketId.TradeAccepted: return new TradeAccepted();
                case PacketId.ClientStat: return new ClientStat();
                case PacketId.InvitedToGuild: return new InvitedToGuild();
                case PacketId.PlaySound: return new PlaySound();
                case PacketId.GlobalNotification: return new GlobalNotification();
                case PacketId.InvitedToParty: return new InvitedToParty();
                case PacketId.SwitchMusic: return new SwitchMusic();
                case PacketId.MarketSearchResult: return new MarketSearchResult();
                case PacketId.MarketBuyResult: return new MarketBuyResult();
                case PacketId.MarketAddResult: return new MarketAddResult();
                case PacketId.MarketRemoveResult: return new MarketRemoveResult();
                case PacketId.MarketMyOffersResult: return new MarketMyOffersResult();
                case PacketId.ImminentArenaWave: return new ImminentArenaWave();
                case PacketId.PopupNotification: return new PopupNotification();
                case PacketId.ReceiveUniversal: return new ReceiveUniversal();
                case PacketId.Damage: return new Damage();
                case PacketId.Update: return new Update();
                case PacketId.Death: return new Death();
                case PacketId.EnemyShoot: return new EnemyShoot();
                case PacketId.Pic: return new Pic();
                case PacketId.File: return new FileData();
                default: return null;
            }
        }
    }
}

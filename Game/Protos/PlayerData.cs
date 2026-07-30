// Decompiled with JetBrains decompiler
// Type: Protos.PlayerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PlayerData : 
  IMessage<PlayerData>,
  IMessage,
  IEquatable<PlayerData>,
  IDeepCloneable<PlayerData>
{
  private static readonly MessageParser<PlayerData> _parser = new MessageParser<PlayerData>((Func<PlayerData>) (() => new PlayerData()));
  private UnknownFieldSet _unknownFields;
  public const int LevelFieldNumber = 1;
  private int level_;
  public const int ExpFieldNumber = 2;
  private int exp_;
  public const int NickNameFieldNumber = 3;
  private string nickName_ = "";
  public const int ContractExpFieldNumber = 4;
  private int contractExp_;
  public const int ContractRefreshTimeStampFieldNumber = 5;
  private long contractRefreshTimeStamp_;
  public const int FrameCatCapacityFieldNumber = 6;
  private int frameCatCapacity_;
  public const int MechaCatCapacityFieldNumber = 7;
  private int mechaCatCapacity_;
  public const int ServantCatCapacityFieldNumber = 8;
  private int servantCatCapacity_;
  public const int TowerCatCapacityFieldNumber = 9;
  private int towerCatCapacity_;
  public const int RivenModCapacityFieldNumber = 10;
  private int rivenModCapacity_;
  public const int ContractUnlockFieldNumber = 11;
  private bool contractUnlock_;
  public const int PetCaptureRankFieldNumber = 12;
  private int petCaptureRank_;
  public const int PetCatCapacityFieldNumber = 13;
  private int petCatCapacity_;
  public const int IntroduceFieldNumber = 14;
  private string introduce_ = "";
  public const int WeaponCapacityFieldNumber = 15;
  private int weaponCapacity_;
  public const int IconFieldNumber = 16 /*0x10*/;
  private string icon_ = "";
  public const int IconFrameFieldNumber = 17;
  private string iconFrame_ = "";
  public const int ThemeFieldNumber = 18;
  private string theme_ = "";
  public const int DiscountFieldNumber = 19;
  private int discount_;
  public const int DiscountExpireTimestampFieldNumber = 20;
  private long discountExpireTimestamp_;
  public const int ModCatCapacityFieldNumber = 21;
  private int modCatCapacity_;
  public const int GearCatCapacityFieldNumber = 22;
  private int gearCatCapacity_;
  public const int RivenModCapacityLimitFieldNumber = 23;
  private int rivenModCapacityLimit_;
  public const int TradeOrderLimitFieldNumber = 24;
  private int tradeOrderLimit_;
  public const int AuctionOrderLimitFieldNumber = 25;
  private int auctionOrderLimit_;
  public const int MarketDealLimitFieldNumber = 26;
  private int marketDealLimit_;
  public const int FrameSkillLevelExtraMaxFieldNumber = 27;
  private int frameSkillLevelExtraMax_;
  public const int WeaponActiveSlotExtraMaxFieldNumber = 28;
  private int weaponActiveSlotExtraMax_;
  public const int FurnitureSlotMaxFieldNumber = 29;
  private int furnitureSlotMax_;
  public const int TitleFieldNumber = 30;
  private string title_ = "";
  public const int BackIDFieldNumber = 31 /*0x1F*/;
  private int backID_;
  public const int BackLengthFieldNumber = 32 /*0x20*/;
  private long backLength_;
  public const int SquadSlotFieldNumber = 33;
  private int squadSlot_;

  [DebuggerNonUserCode]
  public static MessageParser<PlayerData> Parser => PlayerData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlayerData.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlayerData()
  {
  }

  [DebuggerNonUserCode]
  public PlayerData(PlayerData other)
    : this()
  {
    this.level_ = other.level_;
    this.exp_ = other.exp_;
    this.nickName_ = other.nickName_;
    this.contractExp_ = other.contractExp_;
    this.contractRefreshTimeStamp_ = other.contractRefreshTimeStamp_;
    this.frameCatCapacity_ = other.frameCatCapacity_;
    this.mechaCatCapacity_ = other.mechaCatCapacity_;
    this.servantCatCapacity_ = other.servantCatCapacity_;
    this.towerCatCapacity_ = other.towerCatCapacity_;
    this.rivenModCapacity_ = other.rivenModCapacity_;
    this.contractUnlock_ = other.contractUnlock_;
    this.petCaptureRank_ = other.petCaptureRank_;
    this.petCatCapacity_ = other.petCatCapacity_;
    this.introduce_ = other.introduce_;
    this.weaponCapacity_ = other.weaponCapacity_;
    this.icon_ = other.icon_;
    this.iconFrame_ = other.iconFrame_;
    this.theme_ = other.theme_;
    this.discount_ = other.discount_;
    this.discountExpireTimestamp_ = other.discountExpireTimestamp_;
    this.modCatCapacity_ = other.modCatCapacity_;
    this.gearCatCapacity_ = other.gearCatCapacity_;
    this.rivenModCapacityLimit_ = other.rivenModCapacityLimit_;
    this.tradeOrderLimit_ = other.tradeOrderLimit_;
    this.auctionOrderLimit_ = other.auctionOrderLimit_;
    this.marketDealLimit_ = other.marketDealLimit_;
    this.frameSkillLevelExtraMax_ = other.frameSkillLevelExtraMax_;
    this.weaponActiveSlotExtraMax_ = other.weaponActiveSlotExtraMax_;
    this.furnitureSlotMax_ = other.furnitureSlotMax_;
    this.title_ = other.title_;
    this.backID_ = other.backID_;
    this.backLength_ = other.backLength_;
    this.squadSlot_ = other.squadSlot_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlayerData Clone() => new PlayerData(this);

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public int Exp
  {
    get => this.exp_;
    set => this.exp_ = value;
  }

  [DebuggerNonUserCode]
  public string NickName
  {
    get => this.nickName_;
    set => this.nickName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int ContractExp
  {
    get => this.contractExp_;
    set => this.contractExp_ = value;
  }

  [DebuggerNonUserCode]
  public long ContractRefreshTimeStamp
  {
    get => this.contractRefreshTimeStamp_;
    set => this.contractRefreshTimeStamp_ = value;
  }

  [DebuggerNonUserCode]
  public int FrameCatCapacity
  {
    get => this.frameCatCapacity_;
    set => this.frameCatCapacity_ = value;
  }

  [DebuggerNonUserCode]
  public int MechaCatCapacity
  {
    get => this.mechaCatCapacity_;
    set => this.mechaCatCapacity_ = value;
  }

  [DebuggerNonUserCode]
  public int ServantCatCapacity
  {
    get => this.servantCatCapacity_;
    set => this.servantCatCapacity_ = value;
  }

  [DebuggerNonUserCode]
  public int TowerCatCapacity
  {
    get => this.towerCatCapacity_;
    set => this.towerCatCapacity_ = value;
  }

  [DebuggerNonUserCode]
  public int RivenModCapacity
  {
    get => this.rivenModCapacity_;
    set => this.rivenModCapacity_ = value;
  }

  [DebuggerNonUserCode]
  public bool ContractUnlock
  {
    get => this.contractUnlock_;
    set => this.contractUnlock_ = value;
  }

  [DebuggerNonUserCode]
  public int PetCaptureRank
  {
    get => this.petCaptureRank_;
    set => this.petCaptureRank_ = value;
  }

  [DebuggerNonUserCode]
  public int PetCatCapacity
  {
    get => this.petCatCapacity_;
    set => this.petCatCapacity_ = value;
  }

  [DebuggerNonUserCode]
  public string Introduce
  {
    get => this.introduce_;
    set => this.introduce_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int WeaponCapacity
  {
    get => this.weaponCapacity_;
    set => this.weaponCapacity_ = value;
  }

  [DebuggerNonUserCode]
  public string Icon
  {
    get => this.icon_;
    set => this.icon_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string IconFrame
  {
    get => this.iconFrame_;
    set => this.iconFrame_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Theme
  {
    get => this.theme_;
    set => this.theme_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Discount
  {
    get => this.discount_;
    set => this.discount_ = value;
  }

  [DebuggerNonUserCode]
  public long DiscountExpireTimestamp
  {
    get => this.discountExpireTimestamp_;
    set => this.discountExpireTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public int ModCatCapacity
  {
    get => this.modCatCapacity_;
    set => this.modCatCapacity_ = value;
  }

  [DebuggerNonUserCode]
  public int GearCatCapacity
  {
    get => this.gearCatCapacity_;
    set => this.gearCatCapacity_ = value;
  }

  [DebuggerNonUserCode]
  public int RivenModCapacityLimit
  {
    get => this.rivenModCapacityLimit_;
    set => this.rivenModCapacityLimit_ = value;
  }

  [DebuggerNonUserCode]
  public int TradeOrderLimit
  {
    get => this.tradeOrderLimit_;
    set => this.tradeOrderLimit_ = value;
  }

  [DebuggerNonUserCode]
  public int AuctionOrderLimit
  {
    get => this.auctionOrderLimit_;
    set => this.auctionOrderLimit_ = value;
  }

  [DebuggerNonUserCode]
  public int MarketDealLimit
  {
    get => this.marketDealLimit_;
    set => this.marketDealLimit_ = value;
  }

  [DebuggerNonUserCode]
  public int FrameSkillLevelExtraMax
  {
    get => this.frameSkillLevelExtraMax_;
    set => this.frameSkillLevelExtraMax_ = value;
  }

  [DebuggerNonUserCode]
  public int WeaponActiveSlotExtraMax
  {
    get => this.weaponActiveSlotExtraMax_;
    set => this.weaponActiveSlotExtraMax_ = value;
  }

  [DebuggerNonUserCode]
  public int FurnitureSlotMax
  {
    get => this.furnitureSlotMax_;
    set => this.furnitureSlotMax_ = value;
  }

  [DebuggerNonUserCode]
  public string Title
  {
    get => this.title_;
    set => this.title_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int BackID
  {
    get => this.backID_;
    set => this.backID_ = value;
  }

  [DebuggerNonUserCode]
  public long BackLength
  {
    get => this.backLength_;
    set => this.backLength_ = value;
  }

  [DebuggerNonUserCode]
  public int SquadSlot
  {
    get => this.squadSlot_;
    set => this.squadSlot_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlayerData);

  [DebuggerNonUserCode]
  public bool Equals(PlayerData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Level == other.Level && this.Exp == other.Exp && !(this.NickName != other.NickName) && this.ContractExp == other.ContractExp && this.ContractRefreshTimeStamp == other.ContractRefreshTimeStamp && this.FrameCatCapacity == other.FrameCatCapacity && this.MechaCatCapacity == other.MechaCatCapacity && this.ServantCatCapacity == other.ServantCatCapacity && this.TowerCatCapacity == other.TowerCatCapacity && this.RivenModCapacity == other.RivenModCapacity && this.ContractUnlock == other.ContractUnlock && this.PetCaptureRank == other.PetCaptureRank && this.PetCatCapacity == other.PetCatCapacity && !(this.Introduce != other.Introduce) && this.WeaponCapacity == other.WeaponCapacity && !(this.Icon != other.Icon) && !(this.IconFrame != other.IconFrame) && !(this.Theme != other.Theme) && this.Discount == other.Discount && this.DiscountExpireTimestamp == other.DiscountExpireTimestamp && this.ModCatCapacity == other.ModCatCapacity && this.GearCatCapacity == other.GearCatCapacity && this.RivenModCapacityLimit == other.RivenModCapacityLimit && this.TradeOrderLimit == other.TradeOrderLimit && this.AuctionOrderLimit == other.AuctionOrderLimit && this.MarketDealLimit == other.MarketDealLimit && this.FrameSkillLevelExtraMax == other.FrameSkillLevelExtraMax && this.WeaponActiveSlotExtraMax == other.WeaponActiveSlotExtraMax && this.FurnitureSlotMax == other.FurnitureSlotMax && !(this.Title != other.Title) && this.BackID == other.BackID && this.BackLength == other.BackLength && this.SquadSlot == other.SquadSlot && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.Level != 0)
    {
      int num2 = hashCode1;
      num1 = this.Level;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Exp != 0)
    {
      int num3 = hashCode1;
      num1 = this.Exp;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.NickName.Length != 0)
      hashCode1 ^= this.NickName.GetHashCode();
    if (this.ContractExp != 0)
    {
      int num4 = hashCode1;
      num1 = this.ContractExp;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    long num5;
    if (this.ContractRefreshTimeStamp != 0L)
    {
      int num6 = hashCode1;
      num5 = this.ContractRefreshTimeStamp;
      int hashCode5 = num5.GetHashCode();
      hashCode1 = num6 ^ hashCode5;
    }
    if (this.FrameCatCapacity != 0)
    {
      int num7 = hashCode1;
      num1 = this.FrameCatCapacity;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num7 ^ hashCode6;
    }
    if (this.MechaCatCapacity != 0)
    {
      int num8 = hashCode1;
      num1 = this.MechaCatCapacity;
      int hashCode7 = num1.GetHashCode();
      hashCode1 = num8 ^ hashCode7;
    }
    if (this.ServantCatCapacity != 0)
    {
      int num9 = hashCode1;
      num1 = this.ServantCatCapacity;
      int hashCode8 = num1.GetHashCode();
      hashCode1 = num9 ^ hashCode8;
    }
    if (this.TowerCatCapacity != 0)
    {
      int num10 = hashCode1;
      num1 = this.TowerCatCapacity;
      int hashCode9 = num1.GetHashCode();
      hashCode1 = num10 ^ hashCode9;
    }
    if (this.RivenModCapacity != 0)
    {
      int num11 = hashCode1;
      num1 = this.RivenModCapacity;
      int hashCode10 = num1.GetHashCode();
      hashCode1 = num11 ^ hashCode10;
    }
    if (this.ContractUnlock)
      hashCode1 ^= this.ContractUnlock.GetHashCode();
    if (this.PetCaptureRank != 0)
    {
      int num12 = hashCode1;
      num1 = this.PetCaptureRank;
      int hashCode11 = num1.GetHashCode();
      hashCode1 = num12 ^ hashCode11;
    }
    if (this.PetCatCapacity != 0)
    {
      int num13 = hashCode1;
      num1 = this.PetCatCapacity;
      int hashCode12 = num1.GetHashCode();
      hashCode1 = num13 ^ hashCode12;
    }
    if (this.Introduce.Length != 0)
      hashCode1 ^= this.Introduce.GetHashCode();
    if (this.WeaponCapacity != 0)
    {
      int num14 = hashCode1;
      num1 = this.WeaponCapacity;
      int hashCode13 = num1.GetHashCode();
      hashCode1 = num14 ^ hashCode13;
    }
    if (this.Icon.Length != 0)
      hashCode1 ^= this.Icon.GetHashCode();
    if (this.IconFrame.Length != 0)
      hashCode1 ^= this.IconFrame.GetHashCode();
    if (this.Theme.Length != 0)
      hashCode1 ^= this.Theme.GetHashCode();
    if (this.Discount != 0)
    {
      int num15 = hashCode1;
      num1 = this.Discount;
      int hashCode14 = num1.GetHashCode();
      hashCode1 = num15 ^ hashCode14;
    }
    if (this.DiscountExpireTimestamp != 0L)
    {
      int num16 = hashCode1;
      num5 = this.DiscountExpireTimestamp;
      int hashCode15 = num5.GetHashCode();
      hashCode1 = num16 ^ hashCode15;
    }
    if (this.ModCatCapacity != 0)
    {
      int num17 = hashCode1;
      num1 = this.ModCatCapacity;
      int hashCode16 = num1.GetHashCode();
      hashCode1 = num17 ^ hashCode16;
    }
    if (this.GearCatCapacity != 0)
    {
      int num18 = hashCode1;
      num1 = this.GearCatCapacity;
      int hashCode17 = num1.GetHashCode();
      hashCode1 = num18 ^ hashCode17;
    }
    if (this.RivenModCapacityLimit != 0)
    {
      int num19 = hashCode1;
      num1 = this.RivenModCapacityLimit;
      int hashCode18 = num1.GetHashCode();
      hashCode1 = num19 ^ hashCode18;
    }
    if (this.TradeOrderLimit != 0)
    {
      int num20 = hashCode1;
      num1 = this.TradeOrderLimit;
      int hashCode19 = num1.GetHashCode();
      hashCode1 = num20 ^ hashCode19;
    }
    if (this.AuctionOrderLimit != 0)
    {
      int num21 = hashCode1;
      num1 = this.AuctionOrderLimit;
      int hashCode20 = num1.GetHashCode();
      hashCode1 = num21 ^ hashCode20;
    }
    if (this.MarketDealLimit != 0)
    {
      int num22 = hashCode1;
      num1 = this.MarketDealLimit;
      int hashCode21 = num1.GetHashCode();
      hashCode1 = num22 ^ hashCode21;
    }
    if (this.FrameSkillLevelExtraMax != 0)
    {
      int num23 = hashCode1;
      num1 = this.FrameSkillLevelExtraMax;
      int hashCode22 = num1.GetHashCode();
      hashCode1 = num23 ^ hashCode22;
    }
    if (this.WeaponActiveSlotExtraMax != 0)
    {
      int num24 = hashCode1;
      num1 = this.WeaponActiveSlotExtraMax;
      int hashCode23 = num1.GetHashCode();
      hashCode1 = num24 ^ hashCode23;
    }
    if (this.FurnitureSlotMax != 0)
    {
      int num25 = hashCode1;
      num1 = this.FurnitureSlotMax;
      int hashCode24 = num1.GetHashCode();
      hashCode1 = num25 ^ hashCode24;
    }
    if (this.Title.Length != 0)
      hashCode1 ^= this.Title.GetHashCode();
    if (this.BackID != 0)
    {
      int num26 = hashCode1;
      num1 = this.BackID;
      int hashCode25 = num1.GetHashCode();
      hashCode1 = num26 ^ hashCode25;
    }
    if (this.BackLength != 0L)
    {
      int num27 = hashCode1;
      num5 = this.BackLength;
      int hashCode26 = num5.GetHashCode();
      hashCode1 = num27 ^ hashCode26;
    }
    if (this.SquadSlot != 0)
    {
      int num28 = hashCode1;
      num1 = this.SquadSlot;
      int hashCode27 = num1.GetHashCode();
      hashCode1 = num28 ^ hashCode27;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Level);
    }
    if (this.Exp != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Exp);
    }
    if (this.NickName.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.NickName);
    }
    if (this.ContractExp != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ContractExp);
    }
    if (this.ContractRefreshTimeStamp != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.ContractRefreshTimeStamp);
    }
    if (this.FrameCatCapacity != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.FrameCatCapacity);
    }
    if (this.MechaCatCapacity != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.MechaCatCapacity);
    }
    if (this.ServantCatCapacity != 0)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt32(this.ServantCatCapacity);
    }
    if (this.TowerCatCapacity != 0)
    {
      output.WriteRawTag((byte) 72);
      output.WriteInt32(this.TowerCatCapacity);
    }
    if (this.RivenModCapacity != 0)
    {
      output.WriteRawTag((byte) 80 /*0x50*/);
      output.WriteInt32(this.RivenModCapacity);
    }
    if (this.ContractUnlock)
    {
      output.WriteRawTag((byte) 88);
      output.WriteBool(this.ContractUnlock);
    }
    if (this.PetCaptureRank != 0)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteInt32(this.PetCaptureRank);
    }
    if (this.PetCatCapacity != 0)
    {
      output.WriteRawTag((byte) 104);
      output.WriteInt32(this.PetCatCapacity);
    }
    if (this.Introduce.Length != 0)
    {
      output.WriteRawTag((byte) 114);
      output.WriteString(this.Introduce);
    }
    if (this.WeaponCapacity != 0)
    {
      output.WriteRawTag((byte) 120);
      output.WriteInt32(this.WeaponCapacity);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 130, (byte) 1);
      output.WriteString(this.Icon);
    }
    if (this.IconFrame.Length != 0)
    {
      output.WriteRawTag((byte) 138, (byte) 1);
      output.WriteString(this.IconFrame);
    }
    if (this.Theme.Length != 0)
    {
      output.WriteRawTag((byte) 146, (byte) 1);
      output.WriteString(this.Theme);
    }
    if (this.Discount != 0)
    {
      output.WriteRawTag((byte) 152, (byte) 1);
      output.WriteInt32(this.Discount);
    }
    if (this.DiscountExpireTimestamp != 0L)
    {
      output.WriteRawTag((byte) 160 /*0xA0*/, (byte) 1);
      output.WriteInt64(this.DiscountExpireTimestamp);
    }
    if (this.ModCatCapacity != 0)
    {
      output.WriteRawTag((byte) 168, (byte) 1);
      output.WriteInt32(this.ModCatCapacity);
    }
    if (this.GearCatCapacity != 0)
    {
      output.WriteRawTag((byte) 176 /*0xB0*/, (byte) 1);
      output.WriteInt32(this.GearCatCapacity);
    }
    if (this.RivenModCapacityLimit != 0)
    {
      output.WriteRawTag((byte) 184, (byte) 1);
      output.WriteInt32(this.RivenModCapacityLimit);
    }
    if (this.TradeOrderLimit != 0)
    {
      output.WriteRawTag((byte) 192 /*0xC0*/, (byte) 1);
      output.WriteInt32(this.TradeOrderLimit);
    }
    if (this.AuctionOrderLimit != 0)
    {
      output.WriteRawTag((byte) 200, (byte) 1);
      output.WriteInt32(this.AuctionOrderLimit);
    }
    if (this.MarketDealLimit != 0)
    {
      output.WriteRawTag((byte) 208 /*0xD0*/, (byte) 1);
      output.WriteInt32(this.MarketDealLimit);
    }
    if (this.FrameSkillLevelExtraMax != 0)
    {
      output.WriteRawTag((byte) 216, (byte) 1);
      output.WriteInt32(this.FrameSkillLevelExtraMax);
    }
    if (this.WeaponActiveSlotExtraMax != 0)
    {
      output.WriteRawTag((byte) 224 /*0xE0*/, (byte) 1);
      output.WriteInt32(this.WeaponActiveSlotExtraMax);
    }
    if (this.FurnitureSlotMax != 0)
    {
      output.WriteRawTag((byte) 232, (byte) 1);
      output.WriteInt32(this.FurnitureSlotMax);
    }
    if (this.Title.Length != 0)
    {
      output.WriteRawTag((byte) 242, (byte) 1);
      output.WriteString(this.Title);
    }
    if (this.BackID != 0)
    {
      output.WriteRawTag((byte) 248, (byte) 1);
      output.WriteInt32(this.BackID);
    }
    if (this.BackLength != 0L)
    {
      output.WriteRawTag((byte) 128 /*0x80*/, (byte) 2);
      output.WriteInt64(this.BackLength);
    }
    if (this.SquadSlot != 0)
    {
      output.WriteRawTag((byte) 136, (byte) 2);
      output.WriteInt32(this.SquadSlot);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Level != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.Exp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Exp);
    if (this.NickName.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.NickName);
    if (this.ContractExp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ContractExp);
    if (this.ContractRefreshTimeStamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ContractRefreshTimeStamp);
    if (this.FrameCatCapacity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FrameCatCapacity);
    if (this.MechaCatCapacity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MechaCatCapacity);
    if (this.ServantCatCapacity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ServantCatCapacity);
    if (this.TowerCatCapacity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TowerCatCapacity);
    if (this.RivenModCapacity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RivenModCapacity);
    if (this.ContractUnlock)
      size += 2;
    if (this.PetCaptureRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PetCaptureRank);
    if (this.PetCatCapacity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PetCatCapacity);
    if (this.Introduce.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Introduce);
    if (this.WeaponCapacity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.WeaponCapacity);
    if (this.Icon.Length != 0)
      size += 2 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.IconFrame.Length != 0)
      size += 2 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this.Theme.Length != 0)
      size += 2 + CodedOutputStream.ComputeStringSize(this.Theme);
    if (this.Discount != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.Discount);
    if (this.DiscountExpireTimestamp != 0L)
      size += 2 + CodedOutputStream.ComputeInt64Size(this.DiscountExpireTimestamp);
    if (this.ModCatCapacity != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.ModCatCapacity);
    if (this.GearCatCapacity != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.GearCatCapacity);
    if (this.RivenModCapacityLimit != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.RivenModCapacityLimit);
    if (this.TradeOrderLimit != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.TradeOrderLimit);
    if (this.AuctionOrderLimit != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.AuctionOrderLimit);
    if (this.MarketDealLimit != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.MarketDealLimit);
    if (this.FrameSkillLevelExtraMax != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.FrameSkillLevelExtraMax);
    if (this.WeaponActiveSlotExtraMax != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.WeaponActiveSlotExtraMax);
    if (this.FurnitureSlotMax != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.FurnitureSlotMax);
    if (this.Title.Length != 0)
      size += 2 + CodedOutputStream.ComputeStringSize(this.Title);
    if (this.BackID != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.BackID);
    if (this.BackLength != 0L)
      size += 2 + CodedOutputStream.ComputeInt64Size(this.BackLength);
    if (this.SquadSlot != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.SquadSlot);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlayerData other)
  {
    if (other == null)
      return;
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.Exp != 0)
      this.Exp = other.Exp;
    if (other.NickName.Length != 0)
      this.NickName = other.NickName;
    if (other.ContractExp != 0)
      this.ContractExp = other.ContractExp;
    if (other.ContractRefreshTimeStamp != 0L)
      this.ContractRefreshTimeStamp = other.ContractRefreshTimeStamp;
    if (other.FrameCatCapacity != 0)
      this.FrameCatCapacity = other.FrameCatCapacity;
    if (other.MechaCatCapacity != 0)
      this.MechaCatCapacity = other.MechaCatCapacity;
    if (other.ServantCatCapacity != 0)
      this.ServantCatCapacity = other.ServantCatCapacity;
    if (other.TowerCatCapacity != 0)
      this.TowerCatCapacity = other.TowerCatCapacity;
    if (other.RivenModCapacity != 0)
      this.RivenModCapacity = other.RivenModCapacity;
    if (other.ContractUnlock)
      this.ContractUnlock = other.ContractUnlock;
    if (other.PetCaptureRank != 0)
      this.PetCaptureRank = other.PetCaptureRank;
    if (other.PetCatCapacity != 0)
      this.PetCatCapacity = other.PetCatCapacity;
    if (other.Introduce.Length != 0)
      this.Introduce = other.Introduce;
    if (other.WeaponCapacity != 0)
      this.WeaponCapacity = other.WeaponCapacity;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.IconFrame.Length != 0)
      this.IconFrame = other.IconFrame;
    if (other.Theme.Length != 0)
      this.Theme = other.Theme;
    if (other.Discount != 0)
      this.Discount = other.Discount;
    if (other.DiscountExpireTimestamp != 0L)
      this.DiscountExpireTimestamp = other.DiscountExpireTimestamp;
    if (other.ModCatCapacity != 0)
      this.ModCatCapacity = other.ModCatCapacity;
    if (other.GearCatCapacity != 0)
      this.GearCatCapacity = other.GearCatCapacity;
    if (other.RivenModCapacityLimit != 0)
      this.RivenModCapacityLimit = other.RivenModCapacityLimit;
    if (other.TradeOrderLimit != 0)
      this.TradeOrderLimit = other.TradeOrderLimit;
    if (other.AuctionOrderLimit != 0)
      this.AuctionOrderLimit = other.AuctionOrderLimit;
    if (other.MarketDealLimit != 0)
      this.MarketDealLimit = other.MarketDealLimit;
    if (other.FrameSkillLevelExtraMax != 0)
      this.FrameSkillLevelExtraMax = other.FrameSkillLevelExtraMax;
    if (other.WeaponActiveSlotExtraMax != 0)
      this.WeaponActiveSlotExtraMax = other.WeaponActiveSlotExtraMax;
    if (other.FurnitureSlotMax != 0)
      this.FurnitureSlotMax = other.FurnitureSlotMax;
    if (other.Title.Length != 0)
      this.Title = other.Title;
    if (other.BackID != 0)
      this.BackID = other.BackID;
    if (other.BackLength != 0L)
      this.BackLength = other.BackLength;
    if (other.SquadSlot != 0)
      this.SquadSlot = other.SquadSlot;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.Level = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Exp = input.ReadInt32();
          continue;
        case 26:
          this.NickName = input.ReadString();
          continue;
        case 32 /*0x20*/:
          this.ContractExp = input.ReadInt32();
          continue;
        case 40:
          this.ContractRefreshTimeStamp = input.ReadInt64();
          continue;
        case 48 /*0x30*/:
          this.FrameCatCapacity = input.ReadInt32();
          continue;
        case 56:
          this.MechaCatCapacity = input.ReadInt32();
          continue;
        case 64 /*0x40*/:
          this.ServantCatCapacity = input.ReadInt32();
          continue;
        case 72:
          this.TowerCatCapacity = input.ReadInt32();
          continue;
        case 80 /*0x50*/:
          this.RivenModCapacity = input.ReadInt32();
          continue;
        case 88:
          this.ContractUnlock = input.ReadBool();
          continue;
        case 96 /*0x60*/:
          this.PetCaptureRank = input.ReadInt32();
          continue;
        case 104:
          this.PetCatCapacity = input.ReadInt32();
          continue;
        case 114:
          this.Introduce = input.ReadString();
          continue;
        case 120:
          this.WeaponCapacity = input.ReadInt32();
          continue;
        case 130:
          this.Icon = input.ReadString();
          continue;
        case 138:
          this.IconFrame = input.ReadString();
          continue;
        case 146:
          this.Theme = input.ReadString();
          continue;
        case 152:
          this.Discount = input.ReadInt32();
          continue;
        case 160 /*0xA0*/:
          this.DiscountExpireTimestamp = input.ReadInt64();
          continue;
        case 168:
          this.ModCatCapacity = input.ReadInt32();
          continue;
        case 176 /*0xB0*/:
          this.GearCatCapacity = input.ReadInt32();
          continue;
        case 184:
          this.RivenModCapacityLimit = input.ReadInt32();
          continue;
        case 192 /*0xC0*/:
          this.TradeOrderLimit = input.ReadInt32();
          continue;
        case 200:
          this.AuctionOrderLimit = input.ReadInt32();
          continue;
        case 208 /*0xD0*/:
          this.MarketDealLimit = input.ReadInt32();
          continue;
        case 216:
          this.FrameSkillLevelExtraMax = input.ReadInt32();
          continue;
        case 224 /*0xE0*/:
          this.WeaponActiveSlotExtraMax = input.ReadInt32();
          continue;
        case 232:
          this.FurnitureSlotMax = input.ReadInt32();
          continue;
        case 242:
          this.Title = input.ReadString();
          continue;
        case 248:
          this.BackID = input.ReadInt32();
          continue;
        case 256 /*0x0100*/:
          this.BackLength = input.ReadInt64();
          continue;
        case 264:
          this.SquadSlot = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

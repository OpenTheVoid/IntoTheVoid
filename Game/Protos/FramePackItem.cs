// Decompiled with JetBrains decompiler
// Type: Protos.FramePackItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FramePackItem : 
  IMessage<FramePackItem>,
  IMessage,
  IEquatable<FramePackItem>,
  IDeepCloneable<FramePackItem>
{
  private static readonly MessageParser<FramePackItem> _parser = new MessageParser<FramePackItem>((Func<FramePackItem>) (() => new FramePackItem()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int AmountFieldNumber = 3;
  private int amount_;
  public const int RankFieldNumber = 4;
  private int rank_;
  public const int LockFieldNumber = 5;
  private bool lock_;
  public const int ExpFieldNumber = 6;
  private int exp_;
  public const int ElectricityFieldNumber = 7;
  private int electricity_;
  public const int ModSlotFieldNumber = 8;
  private int modSlot_;
  public const int GainTimeStampFieldNumber = 9;
  private long gainTimeStamp_;
  public const int CarrierManagerFieldNumber = 10;
  private CarrierManager carrierManager_;
  public const int ColorInfosFieldNumber = 11;
  private static readonly MapField<int, FrameColor>.Codec _map_colorInfos_codec = new MapField<int, FrameColor>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<FrameColor>(18U, FrameColor.Parser), 90U);
  private readonly MapField<int, FrameColor> colorInfos_ = new MapField<int, FrameColor>();
  public const int PolarityInfoFieldNumber = 12;
  private static readonly MapField<int, int>.Codec _map_polarityInfo_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 98U);
  private readonly MapField<int, int> polarityInfo_ = new MapField<int, int>();
  public const int PolarizationCountFieldNumber = 13;
  private int polarizationCount_;
  public const int WeaponSeqIDFieldNumber = 14;
  private int weaponSeqID_;
  public const int AccessoryFieldNumber = 15;
  private static readonly MapField<int, int>.Codec _map_accessory_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 122U);
  private readonly MapField<int, int> accessory_ = new MapField<int, int>();
  public const int IsFavoriteFieldNumber = 16 /*0x10*/;
  private bool isFavorite_;
  public const int CurrentSkinFieldNumber = 17;
  private int currentSkin_;
  public const int OwnerSkinsFieldNumber = 18;
  private static readonly FieldCodec<SkinItemInfo> _repeated_ownerSkins_codec = FieldCodec.ForMessage<SkinItemInfo>(146U, SkinItemInfo.Parser);
  private readonly RepeatedField<SkinItemInfo> ownerSkins_ = new RepeatedField<SkinItemInfo>();
  public const int OwnerSkillFieldNumber = 19;
  private static readonly MapField<int, int>.Codec _map_ownerSkill_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 154U);
  private readonly MapField<int, int> ownerSkill_ = new MapField<int, int>();
  public const int SkillSlotFieldNumber = 20;
  private static readonly MapField<int, int>.Codec _map_skillSlot_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 162U);
  private readonly MapField<int, int> skillSlot_ = new MapField<int, int>();
  public const int SciencePointFieldNumber = 21;
  private int sciencePoint_;

  [DebuggerNonUserCode]
  public static MessageParser<FramePackItem> Parser => FramePackItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[105];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FramePackItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public FramePackItem()
  {
  }

  [DebuggerNonUserCode]
  public FramePackItem(FramePackItem other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.itemID_ = other.itemID_;
    this.amount_ = other.amount_;
    this.rank_ = other.rank_;
    this.lock_ = other.lock_;
    this.exp_ = other.exp_;
    this.electricity_ = other.electricity_;
    this.modSlot_ = other.modSlot_;
    this.gainTimeStamp_ = other.gainTimeStamp_;
    this.carrierManager_ = other.carrierManager_ != null ? other.carrierManager_.Clone() : (CarrierManager) null;
    this.colorInfos_ = other.colorInfos_.Clone();
    this.polarityInfo_ = other.polarityInfo_.Clone();
    this.polarizationCount_ = other.polarizationCount_;
    this.weaponSeqID_ = other.weaponSeqID_;
    this.accessory_ = other.accessory_.Clone();
    this.isFavorite_ = other.isFavorite_;
    this.currentSkin_ = other.currentSkin_;
    this.ownerSkins_ = other.ownerSkins_.Clone();
    this.ownerSkill_ = other.ownerSkill_.Clone();
    this.skillSlot_ = other.skillSlot_.Clone();
    this.sciencePoint_ = other.sciencePoint_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FramePackItem Clone() => new FramePackItem(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int Amount
  {
    get => this.amount_;
    set => this.amount_ = value;
  }

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public bool Lock
  {
    get => this.lock_;
    set => this.lock_ = value;
  }

  [DebuggerNonUserCode]
  public int Exp
  {
    get => this.exp_;
    set => this.exp_ = value;
  }

  [DebuggerNonUserCode]
  public int Electricity
  {
    get => this.electricity_;
    set => this.electricity_ = value;
  }

  [DebuggerNonUserCode]
  public int ModSlot
  {
    get => this.modSlot_;
    set => this.modSlot_ = value;
  }

  [DebuggerNonUserCode]
  public long GainTimeStamp
  {
    get => this.gainTimeStamp_;
    set => this.gainTimeStamp_ = value;
  }

  [DebuggerNonUserCode]
  public CarrierManager CarrierManager
  {
    get => this.carrierManager_;
    set => this.carrierManager_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, FrameColor> ColorInfos => this.colorInfos_;

  [DebuggerNonUserCode]
  public MapField<int, int> PolarityInfo => this.polarityInfo_;

  [DebuggerNonUserCode]
  public int PolarizationCount
  {
    get => this.polarizationCount_;
    set => this.polarizationCount_ = value;
  }

  [DebuggerNonUserCode]
  public int WeaponSeqID
  {
    get => this.weaponSeqID_;
    set => this.weaponSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> Accessory => this.accessory_;

  [DebuggerNonUserCode]
  public bool IsFavorite
  {
    get => this.isFavorite_;
    set => this.isFavorite_ = value;
  }

  [DebuggerNonUserCode]
  public int CurrentSkin
  {
    get => this.currentSkin_;
    set => this.currentSkin_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<SkinItemInfo> OwnerSkins => this.ownerSkins_;

  [DebuggerNonUserCode]
  public MapField<int, int> OwnerSkill => this.ownerSkill_;

  [DebuggerNonUserCode]
  public MapField<int, int> SkillSlot => this.skillSlot_;

  [DebuggerNonUserCode]
  public int SciencePoint
  {
    get => this.sciencePoint_;
    set => this.sciencePoint_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FramePackItem);

  [DebuggerNonUserCode]
  public bool Equals(FramePackItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.ItemID == other.ItemID && this.Amount == other.Amount && this.Rank == other.Rank && this.Lock == other.Lock && this.Exp == other.Exp && this.Electricity == other.Electricity && this.ModSlot == other.ModSlot && this.GainTimeStamp == other.GainTimeStamp && object.Equals((object) this.CarrierManager, (object) other.CarrierManager) && this.ColorInfos.Equals(other.ColorInfos) && this.PolarityInfo.Equals(other.PolarityInfo) && this.PolarizationCount == other.PolarizationCount && this.WeaponSeqID == other.WeaponSeqID && this.Accessory.Equals(other.Accessory) && this.IsFavorite == other.IsFavorite && this.CurrentSkin == other.CurrentSkin && this.ownerSkins_.Equals(other.ownerSkins_) && this.OwnerSkill.Equals(other.OwnerSkill) && this.SkillSlot.Equals(other.SkillSlot) && this.SciencePoint == other.SciencePoint && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.SeqID != 0)
    {
      int num3 = num1;
      num2 = this.SeqID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.ItemID != 0)
    {
      int num4 = num1;
      num2 = this.ItemID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.Amount != 0)
    {
      int num5 = num1;
      num2 = this.Amount;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    if (this.Rank != 0)
    {
      int num6 = num1;
      num2 = this.Rank;
      int hashCode = num2.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    bool isFavorite;
    if (this.Lock)
    {
      int num7 = num1;
      isFavorite = this.Lock;
      int hashCode = isFavorite.GetHashCode();
      num1 = num7 ^ hashCode;
    }
    if (this.Exp != 0)
    {
      int num8 = num1;
      num2 = this.Exp;
      int hashCode = num2.GetHashCode();
      num1 = num8 ^ hashCode;
    }
    if (this.Electricity != 0)
    {
      int num9 = num1;
      num2 = this.Electricity;
      int hashCode = num2.GetHashCode();
      num1 = num9 ^ hashCode;
    }
    if (this.ModSlot != 0)
    {
      int num10 = num1;
      num2 = this.ModSlot;
      int hashCode = num2.GetHashCode();
      num1 = num10 ^ hashCode;
    }
    if (this.GainTimeStamp != 0L)
      num1 ^= this.GainTimeStamp.GetHashCode();
    if (this.carrierManager_ != null)
      num1 ^= this.CarrierManager.GetHashCode();
    int num11 = num1 ^ this.ColorInfos.GetHashCode() ^ this.PolarityInfo.GetHashCode();
    if (this.PolarizationCount != 0)
    {
      int num12 = num11;
      num2 = this.PolarizationCount;
      int hashCode = num2.GetHashCode();
      num11 = num12 ^ hashCode;
    }
    if (this.WeaponSeqID != 0)
    {
      int num13 = num11;
      num2 = this.WeaponSeqID;
      int hashCode = num2.GetHashCode();
      num11 = num13 ^ hashCode;
    }
    int num14 = num11 ^ this.Accessory.GetHashCode();
    if (this.IsFavorite)
    {
      int num15 = num14;
      isFavorite = this.IsFavorite;
      int hashCode = isFavorite.GetHashCode();
      num14 = num15 ^ hashCode;
    }
    if (this.CurrentSkin != 0)
    {
      int num16 = num14;
      num2 = this.CurrentSkin;
      int hashCode = num2.GetHashCode();
      num14 = num16 ^ hashCode;
    }
    int hashCode1 = num14 ^ this.ownerSkins_.GetHashCode() ^ this.OwnerSkill.GetHashCode() ^ this.SkillSlot.GetHashCode();
    if (this.SciencePoint != 0)
    {
      int num17 = hashCode1;
      num2 = this.SciencePoint;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num17 ^ hashCode2;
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
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemID);
    }
    if (this.Amount != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Amount);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Rank);
    }
    if (this.Lock)
    {
      output.WriteRawTag((byte) 40);
      output.WriteBool(this.Lock);
    }
    if (this.Exp != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.Exp);
    }
    if (this.Electricity != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.Electricity);
    }
    if (this.ModSlot != 0)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt32(this.ModSlot);
    }
    if (this.GainTimeStamp != 0L)
    {
      output.WriteRawTag((byte) 72);
      output.WriteInt64(this.GainTimeStamp);
    }
    if (this.carrierManager_ != null)
    {
      output.WriteRawTag((byte) 82);
      output.WriteMessage((IMessage) this.CarrierManager);
    }
    this.colorInfos_.WriteTo(output, FramePackItem._map_colorInfos_codec);
    this.polarityInfo_.WriteTo(output, FramePackItem._map_polarityInfo_codec);
    if (this.PolarizationCount != 0)
    {
      output.WriteRawTag((byte) 104);
      output.WriteInt32(this.PolarizationCount);
    }
    if (this.WeaponSeqID != 0)
    {
      output.WriteRawTag((byte) 112 /*0x70*/);
      output.WriteInt32(this.WeaponSeqID);
    }
    this.accessory_.WriteTo(output, FramePackItem._map_accessory_codec);
    if (this.IsFavorite)
    {
      output.WriteRawTag((byte) 128 /*0x80*/, (byte) 1);
      output.WriteBool(this.IsFavorite);
    }
    if (this.CurrentSkin != 0)
    {
      output.WriteRawTag((byte) 136, (byte) 1);
      output.WriteInt32(this.CurrentSkin);
    }
    this.ownerSkins_.WriteTo(output, FramePackItem._repeated_ownerSkins_codec);
    this.ownerSkill_.WriteTo(output, FramePackItem._map_ownerSkill_codec);
    this.skillSlot_.WriteTo(output, FramePackItem._map_skillSlot_codec);
    if (this.SciencePoint != 0)
    {
      output.WriteRawTag((byte) 168, (byte) 1);
      output.WriteInt32(this.SciencePoint);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num1 = 0;
    if (this.SeqID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.ItemID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.Amount != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.Amount);
    if (this.Rank != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    if (this.Lock)
      num1 += 2;
    if (this.Exp != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.Exp);
    if (this.Electricity != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.Electricity);
    if (this.ModSlot != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.ModSlot);
    if (this.GainTimeStamp != 0L)
      num1 += 1 + CodedOutputStream.ComputeInt64Size(this.GainTimeStamp);
    if (this.carrierManager_ != null)
      num1 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.CarrierManager);
    int num2 = num1 + this.colorInfos_.CalculateSize(FramePackItem._map_colorInfos_codec) + this.polarityInfo_.CalculateSize(FramePackItem._map_polarityInfo_codec);
    if (this.PolarizationCount != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.PolarizationCount);
    if (this.WeaponSeqID != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.WeaponSeqID);
    int num3 = num2 + this.accessory_.CalculateSize(FramePackItem._map_accessory_codec);
    if (this.IsFavorite)
      num3 += 3;
    if (this.CurrentSkin != 0)
      num3 += 2 + CodedOutputStream.ComputeInt32Size(this.CurrentSkin);
    int size = num3 + this.ownerSkins_.CalculateSize(FramePackItem._repeated_ownerSkins_codec) + this.ownerSkill_.CalculateSize(FramePackItem._map_ownerSkill_codec) + this.skillSlot_.CalculateSize(FramePackItem._map_skillSlot_codec);
    if (this.SciencePoint != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.SciencePoint);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FramePackItem other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.Amount != 0)
      this.Amount = other.Amount;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    if (other.Lock)
      this.Lock = other.Lock;
    if (other.Exp != 0)
      this.Exp = other.Exp;
    if (other.Electricity != 0)
      this.Electricity = other.Electricity;
    if (other.ModSlot != 0)
      this.ModSlot = other.ModSlot;
    if (other.GainTimeStamp != 0L)
      this.GainTimeStamp = other.GainTimeStamp;
    if (other.carrierManager_ != null)
    {
      if (this.carrierManager_ == null)
        this.CarrierManager = new CarrierManager();
      this.CarrierManager.MergeFrom(other.CarrierManager);
    }
    this.colorInfos_.Add((IDictionary<int, FrameColor>) other.colorInfos_);
    this.polarityInfo_.Add((IDictionary<int, int>) other.polarityInfo_);
    if (other.PolarizationCount != 0)
      this.PolarizationCount = other.PolarizationCount;
    if (other.WeaponSeqID != 0)
      this.WeaponSeqID = other.WeaponSeqID;
    this.accessory_.Add((IDictionary<int, int>) other.accessory_);
    if (other.IsFavorite)
      this.IsFavorite = other.IsFavorite;
    if (other.CurrentSkin != 0)
      this.CurrentSkin = other.CurrentSkin;
    this.ownerSkins_.Add((IEnumerable<SkinItemInfo>) other.ownerSkins_);
    this.ownerSkill_.Add((IDictionary<int, int>) other.ownerSkill_);
    this.skillSlot_.Add((IDictionary<int, int>) other.skillSlot_);
    if (other.SciencePoint != 0)
      this.SciencePoint = other.SciencePoint;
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
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ItemID = input.ReadInt32();
          continue;
        case 24:
          this.Amount = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Rank = input.ReadInt32();
          continue;
        case 40:
          this.Lock = input.ReadBool();
          continue;
        case 48 /*0x30*/:
          this.Exp = input.ReadInt32();
          continue;
        case 56:
          this.Electricity = input.ReadInt32();
          continue;
        case 64 /*0x40*/:
          this.ModSlot = input.ReadInt32();
          continue;
        case 72:
          this.GainTimeStamp = input.ReadInt64();
          continue;
        case 82:
          if (this.carrierManager_ == null)
            this.CarrierManager = new CarrierManager();
          input.ReadMessage((IMessage) this.CarrierManager);
          continue;
        case 90:
          this.colorInfos_.AddEntriesFrom(input, FramePackItem._map_colorInfos_codec);
          continue;
        case 98:
          this.polarityInfo_.AddEntriesFrom(input, FramePackItem._map_polarityInfo_codec);
          continue;
        case 104:
          this.PolarizationCount = input.ReadInt32();
          continue;
        case 112 /*0x70*/:
          this.WeaponSeqID = input.ReadInt32();
          continue;
        case 122:
          this.accessory_.AddEntriesFrom(input, FramePackItem._map_accessory_codec);
          continue;
        case 128 /*0x80*/:
          this.IsFavorite = input.ReadBool();
          continue;
        case 136:
          this.CurrentSkin = input.ReadInt32();
          continue;
        case 146:
          this.ownerSkins_.AddEntriesFrom(input, FramePackItem._repeated_ownerSkins_codec);
          continue;
        case 154:
          this.ownerSkill_.AddEntriesFrom(input, FramePackItem._map_ownerSkill_codec);
          continue;
        case 162:
          this.skillSlot_.AddEntriesFrom(input, FramePackItem._map_skillSlot_codec);
          continue;
        case 168:
          this.SciencePoint = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

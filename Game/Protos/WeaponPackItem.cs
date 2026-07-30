// Decompiled with JetBrains decompiler
// Type: Protos.WeaponPackItem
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

public sealed class WeaponPackItem : 
  IMessage<WeaponPackItem>,
  IMessage,
  IEquatable<WeaponPackItem>,
  IDeepCloneable<WeaponPackItem>
{
  private static readonly MessageParser<WeaponPackItem> _parser = new MessageParser<WeaponPackItem>((Func<WeaponPackItem>) (() => new WeaponPackItem()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int AmountFieldNumber = 3;
  private int amount_;
  public const int ExpFieldNumber = 4;
  private int exp_;
  public const int RankFieldNumber = 5;
  private int rank_;
  public const int ElectricityFieldNumber = 6;
  private int electricity_;
  public const int ModSlotFieldNumber = 7;
  private int modSlot_;
  public const int LockFieldNumber = 8;
  private bool lock_;
  public const int GainTimeStampFieldNumber = 9;
  private long gainTimeStamp_;
  public const int CarrierManagerFieldNumber = 10;
  private CarrierManager carrierManager_;
  public const int PolarityInfoFieldNumber = 11;
  private static readonly MapField<int, int>.Codec _map_polarityInfo_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 90U);
  private readonly MapField<int, int> polarityInfo_ = new MapField<int, int>();
  public const int PolarizationCountFieldNumber = 12;
  private int polarizationCount_;
  public const int FrameSeqIDFieldNumber = 13;
  private int frameSeqID_;
  public const int ActiveSlotFieldNumber = 14;
  private int activeSlot_;
  public const int SlotByAttachmentFieldNumber = 15;
  private static readonly MapField<int, int>.Codec _map_slotByAttachment_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 122U);
  private readonly MapField<int, int> slotByAttachment_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<WeaponPackItem> Parser => WeaponPackItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[79];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeaponPackItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeaponPackItem()
  {
  }

  [DebuggerNonUserCode]
  public WeaponPackItem(WeaponPackItem other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.itemID_ = other.itemID_;
    this.amount_ = other.amount_;
    this.exp_ = other.exp_;
    this.rank_ = other.rank_;
    this.electricity_ = other.electricity_;
    this.modSlot_ = other.modSlot_;
    this.lock_ = other.lock_;
    this.gainTimeStamp_ = other.gainTimeStamp_;
    this.carrierManager_ = other.carrierManager_ != null ? other.carrierManager_.Clone() : (CarrierManager) null;
    this.polarityInfo_ = other.polarityInfo_.Clone();
    this.polarizationCount_ = other.polarizationCount_;
    this.frameSeqID_ = other.frameSeqID_;
    this.activeSlot_ = other.activeSlot_;
    this.slotByAttachment_ = other.slotByAttachment_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeaponPackItem Clone() => new WeaponPackItem(this);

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
  public int Exp
  {
    get => this.exp_;
    set => this.exp_ = value;
  }

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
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
  public bool Lock
  {
    get => this.lock_;
    set => this.lock_ = value;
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
  public MapField<int, int> PolarityInfo => this.polarityInfo_;

  [DebuggerNonUserCode]
  public int PolarizationCount
  {
    get => this.polarizationCount_;
    set => this.polarizationCount_ = value;
  }

  [DebuggerNonUserCode]
  public int FrameSeqID
  {
    get => this.frameSeqID_;
    set => this.frameSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ActiveSlot
  {
    get => this.activeSlot_;
    set => this.activeSlot_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> SlotByAttachment => this.slotByAttachment_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WeaponPackItem);

  [DebuggerNonUserCode]
  public bool Equals(WeaponPackItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.ItemID == other.ItemID && this.Amount == other.Amount && this.Exp == other.Exp && this.Rank == other.Rank && this.Electricity == other.Electricity && this.ModSlot == other.ModSlot && this.Lock == other.Lock && this.GainTimeStamp == other.GainTimeStamp && object.Equals((object) this.CarrierManager, (object) other.CarrierManager) && this.PolarityInfo.Equals(other.PolarityInfo) && this.PolarizationCount == other.PolarizationCount && this.FrameSeqID == other.FrameSeqID && this.ActiveSlot == other.ActiveSlot && this.SlotByAttachment.Equals(other.SlotByAttachment) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.Exp != 0)
    {
      int num6 = num1;
      num2 = this.Exp;
      int hashCode = num2.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    if (this.Rank != 0)
    {
      int num7 = num1;
      num2 = this.Rank;
      int hashCode = num2.GetHashCode();
      num1 = num7 ^ hashCode;
    }
    if (this.Electricity != 0)
    {
      int num8 = num1;
      num2 = this.Electricity;
      int hashCode = num2.GetHashCode();
      num1 = num8 ^ hashCode;
    }
    if (this.ModSlot != 0)
    {
      int num9 = num1;
      num2 = this.ModSlot;
      int hashCode = num2.GetHashCode();
      num1 = num9 ^ hashCode;
    }
    if (this.Lock)
      num1 ^= this.Lock.GetHashCode();
    if (this.GainTimeStamp != 0L)
      num1 ^= this.GainTimeStamp.GetHashCode();
    if (this.carrierManager_ != null)
      num1 ^= this.CarrierManager.GetHashCode();
    int num10 = num1 ^ this.PolarityInfo.GetHashCode();
    if (this.PolarizationCount != 0)
    {
      int num11 = num10;
      num2 = this.PolarizationCount;
      int hashCode = num2.GetHashCode();
      num10 = num11 ^ hashCode;
    }
    if (this.FrameSeqID != 0)
    {
      int num12 = num10;
      num2 = this.FrameSeqID;
      int hashCode = num2.GetHashCode();
      num10 = num12 ^ hashCode;
    }
    if (this.ActiveSlot != 0)
    {
      int num13 = num10;
      num2 = this.ActiveSlot;
      int hashCode = num2.GetHashCode();
      num10 = num13 ^ hashCode;
    }
    int hashCode1 = num10 ^ this.SlotByAttachment.GetHashCode();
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
    if (this.Exp != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Exp);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.Rank);
    }
    if (this.Electricity != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.Electricity);
    }
    if (this.ModSlot != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.ModSlot);
    }
    if (this.Lock)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteBool(this.Lock);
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
    this.polarityInfo_.WriteTo(output, WeaponPackItem._map_polarityInfo_codec);
    if (this.PolarizationCount != 0)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteInt32(this.PolarizationCount);
    }
    if (this.FrameSeqID != 0)
    {
      output.WriteRawTag((byte) 104);
      output.WriteInt32(this.FrameSeqID);
    }
    if (this.ActiveSlot != 0)
    {
      output.WriteRawTag((byte) 112 /*0x70*/);
      output.WriteInt32(this.ActiveSlot);
    }
    this.slotByAttachment_.WriteTo(output, WeaponPackItem._map_slotByAttachment_codec);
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
    if (this.Exp != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.Exp);
    if (this.Rank != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    if (this.Electricity != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.Electricity);
    if (this.ModSlot != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.ModSlot);
    if (this.Lock)
      num1 += 2;
    if (this.GainTimeStamp != 0L)
      num1 += 1 + CodedOutputStream.ComputeInt64Size(this.GainTimeStamp);
    if (this.carrierManager_ != null)
      num1 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.CarrierManager);
    int num2 = num1 + this.polarityInfo_.CalculateSize(WeaponPackItem._map_polarityInfo_codec);
    if (this.PolarizationCount != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.PolarizationCount);
    if (this.FrameSeqID != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.FrameSeqID);
    if (this.ActiveSlot != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.ActiveSlot);
    int size = num2 + this.slotByAttachment_.CalculateSize(WeaponPackItem._map_slotByAttachment_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WeaponPackItem other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.Amount != 0)
      this.Amount = other.Amount;
    if (other.Exp != 0)
      this.Exp = other.Exp;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    if (other.Electricity != 0)
      this.Electricity = other.Electricity;
    if (other.ModSlot != 0)
      this.ModSlot = other.ModSlot;
    if (other.Lock)
      this.Lock = other.Lock;
    if (other.GainTimeStamp != 0L)
      this.GainTimeStamp = other.GainTimeStamp;
    if (other.carrierManager_ != null)
    {
      if (this.carrierManager_ == null)
        this.CarrierManager = new CarrierManager();
      this.CarrierManager.MergeFrom(other.CarrierManager);
    }
    this.polarityInfo_.Add((IDictionary<int, int>) other.polarityInfo_);
    if (other.PolarizationCount != 0)
      this.PolarizationCount = other.PolarizationCount;
    if (other.FrameSeqID != 0)
      this.FrameSeqID = other.FrameSeqID;
    if (other.ActiveSlot != 0)
      this.ActiveSlot = other.ActiveSlot;
    this.slotByAttachment_.Add((IDictionary<int, int>) other.slotByAttachment_);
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
          this.Exp = input.ReadInt32();
          continue;
        case 40:
          this.Rank = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.Electricity = input.ReadInt32();
          continue;
        case 56:
          this.ModSlot = input.ReadInt32();
          continue;
        case 64 /*0x40*/:
          this.Lock = input.ReadBool();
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
          this.polarityInfo_.AddEntriesFrom(input, WeaponPackItem._map_polarityInfo_codec);
          continue;
        case 96 /*0x60*/:
          this.PolarizationCount = input.ReadInt32();
          continue;
        case 104:
          this.FrameSeqID = input.ReadInt32();
          continue;
        case 112 /*0x70*/:
          this.ActiveSlot = input.ReadInt32();
          continue;
        case 122:
          this.slotByAttachment_.AddEntriesFrom(input, WeaponPackItem._map_slotByAttachment_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

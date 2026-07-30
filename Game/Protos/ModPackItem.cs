// Decompiled with JetBrains decompiler
// Type: Protos.ModPackItem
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

public sealed class ModPackItem : 
  IMessage<ModPackItem>,
  IMessage,
  IEquatable<ModPackItem>,
  IDeepCloneable<ModPackItem>
{
  private static readonly MessageParser<ModPackItem> _parser = new MessageParser<ModPackItem>((Func<ModPackItem>) (() => new ModPackItem()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int LevelLvFieldNumber = 3;
  private int levelLv_;
  public const int LockFieldNumber = 4;
  private bool lock_;
  public const int GainTimeStampFieldNumber = 5;
  private long gainTimeStamp_;
  public const int ModBuffIDFieldNumber = 6;
  private static readonly FieldCodec<int> _repeated_modBuffID_codec = FieldCodec.ForInt32(50U);
  private readonly RepeatedField<int> modBuffID_ = new RepeatedField<int>();
  public const int CarrierInfosFieldNumber = 7;
  private static readonly FieldCodec<CarrierInfo> _repeated_carrierInfos_codec = FieldCodec.ForMessage<CarrierInfo>(58U, CarrierInfo.Parser);
  private readonly RepeatedField<CarrierInfo> carrierInfos_ = new RepeatedField<CarrierInfo>();
  public const int TradeLockTimestampFieldNumber = 8;
  private long tradeLockTimestamp_;
  public const int CastStatusFieldNumber = 9;
  private ModCastStatus castStatus_;
  public const int AttributesFieldNumber = 10;
  private ModAttributes attributes_;
  public const int PolarityFieldNumber = 11;
  private int polarity_;

  [DebuggerNonUserCode]
  public static MessageParser<ModPackItem> Parser => ModPackItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[46];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModPackItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModPackItem()
  {
  }

  [DebuggerNonUserCode]
  public ModPackItem(ModPackItem other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.itemID_ = other.itemID_;
    this.levelLv_ = other.levelLv_;
    this.lock_ = other.lock_;
    this.gainTimeStamp_ = other.gainTimeStamp_;
    this.modBuffID_ = other.modBuffID_.Clone();
    this.carrierInfos_ = other.carrierInfos_.Clone();
    this.tradeLockTimestamp_ = other.tradeLockTimestamp_;
    this.castStatus_ = other.castStatus_;
    this.attributes_ = other.attributes_ != null ? other.attributes_.Clone() : (ModAttributes) null;
    this.polarity_ = other.polarity_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModPackItem Clone() => new ModPackItem(this);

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
  public int LevelLv
  {
    get => this.levelLv_;
    set => this.levelLv_ = value;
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
  public RepeatedField<int> ModBuffID => this.modBuffID_;

  [DebuggerNonUserCode]
  public RepeatedField<CarrierInfo> CarrierInfos => this.carrierInfos_;

  [DebuggerNonUserCode]
  public long TradeLockTimestamp
  {
    get => this.tradeLockTimestamp_;
    set => this.tradeLockTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public ModCastStatus CastStatus
  {
    get => this.castStatus_;
    set => this.castStatus_ = value;
  }

  [DebuggerNonUserCode]
  public ModAttributes Attributes
  {
    get => this.attributes_;
    set => this.attributes_ = value;
  }

  [DebuggerNonUserCode]
  public int Polarity
  {
    get => this.polarity_;
    set => this.polarity_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModPackItem);

  [DebuggerNonUserCode]
  public bool Equals(ModPackItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.ItemID == other.ItemID && this.LevelLv == other.LevelLv && this.Lock == other.Lock && this.GainTimeStamp == other.GainTimeStamp && this.modBuffID_.Equals(other.modBuffID_) && this.carrierInfos_.Equals(other.carrierInfos_) && this.TradeLockTimestamp == other.TradeLockTimestamp && this.CastStatus == other.CastStatus && object.Equals((object) this.Attributes, (object) other.Attributes) && this.Polarity == other.Polarity && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.LevelLv != 0)
    {
      int num5 = num1;
      num2 = this.LevelLv;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    if (this.Lock)
      num1 ^= this.Lock.GetHashCode();
    long num6;
    if (this.GainTimeStamp != 0L)
    {
      int num7 = num1;
      num6 = this.GainTimeStamp;
      int hashCode = num6.GetHashCode();
      num1 = num7 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.modBuffID_.GetHashCode() ^ this.carrierInfos_.GetHashCode();
    if (this.TradeLockTimestamp != 0L)
    {
      int num8 = hashCode1;
      num6 = this.TradeLockTimestamp;
      int hashCode2 = num6.GetHashCode();
      hashCode1 = num8 ^ hashCode2;
    }
    if (this.CastStatus != ModCastStatus.Unidentified)
      hashCode1 ^= this.CastStatus.GetHashCode();
    if (this.attributes_ != null)
      hashCode1 ^= this.Attributes.GetHashCode();
    if (this.Polarity != 0)
    {
      int num9 = hashCode1;
      num2 = this.Polarity;
      int hashCode3 = num2.GetHashCode();
      hashCode1 = num9 ^ hashCode3;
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
    if (this.LevelLv != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.LevelLv);
    }
    if (this.Lock)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.Lock);
    }
    if (this.GainTimeStamp != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.GainTimeStamp);
    }
    this.modBuffID_.WriteTo(output, ModPackItem._repeated_modBuffID_codec);
    this.carrierInfos_.WriteTo(output, ModPackItem._repeated_carrierInfos_codec);
    if (this.TradeLockTimestamp != 0L)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt64(this.TradeLockTimestamp);
    }
    if (this.CastStatus != ModCastStatus.Unidentified)
    {
      output.WriteRawTag((byte) 72);
      output.WriteEnum((int) this.CastStatus);
    }
    if (this.attributes_ != null)
    {
      output.WriteRawTag((byte) 82);
      output.WriteMessage((IMessage) this.Attributes);
    }
    if (this.Polarity != 0)
    {
      output.WriteRawTag((byte) 88);
      output.WriteInt32(this.Polarity);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.ItemID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.LevelLv != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.LevelLv);
    if (this.Lock)
      num += 2;
    if (this.GainTimeStamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.GainTimeStamp);
    int size = num + this.modBuffID_.CalculateSize(ModPackItem._repeated_modBuffID_codec) + this.carrierInfos_.CalculateSize(ModPackItem._repeated_carrierInfos_codec);
    if (this.TradeLockTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TradeLockTimestamp);
    if (this.CastStatus != ModCastStatus.Unidentified)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.CastStatus);
    if (this.attributes_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Attributes);
    if (this.Polarity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Polarity);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModPackItem other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.LevelLv != 0)
      this.LevelLv = other.LevelLv;
    if (other.Lock)
      this.Lock = other.Lock;
    if (other.GainTimeStamp != 0L)
      this.GainTimeStamp = other.GainTimeStamp;
    this.modBuffID_.Add((IEnumerable<int>) other.modBuffID_);
    this.carrierInfos_.Add((IEnumerable<CarrierInfo>) other.carrierInfos_);
    if (other.TradeLockTimestamp != 0L)
      this.TradeLockTimestamp = other.TradeLockTimestamp;
    if (other.CastStatus != ModCastStatus.Unidentified)
      this.CastStatus = other.CastStatus;
    if (other.attributes_ != null)
    {
      if (this.attributes_ == null)
        this.Attributes = new ModAttributes();
      this.Attributes.MergeFrom(other.Attributes);
    }
    if (other.Polarity != 0)
      this.Polarity = other.Polarity;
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
          this.LevelLv = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Lock = input.ReadBool();
          continue;
        case 40:
          this.GainTimeStamp = input.ReadInt64();
          continue;
        case 48 /*0x30*/:
        case 50:
          this.modBuffID_.AddEntriesFrom(input, ModPackItem._repeated_modBuffID_codec);
          continue;
        case 58:
          this.carrierInfos_.AddEntriesFrom(input, ModPackItem._repeated_carrierInfos_codec);
          continue;
        case 64 /*0x40*/:
          this.TradeLockTimestamp = input.ReadInt64();
          continue;
        case 72:
          this.CastStatus = (ModCastStatus) input.ReadEnum();
          continue;
        case 82:
          if (this.attributes_ == null)
            this.Attributes = new ModAttributes();
          input.ReadMessage((IMessage) this.Attributes);
          continue;
        case 88:
          this.Polarity = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

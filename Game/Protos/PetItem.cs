// Decompiled with JetBrains decompiler
// Type: Protos.PetItem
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

public sealed class PetItem : 
  IMessage<PetItem>,
  IMessage,
  IEquatable<PetItem>,
  IDeepCloneable<PetItem>
{
  private static readonly MessageParser<PetItem> _parser = new MessageParser<PetItem>((Func<PetItem>) (() => new PetItem()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int EggIDFieldNumber = 2;
  private int eggID_;
  public const int ItemIDFieldNumber = 3;
  private int itemID_;
  public const int PetIDFieldNumber = 4;
  private int petID_;
  public const int NameFieldNumber = 5;
  private string name_ = "";
  public const int LightFieldNumber = 6;
  private bool light_;
  public const int GeneFieldNumber = 7;
  private static readonly FieldCodec<int> _repeated_gene_codec = FieldCodec.ForInt32(58U);
  private readonly RepeatedField<int> gene_ = new RepeatedField<int>();
  public const int FigureFieldNumber = 8;
  private float figure_;
  public const int ScaleFieldNumber = 9;
  private float scale_;
  public const int GainTimestampFieldNumber = 10;
  private long gainTimestamp_;
  public const int TranscribeTimesFieldNumber = 11;
  private int transcribeTimes_;
  public const int RankFieldNumber = 12;
  private int rank_;
  public const int ExpFieldNumber = 13;
  private int exp_;
  public const int LockFieldNumber = 14;
  private bool lock_;
  public const int ElectricityFieldNumber = 15;
  private int electricity_;
  public const int CarrierManagerFieldNumber = 16 /*0x10*/;
  private CarrierManager carrierManager_;
  public const int PolarityInfoFieldNumber = 17;
  private static readonly MapField<int, int>.Codec _map_polarityInfo_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 138U);
  private readonly MapField<int, int> polarityInfo_ = new MapField<int, int>();
  public const int PolarizationCountFieldNumber = 18;
  private int polarizationCount_;
  public const int ModSlotFieldNumber = 19;
  private int modSlot_;

  [DebuggerNonUserCode]
  public static MessageParser<PetItem> Parser => PetItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[63 /*0x3F*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetItem()
  {
  }

  [DebuggerNonUserCode]
  public PetItem(PetItem other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.eggID_ = other.eggID_;
    this.itemID_ = other.itemID_;
    this.petID_ = other.petID_;
    this.name_ = other.name_;
    this.light_ = other.light_;
    this.gene_ = other.gene_.Clone();
    this.figure_ = other.figure_;
    this.scale_ = other.scale_;
    this.gainTimestamp_ = other.gainTimestamp_;
    this.transcribeTimes_ = other.transcribeTimes_;
    this.rank_ = other.rank_;
    this.exp_ = other.exp_;
    this.lock_ = other.lock_;
    this.electricity_ = other.electricity_;
    this.carrierManager_ = other.carrierManager_ != null ? other.carrierManager_.Clone() : (CarrierManager) null;
    this.polarityInfo_ = other.polarityInfo_.Clone();
    this.polarizationCount_ = other.polarizationCount_;
    this.modSlot_ = other.modSlot_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetItem Clone() => new PetItem(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int EggID
  {
    get => this.eggID_;
    set => this.eggID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int PetID
  {
    get => this.petID_;
    set => this.petID_ = value;
  }

  [DebuggerNonUserCode]
  public string Name
  {
    get => this.name_;
    set => this.name_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public bool Light
  {
    get => this.light_;
    set => this.light_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> Gene => this.gene_;

  [DebuggerNonUserCode]
  public float Figure
  {
    get => this.figure_;
    set => this.figure_ = value;
  }

  [DebuggerNonUserCode]
  public float Scale
  {
    get => this.scale_;
    set => this.scale_ = value;
  }

  [DebuggerNonUserCode]
  public long GainTimestamp
  {
    get => this.gainTimestamp_;
    set => this.gainTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public int TranscribeTimes
  {
    get => this.transcribeTimes_;
    set => this.transcribeTimes_ = value;
  }

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public int Exp
  {
    get => this.exp_;
    set => this.exp_ = value;
  }

  [DebuggerNonUserCode]
  public bool Lock
  {
    get => this.lock_;
    set => this.lock_ = value;
  }

  [DebuggerNonUserCode]
  public int Electricity
  {
    get => this.electricity_;
    set => this.electricity_ = value;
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
  public int ModSlot
  {
    get => this.modSlot_;
    set => this.modSlot_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetItem);

  [DebuggerNonUserCode]
  public bool Equals(PetItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.EggID == other.EggID && this.ItemID == other.ItemID && this.PetID == other.PetID && !(this.Name != other.Name) && this.Light == other.Light && this.gene_.Equals(other.gene_) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Figure, other.Figure) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Scale, other.Scale) && this.GainTimestamp == other.GainTimestamp && this.TranscribeTimes == other.TranscribeTimes && this.Rank == other.Rank && this.Exp == other.Exp && this.Lock == other.Lock && this.Electricity == other.Electricity && object.Equals((object) this.CarrierManager, (object) other.CarrierManager) && this.PolarityInfo.Equals(other.PolarityInfo) && this.PolarizationCount == other.PolarizationCount && this.ModSlot == other.ModSlot && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.EggID != 0)
    {
      int num4 = num1;
      num2 = this.EggID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.ItemID != 0)
    {
      int num5 = num1;
      num2 = this.ItemID;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    if (this.PetID != 0)
    {
      int num6 = num1;
      num2 = this.PetID;
      int hashCode = num2.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    if (this.Name.Length != 0)
      num1 ^= this.Name.GetHashCode();
    bool light;
    if (this.Light)
    {
      int num7 = num1;
      light = this.Light;
      int hashCode = light.GetHashCode();
      num1 = num7 ^ hashCode;
    }
    int num8 = num1 ^ this.gene_.GetHashCode();
    if ((double) this.Figure != 0.0)
      num8 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Figure);
    if ((double) this.Scale != 0.0)
      num8 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Scale);
    if (this.GainTimestamp != 0L)
      num8 ^= this.GainTimestamp.GetHashCode();
    if (this.TranscribeTimes != 0)
    {
      int num9 = num8;
      num2 = this.TranscribeTimes;
      int hashCode = num2.GetHashCode();
      num8 = num9 ^ hashCode;
    }
    if (this.Rank != 0)
    {
      int num10 = num8;
      num2 = this.Rank;
      int hashCode = num2.GetHashCode();
      num8 = num10 ^ hashCode;
    }
    if (this.Exp != 0)
    {
      int num11 = num8;
      num2 = this.Exp;
      int hashCode = num2.GetHashCode();
      num8 = num11 ^ hashCode;
    }
    if (this.Lock)
    {
      int num12 = num8;
      light = this.Lock;
      int hashCode = light.GetHashCode();
      num8 = num12 ^ hashCode;
    }
    if (this.Electricity != 0)
    {
      int num13 = num8;
      num2 = this.Electricity;
      int hashCode = num2.GetHashCode();
      num8 = num13 ^ hashCode;
    }
    if (this.carrierManager_ != null)
      num8 ^= this.CarrierManager.GetHashCode();
    int hashCode1 = num8 ^ this.PolarityInfo.GetHashCode();
    if (this.PolarizationCount != 0)
    {
      int num14 = hashCode1;
      num2 = this.PolarizationCount;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num14 ^ hashCode2;
    }
    if (this.ModSlot != 0)
    {
      int num15 = hashCode1;
      num2 = this.ModSlot;
      int hashCode3 = num2.GetHashCode();
      hashCode1 = num15 ^ hashCode3;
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
    if (this.EggID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.EggID);
    }
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.ItemID);
    }
    if (this.PetID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.PetID);
    }
    if (this.Name.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.Name);
    }
    if (this.Light)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteBool(this.Light);
    }
    this.gene_.WriteTo(output, PetItem._repeated_gene_codec);
    if ((double) this.Figure != 0.0)
    {
      output.WriteRawTag((byte) 69);
      output.WriteFloat(this.Figure);
    }
    if ((double) this.Scale != 0.0)
    {
      output.WriteRawTag((byte) 77);
      output.WriteFloat(this.Scale);
    }
    if (this.GainTimestamp != 0L)
    {
      output.WriteRawTag((byte) 80 /*0x50*/);
      output.WriteInt64(this.GainTimestamp);
    }
    if (this.TranscribeTimes != 0)
    {
      output.WriteRawTag((byte) 88);
      output.WriteInt32(this.TranscribeTimes);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteInt32(this.Rank);
    }
    if (this.Exp != 0)
    {
      output.WriteRawTag((byte) 104);
      output.WriteInt32(this.Exp);
    }
    if (this.Lock)
    {
      output.WriteRawTag((byte) 112 /*0x70*/);
      output.WriteBool(this.Lock);
    }
    if (this.Electricity != 0)
    {
      output.WriteRawTag((byte) 120);
      output.WriteInt32(this.Electricity);
    }
    if (this.carrierManager_ != null)
    {
      output.WriteRawTag((byte) 130, (byte) 1);
      output.WriteMessage((IMessage) this.CarrierManager);
    }
    this.polarityInfo_.WriteTo(output, PetItem._map_polarityInfo_codec);
    if (this.PolarizationCount != 0)
    {
      output.WriteRawTag((byte) 144 /*0x90*/, (byte) 1);
      output.WriteInt32(this.PolarizationCount);
    }
    if (this.ModSlot != 0)
    {
      output.WriteRawTag((byte) 152, (byte) 1);
      output.WriteInt32(this.ModSlot);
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
    if (this.EggID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.EggID);
    if (this.ItemID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.PetID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.PetID);
    if (this.Name.Length != 0)
      num1 += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this.Light)
      num1 += 2;
    int num2 = num1 + this.gene_.CalculateSize(PetItem._repeated_gene_codec);
    if ((double) this.Figure != 0.0)
      num2 += 5;
    if ((double) this.Scale != 0.0)
      num2 += 5;
    if (this.GainTimestamp != 0L)
      num2 += 1 + CodedOutputStream.ComputeInt64Size(this.GainTimestamp);
    if (this.TranscribeTimes != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.TranscribeTimes);
    if (this.Rank != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    if (this.Exp != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.Exp);
    if (this.Lock)
      num2 += 2;
    if (this.Electricity != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.Electricity);
    if (this.carrierManager_ != null)
      num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage) this.CarrierManager);
    int size = num2 + this.polarityInfo_.CalculateSize(PetItem._map_polarityInfo_codec);
    if (this.PolarizationCount != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.PolarizationCount);
    if (this.ModSlot != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.ModSlot);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetItem other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.EggID != 0)
      this.EggID = other.EggID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.PetID != 0)
      this.PetID = other.PetID;
    if (other.Name.Length != 0)
      this.Name = other.Name;
    if (other.Light)
      this.Light = other.Light;
    this.gene_.Add((IEnumerable<int>) other.gene_);
    if ((double) other.Figure != 0.0)
      this.Figure = other.Figure;
    if ((double) other.Scale != 0.0)
      this.Scale = other.Scale;
    if (other.GainTimestamp != 0L)
      this.GainTimestamp = other.GainTimestamp;
    if (other.TranscribeTimes != 0)
      this.TranscribeTimes = other.TranscribeTimes;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    if (other.Exp != 0)
      this.Exp = other.Exp;
    if (other.Lock)
      this.Lock = other.Lock;
    if (other.Electricity != 0)
      this.Electricity = other.Electricity;
    if (other.carrierManager_ != null)
    {
      if (this.carrierManager_ == null)
        this.CarrierManager = new CarrierManager();
      this.CarrierManager.MergeFrom(other.CarrierManager);
    }
    this.polarityInfo_.Add((IDictionary<int, int>) other.polarityInfo_);
    if (other.PolarizationCount != 0)
      this.PolarizationCount = other.PolarizationCount;
    if (other.ModSlot != 0)
      this.ModSlot = other.ModSlot;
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
          this.EggID = input.ReadInt32();
          continue;
        case 24:
          this.ItemID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.PetID = input.ReadInt32();
          continue;
        case 42:
          this.Name = input.ReadString();
          continue;
        case 48 /*0x30*/:
          this.Light = input.ReadBool();
          continue;
        case 56:
        case 58:
          this.gene_.AddEntriesFrom(input, PetItem._repeated_gene_codec);
          continue;
        case 69:
          this.Figure = input.ReadFloat();
          continue;
        case 77:
          this.Scale = input.ReadFloat();
          continue;
        case 80 /*0x50*/:
          this.GainTimestamp = input.ReadInt64();
          continue;
        case 88:
          this.TranscribeTimes = input.ReadInt32();
          continue;
        case 96 /*0x60*/:
          this.Rank = input.ReadInt32();
          continue;
        case 104:
          this.Exp = input.ReadInt32();
          continue;
        case 112 /*0x70*/:
          this.Lock = input.ReadBool();
          continue;
        case 120:
          this.Electricity = input.ReadInt32();
          continue;
        case 130:
          if (this.carrierManager_ == null)
            this.CarrierManager = new CarrierManager();
          input.ReadMessage((IMessage) this.CarrierManager);
          continue;
        case 138:
          this.polarityInfo_.AddEntriesFrom(input, PetItem._map_polarityInfo_codec);
          continue;
        case 144 /*0x90*/:
          this.PolarizationCount = input.ReadInt32();
          continue;
        case 152:
          this.ModSlot = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

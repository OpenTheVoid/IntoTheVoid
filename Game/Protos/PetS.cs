// Decompiled with JetBrains decompiler
// Type: Protos.PetS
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

public sealed class PetS : IMessage<PetS>, IMessage, IEquatable<PetS>, IDeepCloneable<PetS>
{
  private static readonly MessageParser<PetS> _parser = new MessageParser<PetS>((Func<PetS>) (() => new PetS()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int PetIDFieldNumber = 3;
  private int petID_;
  public const int ItemIDFieldNumber = 4;
  private int itemID_;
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
  public const int ModsFieldNumber = 10;
  private static readonly MapField<int, Mod>.Codec _map_mods_codec = new MapField<int, Mod>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<Mod>(18U, Mod.Parser), 82U);
  private readonly MapField<int, Mod> mods_ = new MapField<int, Mod>();

  [DebuggerNonUserCode]
  public static MessageParser<PetS> Parser => PetS._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[76];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetS.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetS()
  {
  }

  [DebuggerNonUserCode]
  public PetS(PetS other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.petID_ = other.petID_;
    this.itemID_ = other.itemID_;
    this.name_ = other.name_;
    this.light_ = other.light_;
    this.gene_ = other.gene_.Clone();
    this.figure_ = other.figure_;
    this.scale_ = other.scale_;
    this.mods_ = other.mods_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetS Clone() => new PetS(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int PetID
  {
    get => this.petID_;
    set => this.petID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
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
  public MapField<int, Mod> Mods => this.mods_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetS);

  [DebuggerNonUserCode]
  public bool Equals(PetS other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.PetID == other.PetID && this.ItemID == other.ItemID && !(this.Name != other.Name) && this.Light == other.Light && this.gene_.Equals(other.gene_) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Figure, other.Figure) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Scale, other.Scale) && this.Mods.Equals(other.Mods) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.PetID != 0)
    {
      int num4 = num1;
      num2 = this.PetID;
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
    if (this.Name.Length != 0)
      num1 ^= this.Name.GetHashCode();
    if (this.Light)
      num1 ^= this.Light.GetHashCode();
    int num6 = num1 ^ this.gene_.GetHashCode();
    if ((double) this.Figure != 0.0)
      num6 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Figure);
    if ((double) this.Scale != 0.0)
      num6 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Scale);
    int hashCode1 = num6 ^ this.Mods.GetHashCode();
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
    if (this.PetID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.PetID);
    }
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ItemID);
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
    this.gene_.WriteTo(output, PetS._repeated_gene_codec);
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
    this.mods_.WriteTo(output, PetS._map_mods_codec);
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
    if (this.PetID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.PetID);
    if (this.ItemID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.Name.Length != 0)
      num1 += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this.Light)
      num1 += 2;
    int num2 = num1 + this.gene_.CalculateSize(PetS._repeated_gene_codec);
    if ((double) this.Figure != 0.0)
      num2 += 5;
    if ((double) this.Scale != 0.0)
      num2 += 5;
    int size = num2 + this.mods_.CalculateSize(PetS._map_mods_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetS other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.PetID != 0)
      this.PetID = other.PetID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.Name.Length != 0)
      this.Name = other.Name;
    if (other.Light)
      this.Light = other.Light;
    this.gene_.Add((IEnumerable<int>) other.gene_);
    if ((double) other.Figure != 0.0)
      this.Figure = other.Figure;
    if ((double) other.Scale != 0.0)
      this.Scale = other.Scale;
    this.mods_.Add((IDictionary<int, Mod>) other.mods_);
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
        case 24:
          this.PetID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.ItemID = input.ReadInt32();
          continue;
        case 42:
          this.Name = input.ReadString();
          continue;
        case 48 /*0x30*/:
          this.Light = input.ReadBool();
          continue;
        case 56:
        case 58:
          this.gene_.AddEntriesFrom(input, PetS._repeated_gene_codec);
          continue;
        case 69:
          this.Figure = input.ReadFloat();
          continue;
        case 77:
          this.Scale = input.ReadFloat();
          continue;
        case 82:
          this.mods_.AddEntriesFrom(input, PetS._map_mods_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.MarketPetSlice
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

public sealed class MarketPetSlice : 
  IMessage<MarketPetSlice>,
  IMessage,
  IEquatable<MarketPetSlice>,
  IDeepCloneable<MarketPetSlice>
{
  private static readonly MessageParser<MarketPetSlice> _parser = new MessageParser<MarketPetSlice>((Func<MarketPetSlice>) (() => new MarketPetSlice()));
  private UnknownFieldSet _unknownFields;
  public const int OrderIDFieldNumber = 1;
  private long orderID_;
  public const int EggIDFieldNumber = 2;
  private int eggID_;
  public const int ItemIDFieldNumber = 3;
  private int itemID_;
  public const int PetIDFieldNumber = 4;
  private int petID_;
  public const int GeneFieldNumber = 5;
  private static readonly FieldCodec<int> _repeated_gene_codec = FieldCodec.ForInt32(42U);
  private readonly RepeatedField<int> gene_ = new RepeatedField<int>();
  public const int SeqIDFieldNumber = 6;
  private int seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<MarketPetSlice> Parser => MarketPetSlice._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketPetSlice.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketPetSlice()
  {
  }

  [DebuggerNonUserCode]
  public MarketPetSlice(MarketPetSlice other)
    : this()
  {
    this.orderID_ = other.orderID_;
    this.eggID_ = other.eggID_;
    this.itemID_ = other.itemID_;
    this.petID_ = other.petID_;
    this.gene_ = other.gene_.Clone();
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketPetSlice Clone() => new MarketPetSlice(this);

  [DebuggerNonUserCode]
  public long OrderID
  {
    get => this.orderID_;
    set => this.orderID_ = value;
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
  public RepeatedField<int> Gene => this.gene_;

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketPetSlice);

  [DebuggerNonUserCode]
  public bool Equals(MarketPetSlice other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.OrderID == other.OrderID && this.EggID == other.EggID && this.ItemID == other.ItemID && this.PetID == other.PetID && this.gene_.Equals(other.gene_) && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.OrderID != 0L)
      num1 ^= this.OrderID.GetHashCode();
    int num2;
    if (this.EggID != 0)
    {
      int num3 = num1;
      num2 = this.EggID;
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
    if (this.PetID != 0)
    {
      int num5 = num1;
      num2 = this.PetID;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.gene_.GetHashCode();
    if (this.SeqID != 0)
    {
      int num6 = hashCode1;
      num2 = this.SeqID;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num6 ^ hashCode2;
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
    if (this.OrderID != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.OrderID);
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
    this.gene_.WriteTo(output, MarketPetSlice._repeated_gene_codec);
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.SeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.OrderID != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.OrderID);
    if (this.EggID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EggID);
    if (this.ItemID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.PetID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.PetID);
    int size = num + this.gene_.CalculateSize(MarketPetSlice._repeated_gene_codec);
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketPetSlice other)
  {
    if (other == null)
      return;
    if (other.OrderID != 0L)
      this.OrderID = other.OrderID;
    if (other.EggID != 0)
      this.EggID = other.EggID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.PetID != 0)
      this.PetID = other.PetID;
    this.gene_.Add((IEnumerable<int>) other.gene_);
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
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
          this.OrderID = input.ReadInt64();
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
        case 40:
        case 42:
          this.gene_.AddEntriesFrom(input, MarketPetSlice._repeated_gene_codec);
          continue;
        case 48 /*0x30*/:
          this.SeqID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

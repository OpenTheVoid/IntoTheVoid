// Decompiled with JetBrains decompiler
// Type: Protos.MarketDetail
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MarketDetail : 
  IMessage<MarketDetail>,
  IMessage,
  IEquatable<MarketDetail>,
  IDeepCloneable<MarketDetail>
{
  private static readonly MessageParser<MarketDetail> _parser = new MessageParser<MarketDetail>((Func<MarketDetail>) (() => new MarketDetail()));
  private UnknownFieldSet _unknownFields;
  public const int OrderIDFieldNumber = 1;
  private long orderID_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int AttributesFieldNumber = 3;
  private ModAttributes attributes_;
  public const int PolarityFieldNumber = 4;
  private int polarity_;
  public const int LevelFieldNumber = 5;
  private int level_;
  public const int SeqIDFieldNumber = 6;
  private int seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<MarketDetail> Parser => MarketDetail._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketDetail.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketDetail()
  {
  }

  [DebuggerNonUserCode]
  public MarketDetail(MarketDetail other)
    : this()
  {
    this.orderID_ = other.orderID_;
    this.itemID_ = other.itemID_;
    this.attributes_ = other.attributes_ != null ? other.attributes_.Clone() : (ModAttributes) null;
    this.polarity_ = other.polarity_;
    this.level_ = other.level_;
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketDetail Clone() => new MarketDetail(this);

  [DebuggerNonUserCode]
  public long OrderID
  {
    get => this.orderID_;
    set => this.orderID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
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
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketDetail);

  [DebuggerNonUserCode]
  public bool Equals(MarketDetail other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.OrderID == other.OrderID && this.ItemID == other.ItemID && object.Equals((object) this.Attributes, (object) other.Attributes) && this.Polarity == other.Polarity && this.Level == other.Level && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.OrderID != 0L)
      hashCode1 ^= this.OrderID.GetHashCode();
    int num1;
    if (this.ItemID != 0)
    {
      int num2 = hashCode1;
      num1 = this.ItemID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.attributes_ != null)
      hashCode1 ^= this.Attributes.GetHashCode();
    if (this.Polarity != 0)
    {
      int num3 = hashCode1;
      num1 = this.Polarity;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Level != 0)
    {
      int num4 = hashCode1;
      num1 = this.Level;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.SeqID != 0)
    {
      int num5 = hashCode1;
      num1 = this.SeqID;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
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
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemID);
    }
    if (this.attributes_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Attributes);
    }
    if (this.Polarity != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Polarity);
    }
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.Level);
    }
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
    int size = 0;
    if (this.OrderID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.OrderID);
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.attributes_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Attributes);
    if (this.Polarity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Polarity);
    if (this.Level != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketDetail other)
  {
    if (other == null)
      return;
    if (other.OrderID != 0L)
      this.OrderID = other.OrderID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.attributes_ != null)
    {
      if (this.attributes_ == null)
        this.Attributes = new ModAttributes();
      this.Attributes.MergeFrom(other.Attributes);
    }
    if (other.Polarity != 0)
      this.Polarity = other.Polarity;
    if (other.Level != 0)
      this.Level = other.Level;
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
          this.ItemID = input.ReadInt32();
          continue;
        case 26:
          if (this.attributes_ == null)
            this.Attributes = new ModAttributes();
          input.ReadMessage((IMessage) this.Attributes);
          continue;
        case 32 /*0x20*/:
          this.Polarity = input.ReadInt32();
          continue;
        case 40:
          this.Level = input.ReadInt32();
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

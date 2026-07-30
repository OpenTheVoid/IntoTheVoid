// Decompiled with JetBrains decompiler
// Type: Protos.MarketOrderWithModInfo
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

public sealed class MarketOrderWithModInfo : 
  IMessage<MarketOrderWithModInfo>,
  IMessage,
  IEquatable<MarketOrderWithModInfo>,
  IDeepCloneable<MarketOrderWithModInfo>
{
  private static readonly MessageParser<MarketOrderWithModInfo> _parser = new MessageParser<MarketOrderWithModInfo>((Func<MarketOrderWithModInfo>) (() => new MarketOrderWithModInfo()));
  private UnknownFieldSet _unknownFields;
  public const int OrderFieldNumber = 1;
  private MarketOrder order_;
  public const int RivenTypeFieldNumber = 2;
  private int rivenType_;
  public const int AttributesFieldNumber = 3;
  private static readonly MapField<int, float>.Codec _map_attributes_codec = new MapField<int, float>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForFloat(21U, 0.0f), 26U);
  private readonly MapField<int, float> attributes_ = new MapField<int, float>();
  public const int LevelFieldNumber = 4;
  private int level_;
  public const int PolarityFieldNumber = 5;
  private int polarity_;
  public const int CastCountFieldNumber = 6;
  private int castCount_;

  [DebuggerNonUserCode]
  public static MessageParser<MarketOrderWithModInfo> Parser => MarketOrderWithModInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketOrderWithModInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketOrderWithModInfo()
  {
  }

  [DebuggerNonUserCode]
  public MarketOrderWithModInfo(MarketOrderWithModInfo other)
    : this()
  {
    this.order_ = other.order_ != null ? other.order_.Clone() : (MarketOrder) null;
    this.rivenType_ = other.rivenType_;
    this.attributes_ = other.attributes_.Clone();
    this.level_ = other.level_;
    this.polarity_ = other.polarity_;
    this.castCount_ = other.castCount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketOrderWithModInfo Clone() => new MarketOrderWithModInfo(this);

  [DebuggerNonUserCode]
  public MarketOrder Order
  {
    get => this.order_;
    set => this.order_ = value;
  }

  [DebuggerNonUserCode]
  public int RivenType
  {
    get => this.rivenType_;
    set => this.rivenType_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, float> Attributes => this.attributes_;

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public int Polarity
  {
    get => this.polarity_;
    set => this.polarity_ = value;
  }

  [DebuggerNonUserCode]
  public int CastCount
  {
    get => this.castCount_;
    set => this.castCount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketOrderWithModInfo);

  [DebuggerNonUserCode]
  public bool Equals(MarketOrderWithModInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Order, (object) other.Order) && this.RivenType == other.RivenType && this.Attributes.Equals(other.Attributes) && this.Level == other.Level && this.Polarity == other.Polarity && this.CastCount == other.CastCount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.order_ != null)
      num1 ^= this.Order.GetHashCode();
    int num2;
    if (this.RivenType != 0)
    {
      int num3 = num1;
      num2 = this.RivenType;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.Attributes.GetHashCode();
    if (this.Level != 0)
    {
      int num4 = hashCode1;
      num2 = this.Level;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.Polarity != 0)
    {
      int num5 = hashCode1;
      num2 = this.Polarity;
      int hashCode3 = num2.GetHashCode();
      hashCode1 = num5 ^ hashCode3;
    }
    if (this.CastCount != 0)
    {
      int num6 = hashCode1;
      num2 = this.CastCount;
      int hashCode4 = num2.GetHashCode();
      hashCode1 = num6 ^ hashCode4;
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
    if (this.order_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Order);
    }
    if (this.RivenType != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RivenType);
    }
    this.attributes_.WriteTo(output, MarketOrderWithModInfo._map_attributes_codec);
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Level);
    }
    if (this.Polarity != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.Polarity);
    }
    if (this.CastCount != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.CastCount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.order_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Order);
    if (this.RivenType != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.RivenType);
    int size = num + this.attributes_.CalculateSize(MarketOrderWithModInfo._map_attributes_codec);
    if (this.Level != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.Polarity != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Polarity);
    if (this.CastCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CastCount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketOrderWithModInfo other)
  {
    if (other == null)
      return;
    if (other.order_ != null)
    {
      if (this.order_ == null)
        this.Order = new MarketOrder();
      this.Order.MergeFrom(other.Order);
    }
    if (other.RivenType != 0)
      this.RivenType = other.RivenType;
    this.attributes_.Add((IDictionary<int, float>) other.attributes_);
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.Polarity != 0)
      this.Polarity = other.Polarity;
    if (other.CastCount != 0)
      this.CastCount = other.CastCount;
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
        case 10:
          if (this.order_ == null)
            this.Order = new MarketOrder();
          input.ReadMessage((IMessage) this.Order);
          continue;
        case 16 /*0x10*/:
          this.RivenType = input.ReadInt32();
          continue;
        case 26:
          this.attributes_.AddEntriesFrom(input, MarketOrderWithModInfo._map_attributes_codec);
          continue;
        case 32 /*0x20*/:
          this.Level = input.ReadInt32();
          continue;
        case 40:
          this.Polarity = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.CastCount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

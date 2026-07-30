// Decompiled with JetBrains decompiler
// Type: Protos.MarketOrderUpdatePush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MarketOrderUpdatePush : 
  IMessage<MarketOrderUpdatePush>,
  IMessage,
  IEquatable<MarketOrderUpdatePush>,
  IDeepCloneable<MarketOrderUpdatePush>
{
  private static readonly MessageParser<MarketOrderUpdatePush> _parser = new MessageParser<MarketOrderUpdatePush>((Func<MarketOrderUpdatePush>) (() => new MarketOrderUpdatePush()));
  private UnknownFieldSet _unknownFields;
  public const int OrderIDFieldNumber = 1;
  private long orderID_;
  public const int RemainFieldNumber = 2;
  private int remain_;

  [DebuggerNonUserCode]
  public static MessageParser<MarketOrderUpdatePush> Parser => MarketOrderUpdatePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[35];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketOrderUpdatePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketOrderUpdatePush()
  {
  }

  [DebuggerNonUserCode]
  public MarketOrderUpdatePush(MarketOrderUpdatePush other)
    : this()
  {
    this.orderID_ = other.orderID_;
    this.remain_ = other.remain_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketOrderUpdatePush Clone() => new MarketOrderUpdatePush(this);

  [DebuggerNonUserCode]
  public long OrderID
  {
    get => this.orderID_;
    set => this.orderID_ = value;
  }

  [DebuggerNonUserCode]
  public int Remain
  {
    get => this.remain_;
    set => this.remain_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketOrderUpdatePush);

  [DebuggerNonUserCode]
  public bool Equals(MarketOrderUpdatePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.OrderID == other.OrderID && this.Remain == other.Remain && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.OrderID != 0L)
      hashCode ^= this.OrderID.GetHashCode();
    if (this.Remain != 0)
      hashCode ^= this.Remain.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    if (this.Remain != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Remain);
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
    if (this.Remain != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Remain);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketOrderUpdatePush other)
  {
    if (other == null)
      return;
    if (other.OrderID != 0L)
      this.OrderID = other.OrderID;
    if (other.Remain != 0)
      this.Remain = other.Remain;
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
          this.Remain = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.CancelMarketOrderRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CancelMarketOrderRequest : 
  IMessage<CancelMarketOrderRequest>,
  IMessage,
  IEquatable<CancelMarketOrderRequest>,
  IDeepCloneable<CancelMarketOrderRequest>
{
  private static readonly MessageParser<CancelMarketOrderRequest> _parser = new MessageParser<CancelMarketOrderRequest>((Func<CancelMarketOrderRequest>) (() => new CancelMarketOrderRequest()));
  private UnknownFieldSet _unknownFields;
  public const int OrderIDFieldNumber = 1;
  private long orderID_;

  [DebuggerNonUserCode]
  public static MessageParser<CancelMarketOrderRequest> Parser => CancelMarketOrderRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CancelMarketOrderRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CancelMarketOrderRequest()
  {
  }

  [DebuggerNonUserCode]
  public CancelMarketOrderRequest(CancelMarketOrderRequest other)
    : this()
  {
    this.orderID_ = other.orderID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CancelMarketOrderRequest Clone() => new CancelMarketOrderRequest(this);

  [DebuggerNonUserCode]
  public long OrderID
  {
    get => this.orderID_;
    set => this.orderID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CancelMarketOrderRequest);

  [DebuggerNonUserCode]
  public bool Equals(CancelMarketOrderRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.OrderID == other.OrderID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.OrderID != 0L)
      hashCode ^= this.OrderID.GetHashCode();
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CancelMarketOrderRequest other)
  {
    if (other == null)
      return;
    if (other.OrderID != 0L)
      this.OrderID = other.OrderID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.OrderID = input.ReadInt64();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.GetMarketOrderItemLockRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetMarketOrderItemLockRequest : 
  IMessage<GetMarketOrderItemLockRequest>,
  IMessage,
  IEquatable<GetMarketOrderItemLockRequest>,
  IDeepCloneable<GetMarketOrderItemLockRequest>
{
  private static readonly MessageParser<GetMarketOrderItemLockRequest> _parser = new MessageParser<GetMarketOrderItemLockRequest>((Func<GetMarketOrderItemLockRequest>) (() => new GetMarketOrderItemLockRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDFieldNumber = 1;
  private int itemID_;

  [DebuggerNonUserCode]
  public static MessageParser<GetMarketOrderItemLockRequest> Parser
  {
    get => GetMarketOrderItemLockRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[37];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetMarketOrderItemLockRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetMarketOrderItemLockRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetMarketOrderItemLockRequest(GetMarketOrderItemLockRequest other)
    : this()
  {
    this.itemID_ = other.itemID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetMarketOrderItemLockRequest Clone() => new GetMarketOrderItemLockRequest(this);

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetMarketOrderItemLockRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetMarketOrderItemLockRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemID == other.ItemID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ItemID != 0)
      hashCode ^= this.ItemID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetMarketOrderItemLockRequest other)
  {
    if (other == null)
      return;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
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
        this.ItemID = input.ReadInt32();
    }
  }
}

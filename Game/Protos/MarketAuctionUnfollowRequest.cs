// Decompiled with JetBrains decompiler
// Type: Protos.MarketAuctionUnfollowRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MarketAuctionUnfollowRequest : 
  IMessage<MarketAuctionUnfollowRequest>,
  IMessage,
  IEquatable<MarketAuctionUnfollowRequest>,
  IDeepCloneable<MarketAuctionUnfollowRequest>
{
  private static readonly MessageParser<MarketAuctionUnfollowRequest> _parser = new MessageParser<MarketAuctionUnfollowRequest>((Func<MarketAuctionUnfollowRequest>) (() => new MarketAuctionUnfollowRequest()));
  private UnknownFieldSet _unknownFields;
  public const int AuctionIDFieldNumber = 1;
  private long auctionID_;

  [DebuggerNonUserCode]
  public static MessageParser<MarketAuctionUnfollowRequest> Parser
  {
    get => MarketAuctionUnfollowRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[58];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketAuctionUnfollowRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketAuctionUnfollowRequest()
  {
  }

  [DebuggerNonUserCode]
  public MarketAuctionUnfollowRequest(MarketAuctionUnfollowRequest other)
    : this()
  {
    this.auctionID_ = other.auctionID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketAuctionUnfollowRequest Clone() => new MarketAuctionUnfollowRequest(this);

  [DebuggerNonUserCode]
  public long AuctionID
  {
    get => this.auctionID_;
    set => this.auctionID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketAuctionUnfollowRequest);

  [DebuggerNonUserCode]
  public bool Equals(MarketAuctionUnfollowRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AuctionID == other.AuctionID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.AuctionID != 0L)
      hashCode ^= this.AuctionID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.AuctionID != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.AuctionID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.AuctionID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.AuctionID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketAuctionUnfollowRequest other)
  {
    if (other == null)
      return;
    if (other.AuctionID != 0L)
      this.AuctionID = other.AuctionID;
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
        this.AuctionID = input.ReadInt64();
    }
  }
}

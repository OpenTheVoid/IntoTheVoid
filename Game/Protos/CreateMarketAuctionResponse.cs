// Decompiled with JetBrains decompiler
// Type: Protos.CreateMarketAuctionResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CreateMarketAuctionResponse : 
  IMessage<CreateMarketAuctionResponse>,
  IMessage,
  IEquatable<CreateMarketAuctionResponse>,
  IDeepCloneable<CreateMarketAuctionResponse>
{
  private static readonly MessageParser<CreateMarketAuctionResponse> _parser = new MessageParser<CreateMarketAuctionResponse>((Func<CreateMarketAuctionResponse>) (() => new CreateMarketAuctionResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;
  public const int AuctionFieldNumber = 2;
  private MarketAuction auction_;

  [DebuggerNonUserCode]
  public static MessageParser<CreateMarketAuctionResponse> Parser
  {
    get => CreateMarketAuctionResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[21];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CreateMarketAuctionResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CreateMarketAuctionResponse()
  {
  }

  [DebuggerNonUserCode]
  public CreateMarketAuctionResponse(CreateMarketAuctionResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.auction_ = other.auction_ != null ? other.auction_.Clone() : (MarketAuction) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CreateMarketAuctionResponse Clone() => new CreateMarketAuctionResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public MarketAuction Auction
  {
    get => this.auction_;
    set => this.auction_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CreateMarketAuctionResponse);

  [DebuggerNonUserCode]
  public bool Equals(CreateMarketAuctionResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this.Auction, (object) other.Auction) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.auction_ != null)
      hashCode ^= this.Auction.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.auction_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Auction);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.auction_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Auction);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CreateMarketAuctionResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.auction_ != null)
    {
      if (this.auction_ == null)
        this.Auction = new MarketAuction();
      this.Auction.MergeFrom(other.Auction);
    }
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
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 18:
          if (this.auction_ == null)
            this.Auction = new MarketAuction();
          input.ReadMessage((IMessage) this.Auction);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

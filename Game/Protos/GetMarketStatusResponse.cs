// Decompiled with JetBrains decompiler
// Type: Protos.GetMarketStatusResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetMarketStatusResponse : 
  IMessage<GetMarketStatusResponse>,
  IMessage,
  IEquatable<GetMarketStatusResponse>,
  IDeepCloneable<GetMarketStatusResponse>
{
  private static readonly MessageParser<GetMarketStatusResponse> _parser = new MessageParser<GetMarketStatusResponse>((Func<GetMarketStatusResponse>) (() => new GetMarketStatusResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MarketOrderStatusFieldNumber = 1;
  private MarketStatus marketOrderStatus_;
  public const int MarketAuctionStatusFieldNumber = 2;
  private MarketStatus marketAuctionStatus_;

  [DebuggerNonUserCode]
  public static MessageParser<GetMarketStatusResponse> Parser => GetMarketStatusResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[43];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetMarketStatusResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetMarketStatusResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetMarketStatusResponse(GetMarketStatusResponse other)
    : this()
  {
    this.marketOrderStatus_ = other.marketOrderStatus_;
    this.marketAuctionStatus_ = other.marketAuctionStatus_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetMarketStatusResponse Clone() => new GetMarketStatusResponse(this);

  [DebuggerNonUserCode]
  public MarketStatus MarketOrderStatus
  {
    get => this.marketOrderStatus_;
    set => this.marketOrderStatus_ = value;
  }

  [DebuggerNonUserCode]
  public MarketStatus MarketAuctionStatus
  {
    get => this.marketAuctionStatus_;
    set => this.marketAuctionStatus_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetMarketStatusResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetMarketStatusResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MarketOrderStatus == other.MarketOrderStatus && this.MarketAuctionStatus == other.MarketAuctionStatus && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    MarketStatus marketStatus;
    if (this.MarketOrderStatus != MarketStatus.MarketInvalid)
    {
      int num = hashCode1;
      marketStatus = this.MarketOrderStatus;
      int hashCode2 = marketStatus.GetHashCode();
      hashCode1 = num ^ hashCode2;
    }
    if (this.MarketAuctionStatus != MarketStatus.MarketInvalid)
    {
      int num = hashCode1;
      marketStatus = this.MarketAuctionStatus;
      int hashCode3 = marketStatus.GetHashCode();
      hashCode1 = num ^ hashCode3;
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
    if (this.MarketOrderStatus != MarketStatus.MarketInvalid)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.MarketOrderStatus);
    }
    if (this.MarketAuctionStatus != MarketStatus.MarketInvalid)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.MarketAuctionStatus);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MarketOrderStatus != MarketStatus.MarketInvalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.MarketOrderStatus);
    if (this.MarketAuctionStatus != MarketStatus.MarketInvalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.MarketAuctionStatus);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetMarketStatusResponse other)
  {
    if (other == null)
      return;
    if (other.MarketOrderStatus != MarketStatus.MarketInvalid)
      this.MarketOrderStatus = other.MarketOrderStatus;
    if (other.MarketAuctionStatus != MarketStatus.MarketInvalid)
      this.MarketAuctionStatus = other.MarketAuctionStatus;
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
          this.MarketOrderStatus = (MarketStatus) input.ReadEnum();
          continue;
        case 16 /*0x10*/:
          this.MarketAuctionStatus = (MarketStatus) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

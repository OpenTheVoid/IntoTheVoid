// Decompiled with JetBrains decompiler
// Type: Protos.BidMarketAuctionResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BidMarketAuctionResponse : 
  IMessage<BidMarketAuctionResponse>,
  IMessage,
  IEquatable<BidMarketAuctionResponse>,
  IDeepCloneable<BidMarketAuctionResponse>
{
  private static readonly MessageParser<BidMarketAuctionResponse> _parser = new MessageParser<BidMarketAuctionResponse>((Func<BidMarketAuctionResponse>) (() => new BidMarketAuctionResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AuctionIDFieldNumber = 1;
  private long auctionID_;
  public const int TopPriceFieldNumber = 2;
  private int topPrice_;
  public const int FinishedAtFieldNumber = 3;
  private long finishedAt_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;
  public const int ErrorCodeFieldNumber = 5;
  private string errorCode_ = "";
  public const int BidPriceFieldNumber = 6;
  private int bidPrice_;

  [DebuggerNonUserCode]
  public static MessageParser<BidMarketAuctionResponse> Parser => BidMarketAuctionResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[25];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BidMarketAuctionResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BidMarketAuctionResponse()
  {
  }

  [DebuggerNonUserCode]
  public BidMarketAuctionResponse(BidMarketAuctionResponse other)
    : this()
  {
    this.auctionID_ = other.auctionID_;
    this.topPrice_ = other.topPrice_;
    this.finishedAt_ = other.finishedAt_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.errorCode_ = other.errorCode_;
    this.bidPrice_ = other.bidPrice_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BidMarketAuctionResponse Clone() => new BidMarketAuctionResponse(this);

  [DebuggerNonUserCode]
  public long AuctionID
  {
    get => this.auctionID_;
    set => this.auctionID_ = value;
  }

  [DebuggerNonUserCode]
  public int TopPrice
  {
    get => this.topPrice_;
    set => this.topPrice_ = value;
  }

  [DebuggerNonUserCode]
  public long FinishedAt
  {
    get => this.finishedAt_;
    set => this.finishedAt_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public string ErrorCode
  {
    get => this.errorCode_;
    set => this.errorCode_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int BidPrice
  {
    get => this.bidPrice_;
    set => this.bidPrice_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BidMarketAuctionResponse);

  [DebuggerNonUserCode]
  public bool Equals(BidMarketAuctionResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AuctionID == other.AuctionID && this.TopPrice == other.TopPrice && this.FinishedAt == other.FinishedAt && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && !(this.ErrorCode != other.ErrorCode) && this.BidPrice == other.BidPrice && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    long num1;
    if (this.AuctionID != 0L)
    {
      int num2 = hashCode1;
      num1 = this.AuctionID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    int num3;
    if (this.TopPrice != 0)
    {
      int num4 = hashCode1;
      num3 = this.TopPrice;
      int hashCode3 = num3.GetHashCode();
      hashCode1 = num4 ^ hashCode3;
    }
    if (this.FinishedAt != 0L)
    {
      int num5 = hashCode1;
      num1 = this.FinishedAt;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode4;
    }
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this.ErrorCode.Length != 0)
      hashCode1 ^= this.ErrorCode.GetHashCode();
    if (this.BidPrice != 0)
    {
      int num6 = hashCode1;
      num3 = this.BidPrice;
      int hashCode5 = num3.GetHashCode();
      hashCode1 = num6 ^ hashCode5;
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
    if (this.AuctionID != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.AuctionID);
    }
    if (this.TopPrice != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.TopPrice);
    }
    if (this.FinishedAt != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.FinishedAt);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.ErrorCode.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.ErrorCode);
    }
    if (this.BidPrice != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.BidPrice);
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
    if (this.TopPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TopPrice);
    if (this.FinishedAt != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.FinishedAt);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.ErrorCode.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ErrorCode);
    if (this.BidPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BidPrice);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BidMarketAuctionResponse other)
  {
    if (other == null)
      return;
    if (other.AuctionID != 0L)
      this.AuctionID = other.AuctionID;
    if (other.TopPrice != 0)
      this.TopPrice = other.TopPrice;
    if (other.FinishedAt != 0L)
      this.FinishedAt = other.FinishedAt;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.ErrorCode.Length != 0)
      this.ErrorCode = other.ErrorCode;
    if (other.BidPrice != 0)
      this.BidPrice = other.BidPrice;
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
          this.AuctionID = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.TopPrice = input.ReadInt32();
          continue;
        case 24:
          this.FinishedAt = input.ReadInt64();
          continue;
        case 34:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 42:
          this.ErrorCode = input.ReadString();
          continue;
        case 48 /*0x30*/:
          this.BidPrice = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

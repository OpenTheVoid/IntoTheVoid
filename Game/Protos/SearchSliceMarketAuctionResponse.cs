// Decompiled with JetBrains decompiler
// Type: Protos.SearchSliceMarketAuctionResponse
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

public sealed class SearchSliceMarketAuctionResponse : 
  IMessage<SearchSliceMarketAuctionResponse>,
  IMessage,
  IEquatable<SearchSliceMarketAuctionResponse>,
  IDeepCloneable<SearchSliceMarketAuctionResponse>
{
  private static readonly MessageParser<SearchSliceMarketAuctionResponse> _parser = new MessageParser<SearchSliceMarketAuctionResponse>((Func<SearchSliceMarketAuctionResponse>) (() => new SearchSliceMarketAuctionResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PageFieldNumber = 1;
  private int page_;
  public const int TotalFieldNumber = 2;
  private int total_;
  public const int AuctionsFieldNumber = 3;
  private static readonly FieldCodec<MarketAuction> _repeated_auctions_codec = FieldCodec.ForMessage<MarketAuction>(26U, MarketAuction.Parser);
  private readonly RepeatedField<MarketAuction> auctions_ = new RepeatedField<MarketAuction>();

  [DebuggerNonUserCode]
  public static MessageParser<SearchSliceMarketAuctionResponse> Parser
  {
    get => SearchSliceMarketAuctionResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[61];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SearchSliceMarketAuctionResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SearchSliceMarketAuctionResponse()
  {
  }

  [DebuggerNonUserCode]
  public SearchSliceMarketAuctionResponse(SearchSliceMarketAuctionResponse other)
    : this()
  {
    this.page_ = other.page_;
    this.total_ = other.total_;
    this.auctions_ = other.auctions_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SearchSliceMarketAuctionResponse Clone() => new SearchSliceMarketAuctionResponse(this);

  [DebuggerNonUserCode]
  public int Page
  {
    get => this.page_;
    set => this.page_ = value;
  }

  [DebuggerNonUserCode]
  public int Total
  {
    get => this.total_;
    set => this.total_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<MarketAuction> Auctions => this.auctions_;

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as SearchSliceMarketAuctionResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(SearchSliceMarketAuctionResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Page == other.Page && this.Total == other.Total && this.auctions_.Equals(other.auctions_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.Page != 0)
    {
      int num3 = num1;
      num2 = this.Page;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.Total != 0)
    {
      int num4 = num1;
      num2 = this.Total;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.auctions_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Page != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Page);
    }
    if (this.Total != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Total);
    }
    this.auctions_.WriteTo(output, SearchSliceMarketAuctionResponse._repeated_auctions_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Page != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Page);
    if (this.Total != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Total);
    int size = num + this.auctions_.CalculateSize(SearchSliceMarketAuctionResponse._repeated_auctions_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SearchSliceMarketAuctionResponse other)
  {
    if (other == null)
      return;
    if (other.Page != 0)
      this.Page = other.Page;
    if (other.Total != 0)
      this.Total = other.Total;
    this.auctions_.Add((IEnumerable<MarketAuction>) other.auctions_);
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
          this.Page = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Total = input.ReadInt32();
          continue;
        case 26:
          this.auctions_.AddEntriesFrom(input, SearchSliceMarketAuctionResponse._repeated_auctions_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

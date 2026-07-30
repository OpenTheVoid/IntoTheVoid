// Decompiled with JetBrains decompiler
// Type: Protos.SearchPetMarketAuctionResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SearchPetMarketAuctionResponse : 
  IMessage<SearchPetMarketAuctionResponse>,
  IMessage,
  IEquatable<SearchPetMarketAuctionResponse>,
  IDeepCloneable<SearchPetMarketAuctionResponse>
{
  private static readonly MessageParser<SearchPetMarketAuctionResponse> _parser = new MessageParser<SearchPetMarketAuctionResponse>((Func<SearchPetMarketAuctionResponse>) (() => new SearchPetMarketAuctionResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TotalFieldNumber = 1;
  private int total_;
  public const int PageFieldNumber = 2;
  private int page_;
  public const int PageSizeFieldNumber = 3;
  private int pageSize_;

  [DebuggerNonUserCode]
  public static MessageParser<SearchPetMarketAuctionResponse> Parser
  {
    get => SearchPetMarketAuctionResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[34];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SearchPetMarketAuctionResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SearchPetMarketAuctionResponse()
  {
  }

  [DebuggerNonUserCode]
  public SearchPetMarketAuctionResponse(SearchPetMarketAuctionResponse other)
    : this()
  {
    this.total_ = other.total_;
    this.page_ = other.page_;
    this.pageSize_ = other.pageSize_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SearchPetMarketAuctionResponse Clone() => new SearchPetMarketAuctionResponse(this);

  [DebuggerNonUserCode]
  public int Total
  {
    get => this.total_;
    set => this.total_ = value;
  }

  [DebuggerNonUserCode]
  public int Page
  {
    get => this.page_;
    set => this.page_ = value;
  }

  [DebuggerNonUserCode]
  public int PageSize
  {
    get => this.pageSize_;
    set => this.pageSize_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SearchPetMarketAuctionResponse);

  [DebuggerNonUserCode]
  public bool Equals(SearchPetMarketAuctionResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Total == other.Total && this.Page == other.Page && this.PageSize == other.PageSize && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.Total != 0)
    {
      int num2 = hashCode1;
      num1 = this.Total;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Page != 0)
    {
      int num3 = hashCode1;
      num1 = this.Page;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.PageSize != 0)
    {
      int num4 = hashCode1;
      num1 = this.PageSize;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.Total != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Total);
    }
    if (this.Page != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Page);
    }
    if (this.PageSize != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.PageSize);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Total != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Total);
    if (this.Page != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Page);
    if (this.PageSize != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PageSize);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SearchPetMarketAuctionResponse other)
  {
    if (other == null)
      return;
    if (other.Total != 0)
      this.Total = other.Total;
    if (other.Page != 0)
      this.Page = other.Page;
    if (other.PageSize != 0)
      this.PageSize = other.PageSize;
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
          this.Total = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Page = input.ReadInt32();
          continue;
        case 24:
          this.PageSize = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.SearchPetMarketAuctionRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SearchPetMarketAuctionRequest : 
  IMessage<SearchPetMarketAuctionRequest>,
  IMessage,
  IEquatable<SearchPetMarketAuctionRequest>,
  IDeepCloneable<SearchPetMarketAuctionRequest>
{
  private static readonly MessageParser<SearchPetMarketAuctionRequest> _parser = new MessageParser<SearchPetMarketAuctionRequest>((Func<SearchPetMarketAuctionRequest>) (() => new SearchPetMarketAuctionRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PageFieldNumber = 1;
  private int page_;
  public const int PageSizeFieldNumber = 2;
  private int pageSize_;

  [DebuggerNonUserCode]
  public static MessageParser<SearchPetMarketAuctionRequest> Parser
  {
    get => SearchPetMarketAuctionRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[33];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SearchPetMarketAuctionRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SearchPetMarketAuctionRequest()
  {
  }

  [DebuggerNonUserCode]
  public SearchPetMarketAuctionRequest(SearchPetMarketAuctionRequest other)
    : this()
  {
    this.page_ = other.page_;
    this.pageSize_ = other.pageSize_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SearchPetMarketAuctionRequest Clone() => new SearchPetMarketAuctionRequest(this);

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
  public override bool Equals(object other) => this.Equals(other as SearchPetMarketAuctionRequest);

  [DebuggerNonUserCode]
  public bool Equals(SearchPetMarketAuctionRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Page == other.Page && this.PageSize == other.PageSize && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.Page != 0)
    {
      int num2 = hashCode1;
      num1 = this.Page;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.PageSize != 0)
    {
      int num3 = hashCode1;
      num1 = this.PageSize;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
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
    if (this.Page != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Page);
    }
    if (this.PageSize != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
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
    if (this.Page != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Page);
    if (this.PageSize != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PageSize);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SearchPetMarketAuctionRequest other)
  {
    if (other == null)
      return;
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
          this.Page = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.PageSize = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

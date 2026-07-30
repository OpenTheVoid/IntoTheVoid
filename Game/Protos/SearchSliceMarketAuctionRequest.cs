// Decompiled with JetBrains decompiler
// Type: Protos.SearchSliceMarketAuctionRequest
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

public sealed class SearchSliceMarketAuctionRequest : 
  IMessage<SearchSliceMarketAuctionRequest>,
  IMessage,
  IEquatable<SearchSliceMarketAuctionRequest>,
  IDeepCloneable<SearchSliceMarketAuctionRequest>
{
  private static readonly MessageParser<SearchSliceMarketAuctionRequest> _parser = new MessageParser<SearchSliceMarketAuctionRequest>((Func<SearchSliceMarketAuctionRequest>) (() => new SearchSliceMarketAuctionRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PageFieldNumber = 1;
  private int page_;
  public const int PetItemsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_petItems_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> petItems_ = new RepeatedField<int>();
  public const int GenesFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_genes_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> genes_ = new RepeatedField<int>();
  public const int StatusFieldNumber = 4;
  private AuctionStatus status_;
  public const int SortKeyFieldNumber = 5;
  private int sortKey_;
  public const int DescFieldNumber = 6;
  private bool desc_;

  [DebuggerNonUserCode]
  public static MessageParser<SearchSliceMarketAuctionRequest> Parser
  {
    get => SearchSliceMarketAuctionRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[60];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SearchSliceMarketAuctionRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SearchSliceMarketAuctionRequest()
  {
  }

  [DebuggerNonUserCode]
  public SearchSliceMarketAuctionRequest(SearchSliceMarketAuctionRequest other)
    : this()
  {
    this.page_ = other.page_;
    this.petItems_ = other.petItems_.Clone();
    this.genes_ = other.genes_.Clone();
    this.status_ = other.status_;
    this.sortKey_ = other.sortKey_;
    this.desc_ = other.desc_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SearchSliceMarketAuctionRequest Clone() => new SearchSliceMarketAuctionRequest(this);

  [DebuggerNonUserCode]
  public int Page
  {
    get => this.page_;
    set => this.page_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> PetItems => this.petItems_;

  [DebuggerNonUserCode]
  public RepeatedField<int> Genes => this.genes_;

  [DebuggerNonUserCode]
  public AuctionStatus Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public int SortKey
  {
    get => this.sortKey_;
    set => this.sortKey_ = value;
  }

  [DebuggerNonUserCode]
  public bool Desc
  {
    get => this.desc_;
    set => this.desc_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as SearchSliceMarketAuctionRequest);
  }

  [DebuggerNonUserCode]
  public bool Equals(SearchSliceMarketAuctionRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Page == other.Page && this.petItems_.Equals(other.petItems_) && this.genes_.Equals(other.genes_) && this.Status == other.Status && this.SortKey == other.SortKey && this.Desc == other.Desc && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    int hashCode1 = num1 ^ this.petItems_.GetHashCode() ^ this.genes_.GetHashCode();
    if (this.Status != AuctionStatus.Invalid)
      hashCode1 ^= this.Status.GetHashCode();
    if (this.SortKey != 0)
    {
      int num4 = hashCode1;
      num2 = this.SortKey;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.Desc)
      hashCode1 ^= this.Desc.GetHashCode();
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
    this.petItems_.WriteTo(output, SearchSliceMarketAuctionRequest._repeated_petItems_codec);
    this.genes_.WriteTo(output, SearchSliceMarketAuctionRequest._repeated_genes_codec);
    if (this.Status != AuctionStatus.Invalid)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteEnum((int) this.Status);
    }
    if (this.SortKey != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.SortKey);
    }
    if (this.Desc)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteBool(this.Desc);
    }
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
    int size = num + this.petItems_.CalculateSize(SearchSliceMarketAuctionRequest._repeated_petItems_codec) + this.genes_.CalculateSize(SearchSliceMarketAuctionRequest._repeated_genes_codec);
    if (this.Status != AuctionStatus.Invalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Status);
    if (this.SortKey != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SortKey);
    if (this.Desc)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SearchSliceMarketAuctionRequest other)
  {
    if (other == null)
      return;
    if (other.Page != 0)
      this.Page = other.Page;
    this.petItems_.Add((IEnumerable<int>) other.petItems_);
    this.genes_.Add((IEnumerable<int>) other.genes_);
    if (other.Status != AuctionStatus.Invalid)
      this.Status = other.Status;
    if (other.SortKey != 0)
      this.SortKey = other.SortKey;
    if (other.Desc)
      this.Desc = other.Desc;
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
        case 18:
          this.petItems_.AddEntriesFrom(input, SearchSliceMarketAuctionRequest._repeated_petItems_codec);
          continue;
        case 24:
        case 26:
          this.genes_.AddEntriesFrom(input, SearchSliceMarketAuctionRequest._repeated_genes_codec);
          continue;
        case 32 /*0x20*/:
          this.Status = (AuctionStatus) input.ReadEnum();
          continue;
        case 40:
          this.SortKey = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.Desc = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

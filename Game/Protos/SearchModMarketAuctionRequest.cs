// Decompiled with JetBrains decompiler
// Type: Protos.SearchModMarketAuctionRequest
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

public sealed class SearchModMarketAuctionRequest : 
  IMessage<SearchModMarketAuctionRequest>,
  IMessage,
  IEquatable<SearchModMarketAuctionRequest>,
  IDeepCloneable<SearchModMarketAuctionRequest>
{
  private static readonly MessageParser<SearchModMarketAuctionRequest> _parser = new MessageParser<SearchModMarketAuctionRequest>((Func<SearchModMarketAuctionRequest>) (() => new SearchModMarketAuctionRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PageFieldNumber = 1;
  private int page_;
  public const int ModItemIDsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_modItemIDs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> modItemIDs_ = new RepeatedField<int>();
  public const int PolaritiesFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_polarities_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> polarities_ = new RepeatedField<int>();
  public const int RivenTypeFieldNumber = 4;
  private static readonly FieldCodec<int> _repeated_rivenType_codec = FieldCodec.ForInt32(34U);
  private readonly RepeatedField<int> rivenType_ = new RepeatedField<int>();
  public const int PositiveAttributeIDsFieldNumber = 5;
  private static readonly FieldCodec<int> _repeated_positiveAttributeIDs_codec = FieldCodec.ForInt32(42U);
  private readonly RepeatedField<int> positiveAttributeIDs_ = new RepeatedField<int>();
  public const int NegativeAttributeIDsFieldNumber = 6;
  private static readonly FieldCodec<int> _repeated_negativeAttributeIDs_codec = FieldCodec.ForInt32(50U);
  private readonly RepeatedField<int> negativeAttributeIDs_ = new RepeatedField<int>();
  public const int CastCountMinFieldNumber = 7;
  private int castCountMin_;
  public const int CastCountMaxFieldNumber = 8;
  private int castCountMax_;
  public const int IsFullRankFieldNumber = 9;
  private bool isFullRank_;
  public const int StatusFieldNumber = 10;
  private AuctionStatus status_;
  public const int MrMeetOnlyFieldNumber = 11;
  private bool mrMeetOnly_;
  public const int SortKeyFieldNumber = 12;
  private int sortKey_;
  public const int DescFieldNumber = 13;
  private bool desc_;

  [DebuggerNonUserCode]
  public static MessageParser<SearchModMarketAuctionRequest> Parser
  {
    get => SearchModMarketAuctionRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[29];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SearchModMarketAuctionRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SearchModMarketAuctionRequest()
  {
  }

  [DebuggerNonUserCode]
  public SearchModMarketAuctionRequest(SearchModMarketAuctionRequest other)
    : this()
  {
    this.page_ = other.page_;
    this.modItemIDs_ = other.modItemIDs_.Clone();
    this.polarities_ = other.polarities_.Clone();
    this.rivenType_ = other.rivenType_.Clone();
    this.positiveAttributeIDs_ = other.positiveAttributeIDs_.Clone();
    this.negativeAttributeIDs_ = other.negativeAttributeIDs_.Clone();
    this.castCountMin_ = other.castCountMin_;
    this.castCountMax_ = other.castCountMax_;
    this.isFullRank_ = other.isFullRank_;
    this.status_ = other.status_;
    this.mrMeetOnly_ = other.mrMeetOnly_;
    this.sortKey_ = other.sortKey_;
    this.desc_ = other.desc_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SearchModMarketAuctionRequest Clone() => new SearchModMarketAuctionRequest(this);

  [DebuggerNonUserCode]
  public int Page
  {
    get => this.page_;
    set => this.page_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> ModItemIDs => this.modItemIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<int> Polarities => this.polarities_;

  [DebuggerNonUserCode]
  public RepeatedField<int> RivenType => this.rivenType_;

  [DebuggerNonUserCode]
  public RepeatedField<int> PositiveAttributeIDs => this.positiveAttributeIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<int> NegativeAttributeIDs => this.negativeAttributeIDs_;

  [DebuggerNonUserCode]
  public int CastCountMin
  {
    get => this.castCountMin_;
    set => this.castCountMin_ = value;
  }

  [DebuggerNonUserCode]
  public int CastCountMax
  {
    get => this.castCountMax_;
    set => this.castCountMax_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsFullRank
  {
    get => this.isFullRank_;
    set => this.isFullRank_ = value;
  }

  [DebuggerNonUserCode]
  public AuctionStatus Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public bool MrMeetOnly
  {
    get => this.mrMeetOnly_;
    set => this.mrMeetOnly_ = value;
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
  public override bool Equals(object other) => this.Equals(other as SearchModMarketAuctionRequest);

  [DebuggerNonUserCode]
  public bool Equals(SearchModMarketAuctionRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Page == other.Page && this.modItemIDs_.Equals(other.modItemIDs_) && this.polarities_.Equals(other.polarities_) && this.rivenType_.Equals(other.rivenType_) && this.positiveAttributeIDs_.Equals(other.positiveAttributeIDs_) && this.negativeAttributeIDs_.Equals(other.negativeAttributeIDs_) && this.CastCountMin == other.CastCountMin && this.CastCountMax == other.CastCountMax && this.IsFullRank == other.IsFullRank && this.Status == other.Status && this.MrMeetOnly == other.MrMeetOnly && this.SortKey == other.SortKey && this.Desc == other.Desc && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    int hashCode1 = num1 ^ this.modItemIDs_.GetHashCode() ^ this.polarities_.GetHashCode() ^ this.rivenType_.GetHashCode() ^ this.positiveAttributeIDs_.GetHashCode() ^ this.negativeAttributeIDs_.GetHashCode();
    if (this.CastCountMin != 0)
    {
      int num4 = hashCode1;
      num2 = this.CastCountMin;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.CastCountMax != 0)
    {
      int num5 = hashCode1;
      num2 = this.CastCountMax;
      int hashCode3 = num2.GetHashCode();
      hashCode1 = num5 ^ hashCode3;
    }
    bool flag;
    if (this.IsFullRank)
    {
      int num6 = hashCode1;
      flag = this.IsFullRank;
      int hashCode4 = flag.GetHashCode();
      hashCode1 = num6 ^ hashCode4;
    }
    if (this.Status != AuctionStatus.Invalid)
      hashCode1 ^= this.Status.GetHashCode();
    if (this.MrMeetOnly)
    {
      int num7 = hashCode1;
      flag = this.MrMeetOnly;
      int hashCode5 = flag.GetHashCode();
      hashCode1 = num7 ^ hashCode5;
    }
    if (this.SortKey != 0)
    {
      int num8 = hashCode1;
      num2 = this.SortKey;
      int hashCode6 = num2.GetHashCode();
      hashCode1 = num8 ^ hashCode6;
    }
    if (this.Desc)
    {
      int num9 = hashCode1;
      flag = this.Desc;
      int hashCode7 = flag.GetHashCode();
      hashCode1 = num9 ^ hashCode7;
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
    this.modItemIDs_.WriteTo(output, SearchModMarketAuctionRequest._repeated_modItemIDs_codec);
    this.polarities_.WriteTo(output, SearchModMarketAuctionRequest._repeated_polarities_codec);
    this.rivenType_.WriteTo(output, SearchModMarketAuctionRequest._repeated_rivenType_codec);
    this.positiveAttributeIDs_.WriteTo(output, SearchModMarketAuctionRequest._repeated_positiveAttributeIDs_codec);
    this.negativeAttributeIDs_.WriteTo(output, SearchModMarketAuctionRequest._repeated_negativeAttributeIDs_codec);
    if (this.CastCountMin != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.CastCountMin);
    }
    if (this.CastCountMax != 0)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt32(this.CastCountMax);
    }
    if (this.IsFullRank)
    {
      output.WriteRawTag((byte) 72);
      output.WriteBool(this.IsFullRank);
    }
    if (this.Status != AuctionStatus.Invalid)
    {
      output.WriteRawTag((byte) 80 /*0x50*/);
      output.WriteEnum((int) this.Status);
    }
    if (this.MrMeetOnly)
    {
      output.WriteRawTag((byte) 88);
      output.WriteBool(this.MrMeetOnly);
    }
    if (this.SortKey != 0)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteInt32(this.SortKey);
    }
    if (this.Desc)
    {
      output.WriteRawTag((byte) 104);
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
    int size = num + this.modItemIDs_.CalculateSize(SearchModMarketAuctionRequest._repeated_modItemIDs_codec) + this.polarities_.CalculateSize(SearchModMarketAuctionRequest._repeated_polarities_codec) + this.rivenType_.CalculateSize(SearchModMarketAuctionRequest._repeated_rivenType_codec) + this.positiveAttributeIDs_.CalculateSize(SearchModMarketAuctionRequest._repeated_positiveAttributeIDs_codec) + this.negativeAttributeIDs_.CalculateSize(SearchModMarketAuctionRequest._repeated_negativeAttributeIDs_codec);
    if (this.CastCountMin != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CastCountMin);
    if (this.CastCountMax != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CastCountMax);
    if (this.IsFullRank)
      size += 2;
    if (this.Status != AuctionStatus.Invalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Status);
    if (this.MrMeetOnly)
      size += 2;
    if (this.SortKey != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SortKey);
    if (this.Desc)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SearchModMarketAuctionRequest other)
  {
    if (other == null)
      return;
    if (other.Page != 0)
      this.Page = other.Page;
    this.modItemIDs_.Add((IEnumerable<int>) other.modItemIDs_);
    this.polarities_.Add((IEnumerable<int>) other.polarities_);
    this.rivenType_.Add((IEnumerable<int>) other.rivenType_);
    this.positiveAttributeIDs_.Add((IEnumerable<int>) other.positiveAttributeIDs_);
    this.negativeAttributeIDs_.Add((IEnumerable<int>) other.negativeAttributeIDs_);
    if (other.CastCountMin != 0)
      this.CastCountMin = other.CastCountMin;
    if (other.CastCountMax != 0)
      this.CastCountMax = other.CastCountMax;
    if (other.IsFullRank)
      this.IsFullRank = other.IsFullRank;
    if (other.Status != AuctionStatus.Invalid)
      this.Status = other.Status;
    if (other.MrMeetOnly)
      this.MrMeetOnly = other.MrMeetOnly;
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
          this.modItemIDs_.AddEntriesFrom(input, SearchModMarketAuctionRequest._repeated_modItemIDs_codec);
          continue;
        case 24:
        case 26:
          this.polarities_.AddEntriesFrom(input, SearchModMarketAuctionRequest._repeated_polarities_codec);
          continue;
        case 32 /*0x20*/:
        case 34:
          this.rivenType_.AddEntriesFrom(input, SearchModMarketAuctionRequest._repeated_rivenType_codec);
          continue;
        case 40:
        case 42:
          this.positiveAttributeIDs_.AddEntriesFrom(input, SearchModMarketAuctionRequest._repeated_positiveAttributeIDs_codec);
          continue;
        case 48 /*0x30*/:
        case 50:
          this.negativeAttributeIDs_.AddEntriesFrom(input, SearchModMarketAuctionRequest._repeated_negativeAttributeIDs_codec);
          continue;
        case 56:
          this.CastCountMin = input.ReadInt32();
          continue;
        case 64 /*0x40*/:
          this.CastCountMax = input.ReadInt32();
          continue;
        case 72:
          this.IsFullRank = input.ReadBool();
          continue;
        case 80 /*0x50*/:
          this.Status = (AuctionStatus) input.ReadEnum();
          continue;
        case 88:
          this.MrMeetOnly = input.ReadBool();
          continue;
        case 96 /*0x60*/:
          this.SortKey = input.ReadInt32();
          continue;
        case 104:
          this.Desc = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.SearchGuildInfoResponse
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

public sealed class SearchGuildInfoResponse : 
  IMessage<SearchGuildInfoResponse>,
  IMessage,
  IEquatable<SearchGuildInfoResponse>,
  IDeepCloneable<SearchGuildInfoResponse>
{
  private static readonly MessageParser<SearchGuildInfoResponse> _parser = new MessageParser<SearchGuildInfoResponse>((Func<SearchGuildInfoResponse>) (() => new SearchGuildInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int GuildInfoListFieldNumber = 1;
  private static readonly FieldCodec<GuildInfo> _repeated_guildInfoList_codec = FieldCodec.ForMessage<GuildInfo>(10U, GuildInfo.Parser);
  private readonly RepeatedField<GuildInfo> guildInfoList_ = new RepeatedField<GuildInfo>();
  public const int CurrPageFieldNumber = 2;
  private int currPage_;
  public const int MaxPageFieldNumber = 3;
  private int maxPage_;

  [DebuggerNonUserCode]
  public static MessageParser<SearchGuildInfoResponse> Parser => SearchGuildInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SearchGuildInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SearchGuildInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public SearchGuildInfoResponse(SearchGuildInfoResponse other)
    : this()
  {
    this.guildInfoList_ = other.guildInfoList_.Clone();
    this.currPage_ = other.currPage_;
    this.maxPage_ = other.maxPage_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SearchGuildInfoResponse Clone() => new SearchGuildInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<GuildInfo> GuildInfoList => this.guildInfoList_;

  [DebuggerNonUserCode]
  public int CurrPage
  {
    get => this.currPage_;
    set => this.currPage_ = value;
  }

  [DebuggerNonUserCode]
  public int MaxPage
  {
    get => this.maxPage_;
    set => this.maxPage_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SearchGuildInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(SearchGuildInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.guildInfoList_.Equals(other.guildInfoList_) && this.CurrPage == other.CurrPage && this.MaxPage == other.MaxPage && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.guildInfoList_.GetHashCode();
    if (this.CurrPage != 0)
      hashCode ^= this.CurrPage.GetHashCode();
    if (this.MaxPage != 0)
      hashCode ^= this.MaxPage.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.guildInfoList_.WriteTo(output, SearchGuildInfoResponse._repeated_guildInfoList_codec);
    if (this.CurrPage != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CurrPage);
    }
    if (this.MaxPage != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.MaxPage);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.guildInfoList_.CalculateSize(SearchGuildInfoResponse._repeated_guildInfoList_codec);
    if (this.CurrPage != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CurrPage);
    if (this.MaxPage != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MaxPage);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SearchGuildInfoResponse other)
  {
    if (other == null)
      return;
    this.guildInfoList_.Add((IEnumerable<GuildInfo>) other.guildInfoList_);
    if (other.CurrPage != 0)
      this.CurrPage = other.CurrPage;
    if (other.MaxPage != 0)
      this.MaxPage = other.MaxPage;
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
          this.guildInfoList_.AddEntriesFrom(input, SearchGuildInfoResponse._repeated_guildInfoList_codec);
          continue;
        case 16 /*0x10*/:
          this.CurrPage = input.ReadInt32();
          continue;
        case 24:
          this.MaxPage = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

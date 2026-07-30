// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildPointRankResponse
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

public sealed class GetGuildPointRankResponse : 
  IMessage<GetGuildPointRankResponse>,
  IMessage,
  IEquatable<GetGuildPointRankResponse>,
  IDeepCloneable<GetGuildPointRankResponse>
{
  private static readonly MessageParser<GetGuildPointRankResponse> _parser = new MessageParser<GetGuildPointRankResponse>((Func<GetGuildPointRankResponse>) (() => new GetGuildPointRankResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RankListFieldNumber = 1;
  private static readonly FieldCodec<GuildPointRankData> _repeated_rankList_codec = FieldCodec.ForMessage<GuildPointRankData>(10U, GuildPointRankData.Parser);
  private readonly RepeatedField<GuildPointRankData> rankList_ = new RepeatedField<GuildPointRankData>();
  public const int SelfRankFieldNumber = 2;
  private int selfRank_;

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildPointRankResponse> Parser
  {
    get => GetGuildPointRankResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[43];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildPointRankResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildPointRankResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildPointRankResponse(GetGuildPointRankResponse other)
    : this()
  {
    this.rankList_ = other.rankList_.Clone();
    this.selfRank_ = other.selfRank_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildPointRankResponse Clone() => new GetGuildPointRankResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<GuildPointRankData> RankList => this.rankList_;

  [DebuggerNonUserCode]
  public int SelfRank
  {
    get => this.selfRank_;
    set => this.selfRank_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildPointRankResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildPointRankResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.rankList_.Equals(other.rankList_) && this.SelfRank == other.SelfRank && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.rankList_.GetHashCode();
    if (this.SelfRank != 0)
      hashCode ^= this.SelfRank.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.rankList_.WriteTo(output, GetGuildPointRankResponse._repeated_rankList_codec);
    if (this.SelfRank != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SelfRank);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.rankList_.CalculateSize(GetGuildPointRankResponse._repeated_rankList_codec);
    if (this.SelfRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SelfRank);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildPointRankResponse other)
  {
    if (other == null)
      return;
    this.rankList_.Add((IEnumerable<GuildPointRankData>) other.rankList_);
    if (other.SelfRank != 0)
      this.SelfRank = other.SelfRank;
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
          this.rankList_.AddEntriesFrom(input, GetGuildPointRankResponse._repeated_rankList_codec);
          continue;
        case 16 /*0x10*/:
          this.SelfRank = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

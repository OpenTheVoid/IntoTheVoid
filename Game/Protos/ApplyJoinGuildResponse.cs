// Decompiled with JetBrains decompiler
// Type: Protos.ApplyJoinGuildResponse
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

public sealed class ApplyJoinGuildResponse : 
  IMessage<ApplyJoinGuildResponse>,
  IMessage,
  IEquatable<ApplyJoinGuildResponse>,
  IDeepCloneable<ApplyJoinGuildResponse>
{
  private static readonly MessageParser<ApplyJoinGuildResponse> _parser = new MessageParser<ApplyJoinGuildResponse>((Func<ApplyJoinGuildResponse>) (() => new ApplyJoinGuildResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InfoFieldNumber = 1;
  private GuildInfo info_;
  public const int MemberFieldNumber = 2;
  private GuildMember member_;
  public const int GuideQuestFieldNumber = 3;
  private static readonly FieldCodec<ShowQuestData> _repeated_guideQuest_codec = FieldCodec.ForMessage<ShowQuestData>(26U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> guideQuest_ = new RepeatedField<ShowQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<ApplyJoinGuildResponse> Parser => ApplyJoinGuildResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[19];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ApplyJoinGuildResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ApplyJoinGuildResponse()
  {
  }

  [DebuggerNonUserCode]
  public ApplyJoinGuildResponse(ApplyJoinGuildResponse other)
    : this()
  {
    this.info_ = other.info_ != null ? other.info_.Clone() : (GuildInfo) null;
    this.member_ = other.member_ != null ? other.member_.Clone() : (GuildMember) null;
    this.guideQuest_ = other.guideQuest_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ApplyJoinGuildResponse Clone() => new ApplyJoinGuildResponse(this);

  [DebuggerNonUserCode]
  public GuildInfo Info
  {
    get => this.info_;
    set => this.info_ = value;
  }

  [DebuggerNonUserCode]
  public GuildMember Member
  {
    get => this.member_;
    set => this.member_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> GuideQuest => this.guideQuest_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ApplyJoinGuildResponse);

  [DebuggerNonUserCode]
  public bool Equals(ApplyJoinGuildResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Info, (object) other.Info) && object.Equals((object) this.Member, (object) other.Member) && this.guideQuest_.Equals(other.guideQuest_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.info_ != null)
      num ^= this.Info.GetHashCode();
    if (this.member_ != null)
      num ^= this.Member.GetHashCode();
    int hashCode = num ^ this.guideQuest_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.info_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Info);
    }
    if (this.member_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Member);
    }
    this.guideQuest_.WriteTo(output, ApplyJoinGuildResponse._repeated_guideQuest_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.info_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Info);
    if (this.member_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Member);
    int size = num + this.guideQuest_.CalculateSize(ApplyJoinGuildResponse._repeated_guideQuest_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ApplyJoinGuildResponse other)
  {
    if (other == null)
      return;
    if (other.info_ != null)
    {
      if (this.info_ == null)
        this.Info = new GuildInfo();
      this.Info.MergeFrom(other.Info);
    }
    if (other.member_ != null)
    {
      if (this.member_ == null)
        this.Member = new GuildMember();
      this.Member.MergeFrom(other.Member);
    }
    this.guideQuest_.Add((IEnumerable<ShowQuestData>) other.guideQuest_);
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
          if (this.info_ == null)
            this.Info = new GuildInfo();
          input.ReadMessage((IMessage) this.Info);
          continue;
        case 18:
          if (this.member_ == null)
            this.Member = new GuildMember();
          input.ReadMessage((IMessage) this.Member);
          continue;
        case 26:
          this.guideQuest_.AddEntriesFrom(input, ApplyJoinGuildResponse._repeated_guideQuest_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

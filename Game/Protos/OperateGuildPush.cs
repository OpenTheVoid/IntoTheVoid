// Decompiled with JetBrains decompiler
// Type: Protos.OperateGuildPush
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

public sealed class OperateGuildPush : 
  IMessage<OperateGuildPush>,
  IMessage,
  IEquatable<OperateGuildPush>,
  IDeepCloneable<OperateGuildPush>
{
  private static readonly MessageParser<OperateGuildPush> _parser = new MessageParser<OperateGuildPush>((Func<OperateGuildPush>) (() => new OperateGuildPush()));
  private UnknownFieldSet _unknownFields;
  public const int OpTypeFieldNumber = 1;
  private GuildOperateType opType_;
  public const int GuildInfoFieldNumber = 2;
  private GuildInfo guildInfo_;
  public const int TargetMemberFieldNumber = 3;
  private GuildMember targetMember_;
  public const int GuideQuestFieldNumber = 4;
  private static readonly FieldCodec<ShowQuestData> _repeated_guideQuest_codec = FieldCodec.ForMessage<ShowQuestData>(34U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> guideQuest_ = new RepeatedField<ShowQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<OperateGuildPush> Parser => OperateGuildPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[26];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => OperateGuildPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public OperateGuildPush()
  {
  }

  [DebuggerNonUserCode]
  public OperateGuildPush(OperateGuildPush other)
    : this()
  {
    this.opType_ = other.opType_;
    this.guildInfo_ = other.guildInfo_ != null ? other.guildInfo_.Clone() : (GuildInfo) null;
    this.targetMember_ = other.targetMember_ != null ? other.targetMember_.Clone() : (GuildMember) null;
    this.guideQuest_ = other.guideQuest_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public OperateGuildPush Clone() => new OperateGuildPush(this);

  [DebuggerNonUserCode]
  public GuildOperateType OpType
  {
    get => this.opType_;
    set => this.opType_ = value;
  }

  [DebuggerNonUserCode]
  public GuildInfo GuildInfo
  {
    get => this.guildInfo_;
    set => this.guildInfo_ = value;
  }

  [DebuggerNonUserCode]
  public GuildMember TargetMember
  {
    get => this.targetMember_;
    set => this.targetMember_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> GuideQuest => this.guideQuest_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as OperateGuildPush);

  [DebuggerNonUserCode]
  public bool Equals(OperateGuildPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.OpType == other.OpType && object.Equals((object) this.GuildInfo, (object) other.GuildInfo) && object.Equals((object) this.TargetMember, (object) other.TargetMember) && this.guideQuest_.Equals(other.guideQuest_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.OpType != GuildOperateType.InvalidOp)
      num ^= this.OpType.GetHashCode();
    if (this.guildInfo_ != null)
      num ^= this.GuildInfo.GetHashCode();
    if (this.targetMember_ != null)
      num ^= this.TargetMember.GetHashCode();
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
    if (this.OpType != GuildOperateType.InvalidOp)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.OpType);
    }
    if (this.guildInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.GuildInfo);
    }
    if (this.targetMember_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.TargetMember);
    }
    this.guideQuest_.WriteTo(output, OperateGuildPush._repeated_guideQuest_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.OpType != GuildOperateType.InvalidOp)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.OpType);
    if (this.guildInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.GuildInfo);
    if (this.targetMember_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.TargetMember);
    int size = num + this.guideQuest_.CalculateSize(OperateGuildPush._repeated_guideQuest_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(OperateGuildPush other)
  {
    if (other == null)
      return;
    if (other.OpType != GuildOperateType.InvalidOp)
      this.OpType = other.OpType;
    if (other.guildInfo_ != null)
    {
      if (this.guildInfo_ == null)
        this.GuildInfo = new GuildInfo();
      this.GuildInfo.MergeFrom(other.GuildInfo);
    }
    if (other.targetMember_ != null)
    {
      if (this.targetMember_ == null)
        this.TargetMember = new GuildMember();
      this.TargetMember.MergeFrom(other.TargetMember);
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
        case 8:
          this.OpType = (GuildOperateType) input.ReadEnum();
          continue;
        case 18:
          if (this.guildInfo_ == null)
            this.GuildInfo = new GuildInfo();
          input.ReadMessage((IMessage) this.GuildInfo);
          continue;
        case 26:
          if (this.targetMember_ == null)
            this.TargetMember = new GuildMember();
          input.ReadMessage((IMessage) this.TargetMember);
          continue;
        case 34:
          this.guideQuest_.AddEntriesFrom(input, OperateGuildPush._repeated_guideQuest_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

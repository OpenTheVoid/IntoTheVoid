// Decompiled with JetBrains decompiler
// Type: Protos.BattleQuestRewardRequest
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

public sealed class BattleQuestRewardRequest : 
  IMessage<BattleQuestRewardRequest>,
  IMessage,
  IEquatable<BattleQuestRewardRequest>,
  IDeepCloneable<BattleQuestRewardRequest>
{
  private static readonly MessageParser<BattleQuestRewardRequest> _parser = new MessageParser<BattleQuestRewardRequest>((Func<BattleQuestRewardRequest>) (() => new BattleQuestRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestDataFieldNumber = 1;
  private static readonly FieldCodec<BattleQuestRewardData> _repeated_questData_codec = FieldCodec.ForMessage<BattleQuestRewardData>(10U, BattleQuestRewardData.Parser);
  private readonly RepeatedField<BattleQuestRewardData> questData_ = new RepeatedField<BattleQuestRewardData>();
  public const int StatDataFieldNumber = 2;
  private static readonly FieldCodec<StatActionData> _repeated_statData_codec = FieldCodec.ForMessage<StatActionData>(18U, StatActionData.Parser);
  private readonly RepeatedField<StatActionData> statData_ = new RepeatedField<StatActionData>();
  public const int RoundFieldNumber = 3;
  private int round_;
  public const int SeqIDFieldNumber = 4;
  private int seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<BattleQuestRewardRequest> Parser => BattleQuestRewardRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[24];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattleQuestRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattleQuestRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public BattleQuestRewardRequest(BattleQuestRewardRequest other)
    : this()
  {
    this.questData_ = other.questData_.Clone();
    this.statData_ = other.statData_.Clone();
    this.round_ = other.round_;
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattleQuestRewardRequest Clone() => new BattleQuestRewardRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<BattleQuestRewardData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public RepeatedField<StatActionData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public int Round
  {
    get => this.round_;
    set => this.round_ = value;
  }

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattleQuestRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(BattleQuestRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questData_.Equals(other.questData_) && this.statData_.Equals(other.statData_) && this.Round == other.Round && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.questData_.GetHashCode() ^ this.statData_.GetHashCode();
    if (this.Round != 0)
      hashCode ^= this.Round.GetHashCode();
    if (this.SeqID != 0)
      hashCode ^= this.SeqID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questData_.WriteTo(output, BattleQuestRewardRequest._repeated_questData_codec);
    this.statData_.WriteTo(output, BattleQuestRewardRequest._repeated_statData_codec);
    if (this.Round != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Round);
    }
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.SeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.questData_.CalculateSize(BattleQuestRewardRequest._repeated_questData_codec) + this.statData_.CalculateSize(BattleQuestRewardRequest._repeated_statData_codec);
    if (this.Round != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Round);
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattleQuestRewardRequest other)
  {
    if (other == null)
      return;
    this.questData_.Add((IEnumerable<BattleQuestRewardData>) other.questData_);
    this.statData_.Add((IEnumerable<StatActionData>) other.statData_);
    if (other.Round != 0)
      this.Round = other.Round;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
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
          this.questData_.AddEntriesFrom(input, BattleQuestRewardRequest._repeated_questData_codec);
          continue;
        case 18:
          this.statData_.AddEntriesFrom(input, BattleQuestRewardRequest._repeated_statData_codec);
          continue;
        case 24:
          this.Round = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.SeqID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.BattleQuestRewardData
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

public sealed class BattleQuestRewardData : 
  IMessage<BattleQuestRewardData>,
  IMessage,
  IEquatable<BattleQuestRewardData>,
  IDeepCloneable<BattleQuestRewardData>
{
  private static readonly MessageParser<BattleQuestRewardData> _parser = new MessageParser<BattleQuestRewardData>((Func<BattleQuestRewardData>) (() => new BattleQuestRewardData()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIDFieldNumber = 1;
  private int questID_;
  public const int StateFieldNumber = 2;
  private RewardStateType state_;
  public const int StepDataFieldNumber = 3;
  private static readonly FieldCodec<BattleQuestStepData> _repeated_stepData_codec = FieldCodec.ForMessage<BattleQuestStepData>(26U, BattleQuestStepData.Parser);
  private readonly RepeatedField<BattleQuestStepData> stepData_ = new RepeatedField<BattleQuestStepData>();
  public const int RewardIndexFieldNumber = 4;
  private int rewardIndex_;

  [DebuggerNonUserCode]
  public static MessageParser<BattleQuestRewardData> Parser => BattleQuestRewardData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[25];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattleQuestRewardData.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattleQuestRewardData()
  {
  }

  [DebuggerNonUserCode]
  public BattleQuestRewardData(BattleQuestRewardData other)
    : this()
  {
    this.questID_ = other.questID_;
    this.state_ = other.state_;
    this.stepData_ = other.stepData_.Clone();
    this.rewardIndex_ = other.rewardIndex_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattleQuestRewardData Clone() => new BattleQuestRewardData(this);

  [DebuggerNonUserCode]
  public int QuestID
  {
    get => this.questID_;
    set => this.questID_ = value;
  }

  [DebuggerNonUserCode]
  public RewardStateType State
  {
    get => this.state_;
    set => this.state_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BattleQuestStepData> StepData => this.stepData_;

  [DebuggerNonUserCode]
  public int RewardIndex
  {
    get => this.rewardIndex_;
    set => this.rewardIndex_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattleQuestRewardData);

  [DebuggerNonUserCode]
  public bool Equals(BattleQuestRewardData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestID == other.QuestID && this.State == other.State && this.stepData_.Equals(other.stepData_) && this.RewardIndex == other.RewardIndex && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.QuestID != 0)
    {
      int num3 = num1;
      num2 = this.QuestID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.State != RewardStateType.QuestStateInvalid)
      num1 ^= this.State.GetHashCode();
    int hashCode1 = num1 ^ this.stepData_.GetHashCode();
    if (this.RewardIndex != 0)
    {
      int num4 = hashCode1;
      num2 = this.RewardIndex;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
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
    if (this.QuestID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.QuestID);
    }
    if (this.State != RewardStateType.QuestStateInvalid)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.State);
    }
    this.stepData_.WriteTo(output, BattleQuestRewardData._repeated_stepData_codec);
    if (this.RewardIndex != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.RewardIndex);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.QuestID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.QuestID);
    if (this.State != RewardStateType.QuestStateInvalid)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.State);
    int size = num + this.stepData_.CalculateSize(BattleQuestRewardData._repeated_stepData_codec);
    if (this.RewardIndex != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardIndex);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattleQuestRewardData other)
  {
    if (other == null)
      return;
    if (other.QuestID != 0)
      this.QuestID = other.QuestID;
    if (other.State != RewardStateType.QuestStateInvalid)
      this.State = other.State;
    this.stepData_.Add((IEnumerable<BattleQuestStepData>) other.stepData_);
    if (other.RewardIndex != 0)
      this.RewardIndex = other.RewardIndex;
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
          this.QuestID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.State = (RewardStateType) input.ReadEnum();
          continue;
        case 26:
          this.stepData_.AddEntriesFrom(input, BattleQuestRewardData._repeated_stepData_codec);
          continue;
        case 32 /*0x20*/:
          this.RewardIndex = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

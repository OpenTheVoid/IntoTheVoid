// Decompiled with JetBrains decompiler
// Type: Protos.BattleQuestStepData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BattleQuestStepData : 
  IMessage<BattleQuestStepData>,
  IMessage,
  IEquatable<BattleQuestStepData>,
  IDeepCloneable<BattleQuestStepData>
{
  private static readonly MessageParser<BattleQuestStepData> _parser = new MessageParser<BattleQuestStepData>((Func<BattleQuestStepData>) (() => new BattleQuestStepData()));
  private UnknownFieldSet _unknownFields;
  public const int StepIDFieldNumber = 1;
  private int stepID_;
  public const int StateFieldNumber = 2;
  private RewardStateType state_;

  [DebuggerNonUserCode]
  public static MessageParser<BattleQuestStepData> Parser => BattleQuestStepData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[26];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattleQuestStepData.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattleQuestStepData()
  {
  }

  [DebuggerNonUserCode]
  public BattleQuestStepData(BattleQuestStepData other)
    : this()
  {
    this.stepID_ = other.stepID_;
    this.state_ = other.state_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattleQuestStepData Clone() => new BattleQuestStepData(this);

  [DebuggerNonUserCode]
  public int StepID
  {
    get => this.stepID_;
    set => this.stepID_ = value;
  }

  [DebuggerNonUserCode]
  public RewardStateType State
  {
    get => this.state_;
    set => this.state_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattleQuestStepData);

  [DebuggerNonUserCode]
  public bool Equals(BattleQuestStepData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.StepID == other.StepID && this.State == other.State && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.StepID != 0)
      hashCode ^= this.StepID.GetHashCode();
    if (this.State != RewardStateType.QuestStateInvalid)
      hashCode ^= this.State.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.StepID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.StepID);
    }
    if (this.State != RewardStateType.QuestStateInvalid)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.State);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.StepID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StepID);
    if (this.State != RewardStateType.QuestStateInvalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.State);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattleQuestStepData other)
  {
    if (other == null)
      return;
    if (other.StepID != 0)
      this.StepID = other.StepID;
    if (other.State != RewardStateType.QuestStateInvalid)
      this.State = other.State;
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
          this.StepID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.State = (RewardStateType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

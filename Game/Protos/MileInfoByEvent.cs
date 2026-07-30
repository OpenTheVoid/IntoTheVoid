// Decompiled with JetBrains decompiler
// Type: Protos.MileInfoByEvent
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

public sealed class MileInfoByEvent : 
  IMessage<MileInfoByEvent>,
  IMessage,
  IEquatable<MileInfoByEvent>,
  IDeepCloneable<MileInfoByEvent>
{
  private static readonly MessageParser<MileInfoByEvent> _parser = new MessageParser<MileInfoByEvent>((Func<MileInfoByEvent>) (() => new MileInfoByEvent()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int MilestoneInfosFieldNumber = 2;
  private static readonly FieldCodec<SingleMilestoneInfo> _repeated_milestoneInfos_codec = FieldCodec.ForMessage<SingleMilestoneInfo>(18U, SingleMilestoneInfo.Parser);
  private readonly RepeatedField<SingleMilestoneInfo> milestoneInfos_ = new RepeatedField<SingleMilestoneInfo>();
  public const int MyChooseMileTypeFieldNumber = 3;
  private int myChooseMileType_;
  public const int PickJoinRewardFieldNumber = 4;
  private bool pickJoinReward_;

  [DebuggerNonUserCode]
  public static MessageParser<MileInfoByEvent> Parser => MileInfoByEvent._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[60];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MileInfoByEvent.Descriptor;
  }

  [DebuggerNonUserCode]
  public MileInfoByEvent()
  {
  }

  [DebuggerNonUserCode]
  public MileInfoByEvent(MileInfoByEvent other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.milestoneInfos_ = other.milestoneInfos_.Clone();
    this.myChooseMileType_ = other.myChooseMileType_;
    this.pickJoinReward_ = other.pickJoinReward_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MileInfoByEvent Clone() => new MileInfoByEvent(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<SingleMilestoneInfo> MilestoneInfos => this.milestoneInfos_;

  [DebuggerNonUserCode]
  public int MyChooseMileType
  {
    get => this.myChooseMileType_;
    set => this.myChooseMileType_ = value;
  }

  [DebuggerNonUserCode]
  public bool PickJoinReward
  {
    get => this.pickJoinReward_;
    set => this.pickJoinReward_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MileInfoByEvent);

  [DebuggerNonUserCode]
  public bool Equals(MileInfoByEvent other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.milestoneInfos_.Equals(other.milestoneInfos_) && this.MyChooseMileType == other.MyChooseMileType && this.PickJoinReward == other.PickJoinReward && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.EventID != 0)
    {
      int num3 = num1;
      num2 = this.EventID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.milestoneInfos_.GetHashCode();
    if (this.MyChooseMileType != 0)
    {
      int num4 = hashCode1;
      num2 = this.MyChooseMileType;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.PickJoinReward)
      hashCode1 ^= this.PickJoinReward.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    this.milestoneInfos_.WriteTo(output, MileInfoByEvent._repeated_milestoneInfos_codec);
    if (this.MyChooseMileType != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.MyChooseMileType);
    }
    if (this.PickJoinReward)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.PickJoinReward);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.EventID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    int size = num + this.milestoneInfos_.CalculateSize(MileInfoByEvent._repeated_milestoneInfos_codec);
    if (this.MyChooseMileType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MyChooseMileType);
    if (this.PickJoinReward)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MileInfoByEvent other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    this.milestoneInfos_.Add((IEnumerable<SingleMilestoneInfo>) other.milestoneInfos_);
    if (other.MyChooseMileType != 0)
      this.MyChooseMileType = other.MyChooseMileType;
    if (other.PickJoinReward)
      this.PickJoinReward = other.PickJoinReward;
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
          this.EventID = input.ReadInt32();
          continue;
        case 18:
          this.milestoneInfos_.AddEntriesFrom(input, MileInfoByEvent._repeated_milestoneInfos_codec);
          continue;
        case 24:
          this.MyChooseMileType = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.PickJoinReward = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

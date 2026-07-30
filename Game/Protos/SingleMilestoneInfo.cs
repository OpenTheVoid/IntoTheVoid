// Decompiled with JetBrains decompiler
// Type: Protos.SingleMilestoneInfo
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

public sealed class SingleMilestoneInfo : 
  IMessage<SingleMilestoneInfo>,
  IMessage,
  IEquatable<SingleMilestoneInfo>,
  IDeepCloneable<SingleMilestoneInfo>
{
  private static readonly MessageParser<SingleMilestoneInfo> _parser = new MessageParser<SingleMilestoneInfo>((Func<SingleMilestoneInfo>) (() => new SingleMilestoneInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ProgressFieldNumber = 1;
  private int progress_;
  public const int ReceivedRewardFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_receivedReward_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> receivedReward_ = new RepeatedField<int>();
  public const int MileTypeFieldNumber = 3;
  private int mileType_;
  public const int SelfJoinFieldNumber = 4;
  private int selfJoin_;

  [DebuggerNonUserCode]
  public static MessageParser<SingleMilestoneInfo> Parser => SingleMilestoneInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[206];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SingleMilestoneInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SingleMilestoneInfo()
  {
  }

  [DebuggerNonUserCode]
  public SingleMilestoneInfo(SingleMilestoneInfo other)
    : this()
  {
    this.progress_ = other.progress_;
    this.receivedReward_ = other.receivedReward_.Clone();
    this.mileType_ = other.mileType_;
    this.selfJoin_ = other.selfJoin_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SingleMilestoneInfo Clone() => new SingleMilestoneInfo(this);

  [DebuggerNonUserCode]
  public int Progress
  {
    get => this.progress_;
    set => this.progress_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> ReceivedReward => this.receivedReward_;

  [DebuggerNonUserCode]
  public int MileType
  {
    get => this.mileType_;
    set => this.mileType_ = value;
  }

  [DebuggerNonUserCode]
  public int SelfJoin
  {
    get => this.selfJoin_;
    set => this.selfJoin_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SingleMilestoneInfo);

  [DebuggerNonUserCode]
  public bool Equals(SingleMilestoneInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Progress == other.Progress && this.receivedReward_.Equals(other.receivedReward_) && this.MileType == other.MileType && this.SelfJoin == other.SelfJoin && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.Progress != 0)
    {
      int num3 = num1;
      num2 = this.Progress;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.receivedReward_.GetHashCode();
    if (this.MileType != 0)
    {
      int num4 = hashCode1;
      num2 = this.MileType;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.SelfJoin != 0)
    {
      int num5 = hashCode1;
      num2 = this.SelfJoin;
      int hashCode3 = num2.GetHashCode();
      hashCode1 = num5 ^ hashCode3;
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
    if (this.Progress != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Progress);
    }
    this.receivedReward_.WriteTo(output, SingleMilestoneInfo._repeated_receivedReward_codec);
    if (this.MileType != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.MileType);
    }
    if (this.SelfJoin != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.SelfJoin);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Progress != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Progress);
    int size = num + this.receivedReward_.CalculateSize(SingleMilestoneInfo._repeated_receivedReward_codec);
    if (this.MileType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MileType);
    if (this.SelfJoin != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SelfJoin);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SingleMilestoneInfo other)
  {
    if (other == null)
      return;
    if (other.Progress != 0)
      this.Progress = other.Progress;
    this.receivedReward_.Add((IEnumerable<int>) other.receivedReward_);
    if (other.MileType != 0)
      this.MileType = other.MileType;
    if (other.SelfJoin != 0)
      this.SelfJoin = other.SelfJoin;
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
          this.Progress = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.receivedReward_.AddEntriesFrom(input, SingleMilestoneInfo._repeated_receivedReward_codec);
          continue;
        case 24:
          this.MileType = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.SelfJoin = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

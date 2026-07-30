// Decompiled with JetBrains decompiler
// Type: Protos.LineStepData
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

public sealed class LineStepData : 
  IMessage<LineStepData>,
  IMessage,
  IEquatable<LineStepData>,
  IDeepCloneable<LineStepData>
{
  private static readonly MessageParser<LineStepData> _parser = new MessageParser<LineStepData>((Func<LineStepData>) (() => new LineStepData()));
  private UnknownFieldSet _unknownFields;
  public const int LineIDFieldNumber = 1;
  private int lineID_;
  public const int RefreshTimeStampFieldNumber = 2;
  private long refreshTimeStamp_;
  public const int StateFieldNumber = 3;
  private RewardStateType state_;
  public const int StepDataFieldNumber = 4;
  private static readonly FieldCodec<Protos.StepData> _repeated_stepData_codec = FieldCodec.ForMessage<Protos.StepData>(34U, Protos.StepData.Parser);
  private readonly RepeatedField<Protos.StepData> stepData_ = new RepeatedField<Protos.StepData>();
  public const int CompletionTimesFieldNumber = 5;
  private int completionTimes_;

  [DebuggerNonUserCode]
  public static MessageParser<LineStepData> Parser => LineStepData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[54];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LineStepData.Descriptor;
  }

  [DebuggerNonUserCode]
  public LineStepData()
  {
  }

  [DebuggerNonUserCode]
  public LineStepData(LineStepData other)
    : this()
  {
    this.lineID_ = other.lineID_;
    this.refreshTimeStamp_ = other.refreshTimeStamp_;
    this.state_ = other.state_;
    this.stepData_ = other.stepData_.Clone();
    this.completionTimes_ = other.completionTimes_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LineStepData Clone() => new LineStepData(this);

  [DebuggerNonUserCode]
  public int LineID
  {
    get => this.lineID_;
    set => this.lineID_ = value;
  }

  [DebuggerNonUserCode]
  public long RefreshTimeStamp
  {
    get => this.refreshTimeStamp_;
    set => this.refreshTimeStamp_ = value;
  }

  [DebuggerNonUserCode]
  public RewardStateType State
  {
    get => this.state_;
    set => this.state_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<Protos.StepData> StepData => this.stepData_;

  [DebuggerNonUserCode]
  public int CompletionTimes
  {
    get => this.completionTimes_;
    set => this.completionTimes_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LineStepData);

  [DebuggerNonUserCode]
  public bool Equals(LineStepData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LineID == other.LineID && this.RefreshTimeStamp == other.RefreshTimeStamp && this.State == other.State && this.stepData_.Equals(other.stepData_) && this.CompletionTimes == other.CompletionTimes && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.LineID != 0)
    {
      int num3 = num1;
      num2 = this.LineID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.RefreshTimeStamp != 0L)
      num1 ^= this.RefreshTimeStamp.GetHashCode();
    if (this.State != RewardStateType.QuestStateInvalid)
      num1 ^= this.State.GetHashCode();
    int hashCode1 = num1 ^ this.stepData_.GetHashCode();
    if (this.CompletionTimes != 0)
    {
      int num4 = hashCode1;
      num2 = this.CompletionTimes;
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
    if (this.LineID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.LineID);
    }
    if (this.RefreshTimeStamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.RefreshTimeStamp);
    }
    if (this.State != RewardStateType.QuestStateInvalid)
    {
      output.WriteRawTag((byte) 24);
      output.WriteEnum((int) this.State);
    }
    this.stepData_.WriteTo(output, LineStepData._repeated_stepData_codec);
    if (this.CompletionTimes != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.CompletionTimes);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.LineID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.LineID);
    if (this.RefreshTimeStamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTimeStamp);
    if (this.State != RewardStateType.QuestStateInvalid)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.State);
    int size = num + this.stepData_.CalculateSize(LineStepData._repeated_stepData_codec);
    if (this.CompletionTimes != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CompletionTimes);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LineStepData other)
  {
    if (other == null)
      return;
    if (other.LineID != 0)
      this.LineID = other.LineID;
    if (other.RefreshTimeStamp != 0L)
      this.RefreshTimeStamp = other.RefreshTimeStamp;
    if (other.State != RewardStateType.QuestStateInvalid)
      this.State = other.State;
    this.stepData_.Add((IEnumerable<Protos.StepData>) other.stepData_);
    if (other.CompletionTimes != 0)
      this.CompletionTimes = other.CompletionTimes;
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
          this.LineID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RefreshTimeStamp = input.ReadInt64();
          continue;
        case 24:
          this.State = (RewardStateType) input.ReadEnum();
          continue;
        case 34:
          this.stepData_.AddEntriesFrom(input, LineStepData._repeated_stepData_codec);
          continue;
        case 40:
          this.CompletionTimes = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

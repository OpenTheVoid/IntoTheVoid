// Decompiled with JetBrains decompiler
// Type: Protos.QuestWithSteps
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

public sealed class QuestWithSteps : 
  IMessage<QuestWithSteps>,
  IMessage,
  IEquatable<QuestWithSteps>,
  IDeepCloneable<QuestWithSteps>
{
  private static readonly MessageParser<QuestWithSteps> _parser = new MessageParser<QuestWithSteps>((Func<QuestWithSteps>) (() => new QuestWithSteps()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIDFieldNumber = 1;
  private int questID_;
  public const int StepDataFieldNumber = 2;
  private static readonly FieldCodec<Protos.StepData> _repeated_stepData_codec = FieldCodec.ForMessage<Protos.StepData>(18U, Protos.StepData.Parser);
  private readonly RepeatedField<Protos.StepData> stepData_ = new RepeatedField<Protos.StepData>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestWithSteps> Parser => QuestWithSteps._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[59];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestWithSteps.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestWithSteps()
  {
  }

  [DebuggerNonUserCode]
  public QuestWithSteps(QuestWithSteps other)
    : this()
  {
    this.questID_ = other.questID_;
    this.stepData_ = other.stepData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestWithSteps Clone() => new QuestWithSteps(this);

  [DebuggerNonUserCode]
  public int QuestID
  {
    get => this.questID_;
    set => this.questID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<Protos.StepData> StepData => this.stepData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestWithSteps);

  [DebuggerNonUserCode]
  public bool Equals(QuestWithSteps other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestID == other.QuestID && this.stepData_.Equals(other.stepData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.QuestID != 0)
      num ^= this.QuestID.GetHashCode();
    int hashCode = num ^ this.stepData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    this.stepData_.WriteTo(output, QuestWithSteps._repeated_stepData_codec);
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
    int size = num + this.stepData_.CalculateSize(QuestWithSteps._repeated_stepData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestWithSteps other)
  {
    if (other == null)
      return;
    if (other.QuestID != 0)
      this.QuestID = other.QuestID;
    this.stepData_.Add((IEnumerable<Protos.StepData>) other.stepData_);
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
        case 18:
          this.stepData_.AddEntriesFrom(input, QuestWithSteps._repeated_stepData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

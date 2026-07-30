// Decompiled with JetBrains decompiler
// Type: Protos.QuestPoolWithSteps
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

public sealed class QuestPoolWithSteps : 
  IMessage<QuestPoolWithSteps>,
  IMessage,
  IEquatable<QuestPoolWithSteps>,
  IDeepCloneable<QuestPoolWithSteps>
{
  private static readonly MessageParser<QuestPoolWithSteps> _parser = new MessageParser<QuestPoolWithSteps>((Func<QuestPoolWithSteps>) (() => new QuestPoolWithSteps()));
  private UnknownFieldSet _unknownFields;
  public const int QuestPoolIDFieldNumber = 1;
  private int questPoolID_;
  public const int QuestStepDataFieldNumber = 2;
  private static readonly FieldCodec<QuestWithSteps> _repeated_questStepData_codec = FieldCodec.ForMessage<QuestWithSteps>(18U, QuestWithSteps.Parser);
  private readonly RepeatedField<QuestWithSteps> questStepData_ = new RepeatedField<QuestWithSteps>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestPoolWithSteps> Parser => QuestPoolWithSteps._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[60];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestPoolWithSteps.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestPoolWithSteps()
  {
  }

  [DebuggerNonUserCode]
  public QuestPoolWithSteps(QuestPoolWithSteps other)
    : this()
  {
    this.questPoolID_ = other.questPoolID_;
    this.questStepData_ = other.questStepData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestPoolWithSteps Clone() => new QuestPoolWithSteps(this);

  [DebuggerNonUserCode]
  public int QuestPoolID
  {
    get => this.questPoolID_;
    set => this.questPoolID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<QuestWithSteps> QuestStepData => this.questStepData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestPoolWithSteps);

  [DebuggerNonUserCode]
  public bool Equals(QuestPoolWithSteps other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestPoolID == other.QuestPoolID && this.questStepData_.Equals(other.questStepData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.QuestPoolID != 0)
      num ^= this.QuestPoolID.GetHashCode();
    int hashCode = num ^ this.questStepData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.QuestPoolID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.QuestPoolID);
    }
    this.questStepData_.WriteTo(output, QuestPoolWithSteps._repeated_questStepData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.QuestPoolID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.QuestPoolID);
    int size = num + this.questStepData_.CalculateSize(QuestPoolWithSteps._repeated_questStepData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestPoolWithSteps other)
  {
    if (other == null)
      return;
    if (other.QuestPoolID != 0)
      this.QuestPoolID = other.QuestPoolID;
    this.questStepData_.Add((IEnumerable<QuestWithSteps>) other.questStepData_);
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
          this.QuestPoolID = input.ReadInt32();
          continue;
        case 18:
          this.questStepData_.AddEntriesFrom(input, QuestPoolWithSteps._repeated_questStepData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

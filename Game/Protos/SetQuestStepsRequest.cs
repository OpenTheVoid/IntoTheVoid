// Decompiled with JetBrains decompiler
// Type: Protos.SetQuestStepsRequest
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

public sealed class SetQuestStepsRequest : 
  IMessage<SetQuestStepsRequest>,
  IMessage,
  IEquatable<SetQuestStepsRequest>,
  IDeepCloneable<SetQuestStepsRequest>
{
  private static readonly MessageParser<SetQuestStepsRequest> _parser = new MessageParser<SetQuestStepsRequest>((Func<SetQuestStepsRequest>) (() => new SetQuestStepsRequest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestPoolStepDataFieldNumber = 1;
  private static readonly FieldCodec<QuestPoolWithSteps> _repeated_questPoolStepData_codec = FieldCodec.ForMessage<QuestPoolWithSteps>(10U, QuestPoolWithSteps.Parser);
  private readonly RepeatedField<QuestPoolWithSteps> questPoolStepData_ = new RepeatedField<QuestPoolWithSteps>();

  [DebuggerNonUserCode]
  public static MessageParser<SetQuestStepsRequest> Parser => SetQuestStepsRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetQuestStepsRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetQuestStepsRequest()
  {
  }

  [DebuggerNonUserCode]
  public SetQuestStepsRequest(SetQuestStepsRequest other)
    : this()
  {
    this.questPoolStepData_ = other.questPoolStepData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetQuestStepsRequest Clone() => new SetQuestStepsRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<QuestPoolWithSteps> QuestPoolStepData => this.questPoolStepData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetQuestStepsRequest);

  [DebuggerNonUserCode]
  public bool Equals(SetQuestStepsRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questPoolStepData_.Equals(other.questPoolStepData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.questPoolStepData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questPoolStepData_.WriteTo(output, SetQuestStepsRequest._repeated_questPoolStepData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.questPoolStepData_.CalculateSize(SetQuestStepsRequest._repeated_questPoolStepData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetQuestStepsRequest other)
  {
    if (other == null)
      return;
    this.questPoolStepData_.Add((IEnumerable<QuestPoolWithSteps>) other.questPoolStepData_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.questPoolStepData_.AddEntriesFrom(input, SetQuestStepsRequest._repeated_questPoolStepData_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.QuestionnaireSubmitRequest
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

public sealed class QuestionnaireSubmitRequest : 
  IMessage<QuestionnaireSubmitRequest>,
  IMessage,
  IEquatable<QuestionnaireSubmitRequest>,
  IDeepCloneable<QuestionnaireSubmitRequest>
{
  private static readonly MessageParser<QuestionnaireSubmitRequest> _parser = new MessageParser<QuestionnaireSubmitRequest>((Func<QuestionnaireSubmitRequest>) (() => new QuestionnaireSubmitRequest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestionnaireIDFieldNumber = 1;
  private int questionnaireID_;
  public const int QuestionsFieldNumber = 2;
  private static readonly FieldCodec<Question> _repeated_questions_codec = FieldCodec.ForMessage<Question>(18U, Question.Parser);
  private readonly RepeatedField<Question> questions_ = new RepeatedField<Question>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestionnaireSubmitRequest> Parser
  {
    get => QuestionnaireSubmitRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestionnaireReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestionnaireSubmitRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestionnaireSubmitRequest()
  {
  }

  [DebuggerNonUserCode]
  public QuestionnaireSubmitRequest(QuestionnaireSubmitRequest other)
    : this()
  {
    this.questionnaireID_ = other.questionnaireID_;
    this.questions_ = other.questions_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestionnaireSubmitRequest Clone() => new QuestionnaireSubmitRequest(this);

  [DebuggerNonUserCode]
  public int QuestionnaireID
  {
    get => this.questionnaireID_;
    set => this.questionnaireID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<Question> Questions => this.questions_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestionnaireSubmitRequest);

  [DebuggerNonUserCode]
  public bool Equals(QuestionnaireSubmitRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestionnaireID == other.QuestionnaireID && this.questions_.Equals(other.questions_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.QuestionnaireID != 0)
      num ^= this.QuestionnaireID.GetHashCode();
    int hashCode = num ^ this.questions_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.QuestionnaireID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.QuestionnaireID);
    }
    this.questions_.WriteTo(output, QuestionnaireSubmitRequest._repeated_questions_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.QuestionnaireID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.QuestionnaireID);
    int size = num + this.questions_.CalculateSize(QuestionnaireSubmitRequest._repeated_questions_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestionnaireSubmitRequest other)
  {
    if (other == null)
      return;
    if (other.QuestionnaireID != 0)
      this.QuestionnaireID = other.QuestionnaireID;
    this.questions_.Add((IEnumerable<Question>) other.questions_);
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
          this.QuestionnaireID = input.ReadInt32();
          continue;
        case 18:
          this.questions_.AddEntriesFrom(input, QuestionnaireSubmitRequest._repeated_questions_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

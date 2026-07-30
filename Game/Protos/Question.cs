// Decompiled with JetBrains decompiler
// Type: Protos.Question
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

public sealed class Question : 
  IMessage<Question>,
  IMessage,
  IEquatable<Question>,
  IDeepCloneable<Question>
{
  private static readonly MessageParser<Question> _parser = new MessageParser<Question>((Func<Question>) (() => new Question()));
  private UnknownFieldSet _unknownFields;
  public const int QuestionIDFieldNumber = 1;
  private int questionID_;
  public const int SingleAnswerFieldNumber = 2;
  private int singleAnswer_;
  public const int MultiAnswersFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_multiAnswers_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> multiAnswers_ = new RepeatedField<int>();
  public const int InputAnswerFieldNumber = 4;
  private string inputAnswer_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<Question> Parser => Question._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestionnaireReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => Question.Descriptor;
  }

  [DebuggerNonUserCode]
  public Question()
  {
  }

  [DebuggerNonUserCode]
  public Question(Question other)
    : this()
  {
    this.questionID_ = other.questionID_;
    this.singleAnswer_ = other.singleAnswer_;
    this.multiAnswers_ = other.multiAnswers_.Clone();
    this.inputAnswer_ = other.inputAnswer_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public Question Clone() => new Question(this);

  [DebuggerNonUserCode]
  public int QuestionID
  {
    get => this.questionID_;
    set => this.questionID_ = value;
  }

  [DebuggerNonUserCode]
  public int SingleAnswer
  {
    get => this.singleAnswer_;
    set => this.singleAnswer_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> MultiAnswers => this.multiAnswers_;

  [DebuggerNonUserCode]
  public string InputAnswer
  {
    get => this.inputAnswer_;
    set => this.inputAnswer_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as Question);

  [DebuggerNonUserCode]
  public bool Equals(Question other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestionID == other.QuestionID && this.SingleAnswer == other.SingleAnswer && this.multiAnswers_.Equals(other.multiAnswers_) && !(this.InputAnswer != other.InputAnswer) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.QuestionID != 0)
    {
      int num3 = num1;
      num2 = this.QuestionID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.SingleAnswer != 0)
    {
      int num4 = num1;
      num2 = this.SingleAnswer;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.multiAnswers_.GetHashCode();
    if (this.InputAnswer.Length != 0)
      hashCode1 ^= this.InputAnswer.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.QuestionID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.QuestionID);
    }
    if (this.SingleAnswer != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SingleAnswer);
    }
    this.multiAnswers_.WriteTo(output, Question._repeated_multiAnswers_codec);
    if (this.InputAnswer.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.InputAnswer);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.QuestionID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.QuestionID);
    if (this.SingleAnswer != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SingleAnswer);
    int size = num + this.multiAnswers_.CalculateSize(Question._repeated_multiAnswers_codec);
    if (this.InputAnswer.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.InputAnswer);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(Question other)
  {
    if (other == null)
      return;
    if (other.QuestionID != 0)
      this.QuestionID = other.QuestionID;
    if (other.SingleAnswer != 0)
      this.SingleAnswer = other.SingleAnswer;
    this.multiAnswers_.Add((IEnumerable<int>) other.multiAnswers_);
    if (other.InputAnswer.Length != 0)
      this.InputAnswer = other.InputAnswer;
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
          this.QuestionID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SingleAnswer = input.ReadInt32();
          continue;
        case 24:
        case 26:
          this.multiAnswers_.AddEntriesFrom(input, Question._repeated_multiAnswers_codec);
          continue;
        case 34:
          this.InputAnswer = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

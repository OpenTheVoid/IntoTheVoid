// Decompiled with JetBrains decompiler
// Type: Protos.QuestionnaireGetCompletedResponse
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

public sealed class QuestionnaireGetCompletedResponse : 
  IMessage<QuestionnaireGetCompletedResponse>,
  IMessage,
  IEquatable<QuestionnaireGetCompletedResponse>,
  IDeepCloneable<QuestionnaireGetCompletedResponse>
{
  private static readonly MessageParser<QuestionnaireGetCompletedResponse> _parser = new MessageParser<QuestionnaireGetCompletedResponse>((Func<QuestionnaireGetCompletedResponse>) (() => new QuestionnaireGetCompletedResponse()));
  private UnknownFieldSet _unknownFields;
  public const int QuestionnaireIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_questionnaireIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> questionnaireIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestionnaireGetCompletedResponse> Parser
  {
    get => QuestionnaireGetCompletedResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestionnaireReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestionnaireGetCompletedResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestionnaireGetCompletedResponse()
  {
  }

  [DebuggerNonUserCode]
  public QuestionnaireGetCompletedResponse(QuestionnaireGetCompletedResponse other)
    : this()
  {
    this.questionnaireIDs_ = other.questionnaireIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestionnaireGetCompletedResponse Clone() => new QuestionnaireGetCompletedResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> QuestionnaireIDs => this.questionnaireIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as QuestionnaireGetCompletedResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(QuestionnaireGetCompletedResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questionnaireIDs_.Equals(other.questionnaireIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.questionnaireIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questionnaireIDs_.WriteTo(output, QuestionnaireGetCompletedResponse._repeated_questionnaireIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.questionnaireIDs_.CalculateSize(QuestionnaireGetCompletedResponse._repeated_questionnaireIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestionnaireGetCompletedResponse other)
  {
    if (other == null)
      return;
    this.questionnaireIDs_.Add((IEnumerable<int>) other.questionnaireIDs_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.questionnaireIDs_.AddEntriesFrom(input, QuestionnaireGetCompletedResponse._repeated_questionnaireIDs_codec);
    }
  }
}

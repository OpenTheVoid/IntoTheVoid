// Decompiled with JetBrains decompiler
// Type: Protos.ReceiveQuestRewardRequest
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

public sealed class ReceiveQuestRewardRequest : 
  IMessage<ReceiveQuestRewardRequest>,
  IMessage,
  IEquatable<ReceiveQuestRewardRequest>,
  IDeepCloneable<ReceiveQuestRewardRequest>
{
  private static readonly MessageParser<ReceiveQuestRewardRequest> _parser = new MessageParser<ReceiveQuestRewardRequest>((Func<ReceiveQuestRewardRequest>) (() => new ReceiveQuestRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestPackDataFieldNumber = 1;
  private static readonly FieldCodec<Protos.QuestPackData> _repeated_questPackData_codec = FieldCodec.ForMessage<Protos.QuestPackData>(10U, Protos.QuestPackData.Parser);
  private readonly RepeatedField<Protos.QuestPackData> questPackData_ = new RepeatedField<Protos.QuestPackData>();

  [DebuggerNonUserCode]
  public static MessageParser<ReceiveQuestRewardRequest> Parser
  {
    get => ReceiveQuestRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[21];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReceiveQuestRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReceiveQuestRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public ReceiveQuestRewardRequest(ReceiveQuestRewardRequest other)
    : this()
  {
    this.questPackData_ = other.questPackData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReceiveQuestRewardRequest Clone() => new ReceiveQuestRewardRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.QuestPackData> QuestPackData => this.questPackData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReceiveQuestRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(ReceiveQuestRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questPackData_.Equals(other.questPackData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.questPackData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questPackData_.WriteTo(output, ReceiveQuestRewardRequest._repeated_questPackData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.questPackData_.CalculateSize(ReceiveQuestRewardRequest._repeated_questPackData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReceiveQuestRewardRequest other)
  {
    if (other == null)
      return;
    this.questPackData_.Add((IEnumerable<Protos.QuestPackData>) other.questPackData_);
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
        this.questPackData_.AddEntriesFrom(input, ReceiveQuestRewardRequest._repeated_questPackData_codec);
    }
  }
}

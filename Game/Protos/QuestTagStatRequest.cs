// Decompiled with JetBrains decompiler
// Type: Protos.QuestTagStatRequest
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

public sealed class QuestTagStatRequest : 
  IMessage<QuestTagStatRequest>,
  IMessage,
  IEquatable<QuestTagStatRequest>,
  IDeepCloneable<QuestTagStatRequest>
{
  private static readonly MessageParser<QuestTagStatRequest> _parser = new MessageParser<QuestTagStatRequest>((Func<QuestTagStatRequest>) (() => new QuestTagStatRequest()));
  private UnknownFieldSet _unknownFields;
  public const int StatDataFieldNumber = 1;
  private static readonly FieldCodec<StatActionData> _repeated_statData_codec = FieldCodec.ForMessage<StatActionData>(10U, StatActionData.Parser);
  private readonly RepeatedField<StatActionData> statData_ = new RepeatedField<StatActionData>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestTagStatRequest> Parser => QuestTagStatRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestTagStatRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestTagStatRequest()
  {
  }

  [DebuggerNonUserCode]
  public QuestTagStatRequest(QuestTagStatRequest other)
    : this()
  {
    this.statData_ = other.statData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestTagStatRequest Clone() => new QuestTagStatRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<StatActionData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestTagStatRequest);

  [DebuggerNonUserCode]
  public bool Equals(QuestTagStatRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.statData_.Equals(other.statData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.statData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.statData_.WriteTo(output, QuestTagStatRequest._repeated_statData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.statData_.CalculateSize(QuestTagStatRequest._repeated_statData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestTagStatRequest other)
  {
    if (other == null)
      return;
    this.statData_.Add((IEnumerable<StatActionData>) other.statData_);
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
        this.statData_.AddEntriesFrom(input, QuestTagStatRequest._repeated_statData_codec);
    }
  }
}

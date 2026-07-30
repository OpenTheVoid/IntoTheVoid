// Decompiled with JetBrains decompiler
// Type: Protos.QuestTagStatResponse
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

public sealed class QuestTagStatResponse : 
  IMessage<QuestTagStatResponse>,
  IMessage,
  IEquatable<QuestTagStatResponse>,
  IDeepCloneable<QuestTagStatResponse>
{
  private static readonly MessageParser<QuestTagStatResponse> _parser = new MessageParser<QuestTagStatResponse>((Func<QuestTagStatResponse>) (() => new QuestTagStatResponse()));
  private UnknownFieldSet _unknownFields;
  public const int StatDataFieldNumber = 1;
  private static readonly FieldCodec<Protos.StatData> _repeated_statData_codec = FieldCodec.ForMessage<Protos.StatData>(10U, Protos.StatData.Parser);
  private readonly RepeatedField<Protos.StatData> statData_ = new RepeatedField<Protos.StatData>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestTagStatResponse> Parser => QuestTagStatResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestTagStatResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestTagStatResponse()
  {
  }

  [DebuggerNonUserCode]
  public QuestTagStatResponse(QuestTagStatResponse other)
    : this()
  {
    this.statData_ = other.statData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestTagStatResponse Clone() => new QuestTagStatResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.StatData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestTagStatResponse);

  [DebuggerNonUserCode]
  public bool Equals(QuestTagStatResponse other)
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
    this.statData_.WriteTo(output, QuestTagStatResponse._repeated_statData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.statData_.CalculateSize(QuestTagStatResponse._repeated_statData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestTagStatResponse other)
  {
    if (other == null)
      return;
    this.statData_.Add((IEnumerable<Protos.StatData>) other.statData_);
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
        this.statData_.AddEntriesFrom(input, QuestTagStatResponse._repeated_statData_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.QuestRewardRequest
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

public sealed class QuestRewardRequest : 
  IMessage<QuestRewardRequest>,
  IMessage,
  IEquatable<QuestRewardRequest>,
  IDeepCloneable<QuestRewardRequest>
{
  private static readonly MessageParser<QuestRewardRequest> _parser = new MessageParser<QuestRewardRequest>((Func<QuestRewardRequest>) (() => new QuestRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestDataFieldNumber = 1;
  private static readonly FieldCodec<QuestRewardData> _repeated_questData_codec = FieldCodec.ForMessage<QuestRewardData>(10U, QuestRewardData.Parser);
  private readonly RepeatedField<QuestRewardData> questData_ = new RepeatedField<QuestRewardData>();
  public const int StatDataFieldNumber = 2;
  private static readonly FieldCodec<StatActionData> _repeated_statData_codec = FieldCodec.ForMessage<StatActionData>(18U, StatActionData.Parser);
  private readonly RepeatedField<StatActionData> statData_ = new RepeatedField<StatActionData>();
  public const int SeqIDFieldNumber = 3;
  private int seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<QuestRewardRequest> Parser => QuestRewardRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => QuestReflection.Descriptor.MessageTypes[16 /*0x10*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public QuestRewardRequest(QuestRewardRequest other)
    : this()
  {
    this.questData_ = other.questData_.Clone();
    this.statData_ = other.statData_.Clone();
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestRewardRequest Clone() => new QuestRewardRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<QuestRewardData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public RepeatedField<StatActionData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(QuestRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questData_.Equals(other.questData_) && this.statData_.Equals(other.statData_) && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.questData_.GetHashCode() ^ this.statData_.GetHashCode();
    if (this.SeqID != 0)
      hashCode ^= this.SeqID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questData_.WriteTo(output, QuestRewardRequest._repeated_questData_codec);
    this.statData_.WriteTo(output, QuestRewardRequest._repeated_statData_codec);
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.SeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.questData_.CalculateSize(QuestRewardRequest._repeated_questData_codec) + this.statData_.CalculateSize(QuestRewardRequest._repeated_statData_codec);
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestRewardRequest other)
  {
    if (other == null)
      return;
    this.questData_.Add((IEnumerable<QuestRewardData>) other.questData_);
    this.statData_.Add((IEnumerable<StatActionData>) other.statData_);
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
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
        case 10:
          this.questData_.AddEntriesFrom(input, QuestRewardRequest._repeated_questData_codec);
          continue;
        case 18:
          this.statData_.AddEntriesFrom(input, QuestRewardRequest._repeated_statData_codec);
          continue;
        case 24:
          this.SeqID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

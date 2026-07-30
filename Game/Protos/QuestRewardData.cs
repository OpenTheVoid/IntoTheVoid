// Decompiled with JetBrains decompiler
// Type: Protos.QuestRewardData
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

public sealed class QuestRewardData : 
  IMessage<QuestRewardData>,
  IMessage,
  IEquatable<QuestRewardData>,
  IDeepCloneable<QuestRewardData>
{
  private static readonly MessageParser<QuestRewardData> _parser = new MessageParser<QuestRewardData>((Func<QuestRewardData>) (() => new QuestRewardData()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIDFieldNumber = 1;
  private int questID_;
  public const int LineIDFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_lineID_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> lineID_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestRewardData> Parser => QuestRewardData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestRewardData.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestRewardData()
  {
  }

  [DebuggerNonUserCode]
  public QuestRewardData(QuestRewardData other)
    : this()
  {
    this.questID_ = other.questID_;
    this.lineID_ = other.lineID_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestRewardData Clone() => new QuestRewardData(this);

  [DebuggerNonUserCode]
  public int QuestID
  {
    get => this.questID_;
    set => this.questID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> LineID => this.lineID_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestRewardData);

  [DebuggerNonUserCode]
  public bool Equals(QuestRewardData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestID == other.QuestID && this.lineID_.Equals(other.lineID_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.QuestID != 0)
      num ^= this.QuestID.GetHashCode();
    int hashCode = num ^ this.lineID_.GetHashCode();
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
    this.lineID_.WriteTo(output, QuestRewardData._repeated_lineID_codec);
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
    int size = num + this.lineID_.CalculateSize(QuestRewardData._repeated_lineID_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestRewardData other)
  {
    if (other == null)
      return;
    if (other.QuestID != 0)
      this.QuestID = other.QuestID;
    this.lineID_.Add((IEnumerable<int>) other.lineID_);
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
        case 16 /*0x10*/:
        case 18:
          this.lineID_.AddEntriesFrom(input, QuestRewardData._repeated_lineID_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

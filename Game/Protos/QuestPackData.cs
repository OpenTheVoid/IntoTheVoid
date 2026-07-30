// Decompiled with JetBrains decompiler
// Type: Protos.QuestPackData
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

public sealed class QuestPackData : 
  IMessage<QuestPackData>,
  IMessage,
  IEquatable<QuestPackData>,
  IDeepCloneable<QuestPackData>
{
  private static readonly MessageParser<QuestPackData> _parser = new MessageParser<QuestPackData>((Func<QuestPackData>) (() => new QuestPackData()));
  private UnknownFieldSet _unknownFields;
  public const int QuestPoolIDFieldNumber = 1;
  private int questPoolID_;
  public const int QuestIDsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_questIDs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> questIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestPackData> Parser => QuestPackData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[22];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestPackData.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestPackData()
  {
  }

  [DebuggerNonUserCode]
  public QuestPackData(QuestPackData other)
    : this()
  {
    this.questPoolID_ = other.questPoolID_;
    this.questIDs_ = other.questIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestPackData Clone() => new QuestPackData(this);

  [DebuggerNonUserCode]
  public int QuestPoolID
  {
    get => this.questPoolID_;
    set => this.questPoolID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> QuestIDs => this.questIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestPackData);

  [DebuggerNonUserCode]
  public bool Equals(QuestPackData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestPoolID == other.QuestPoolID && this.questIDs_.Equals(other.questIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.QuestPoolID != 0)
      num ^= this.QuestPoolID.GetHashCode();
    int hashCode = num ^ this.questIDs_.GetHashCode();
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
    this.questIDs_.WriteTo(output, QuestPackData._repeated_questIDs_codec);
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
    int size = num + this.questIDs_.CalculateSize(QuestPackData._repeated_questIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestPackData other)
  {
    if (other == null)
      return;
    if (other.QuestPoolID != 0)
      this.QuestPoolID = other.QuestPoolID;
    this.questIDs_.Add((IEnumerable<int>) other.questIDs_);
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
        case 16 /*0x10*/:
        case 18:
          this.questIDs_.AddEntriesFrom(input, QuestPackData._repeated_questIDs_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

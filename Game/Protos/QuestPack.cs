// Decompiled with JetBrains decompiler
// Type: Protos.QuestPack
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

public sealed class QuestPack : 
  IMessage<QuestPack>,
  IMessage,
  IEquatable<QuestPack>,
  IDeepCloneable<QuestPack>
{
  private static readonly MessageParser<QuestPack> _parser = new MessageParser<QuestPack>((Func<QuestPack>) (() => new QuestPack()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIDFieldNumber = 1;
  private int questID_;
  public const int LineIDsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_lineIDs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> lineIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestPack> Parser => QuestPack._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[69];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestPack.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestPack()
  {
  }

  [DebuggerNonUserCode]
  public QuestPack(QuestPack other)
    : this()
  {
    this.questID_ = other.questID_;
    this.lineIDs_ = other.lineIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestPack Clone() => new QuestPack(this);

  [DebuggerNonUserCode]
  public int QuestID
  {
    get => this.questID_;
    set => this.questID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> LineIDs => this.lineIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestPack);

  [DebuggerNonUserCode]
  public bool Equals(QuestPack other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestID == other.QuestID && this.lineIDs_.Equals(other.lineIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.QuestID != 0)
      num ^= this.QuestID.GetHashCode();
    int hashCode = num ^ this.lineIDs_.GetHashCode();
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
    this.lineIDs_.WriteTo(output, QuestPack._repeated_lineIDs_codec);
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
    int size = num + this.lineIDs_.CalculateSize(QuestPack._repeated_lineIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestPack other)
  {
    if (other == null)
      return;
    if (other.QuestID != 0)
      this.QuestID = other.QuestID;
    this.lineIDs_.Add((IEnumerable<int>) other.lineIDs_);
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
          this.lineIDs_.AddEntriesFrom(input, QuestPack._repeated_lineIDs_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

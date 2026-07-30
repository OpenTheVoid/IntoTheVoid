// Decompiled with JetBrains decompiler
// Type: Protos.CheatSetQuestRequest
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

public sealed class CheatSetQuestRequest : 
  IMessage<CheatSetQuestRequest>,
  IMessage,
  IEquatable<CheatSetQuestRequest>,
  IDeepCloneable<CheatSetQuestRequest>
{
  private static readonly MessageParser<CheatSetQuestRequest> _parser = new MessageParser<CheatSetQuestRequest>((Func<CheatSetQuestRequest>) (() => new CheatSetQuestRequest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestDataFieldNumber = 1;
  private static readonly FieldCodec<QuestPack> _repeated_questData_codec = FieldCodec.ForMessage<QuestPack>(10U, QuestPack.Parser);
  private readonly RepeatedField<QuestPack> questData_ = new RepeatedField<QuestPack>();
  public const int ClearOtherFieldNumber = 2;
  private bool clearOther_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatSetQuestRequest> Parser => CheatSetQuestRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatSetQuestRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatSetQuestRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatSetQuestRequest(CheatSetQuestRequest other)
    : this()
  {
    this.questData_ = other.questData_.Clone();
    this.clearOther_ = other.clearOther_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatSetQuestRequest Clone() => new CheatSetQuestRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<QuestPack> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public bool ClearOther
  {
    get => this.clearOther_;
    set => this.clearOther_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatSetQuestRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatSetQuestRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questData_.Equals(other.questData_) && this.ClearOther == other.ClearOther && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.questData_.GetHashCode();
    if (this.ClearOther)
      hashCode ^= this.ClearOther.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questData_.WriteTo(output, CheatSetQuestRequest._repeated_questData_codec);
    if (this.ClearOther)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.ClearOther);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.questData_.CalculateSize(CheatSetQuestRequest._repeated_questData_codec);
    if (this.ClearOther)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatSetQuestRequest other)
  {
    if (other == null)
      return;
    this.questData_.Add((IEnumerable<QuestPack>) other.questData_);
    if (other.ClearOther)
      this.ClearOther = other.ClearOther;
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
          this.questData_.AddEntriesFrom(input, CheatSetQuestRequest._repeated_questData_codec);
          continue;
        case 16 /*0x10*/:
          this.ClearOther = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

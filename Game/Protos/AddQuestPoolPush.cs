// Decompiled with JetBrains decompiler
// Type: Protos.AddQuestPoolPush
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

public sealed class AddQuestPoolPush : 
  IMessage<AddQuestPoolPush>,
  IMessage,
  IEquatable<AddQuestPoolPush>,
  IDeepCloneable<AddQuestPoolPush>
{
  private static readonly MessageParser<AddQuestPoolPush> _parser = new MessageParser<AddQuestPoolPush>((Func<AddQuestPoolPush>) (() => new AddQuestPoolPush()));
  private UnknownFieldSet _unknownFields;
  public const int QuestDataFieldNumber = 1;
  private static readonly FieldCodec<ShowQuestData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestData>(10U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> questData_ = new RepeatedField<ShowQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<AddQuestPoolPush> Parser => AddQuestPoolPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AddQuestPoolPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public AddQuestPoolPush()
  {
  }

  [DebuggerNonUserCode]
  public AddQuestPoolPush(AddQuestPoolPush other)
    : this()
  {
    this.questData_ = other.questData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AddQuestPoolPush Clone() => new AddQuestPoolPush(this);

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AddQuestPoolPush);

  [DebuggerNonUserCode]
  public bool Equals(AddQuestPoolPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questData_.Equals(other.questData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.questData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questData_.WriteTo(output, AddQuestPoolPush._repeated_questData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.questData_.CalculateSize(AddQuestPoolPush._repeated_questData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AddQuestPoolPush other)
  {
    if (other == null)
      return;
    this.questData_.Add((IEnumerable<ShowQuestData>) other.questData_);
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
        this.questData_.AddEntriesFrom(input, AddQuestPoolPush._repeated_questData_codec);
    }
  }
}

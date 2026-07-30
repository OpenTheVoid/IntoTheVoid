// Decompiled with JetBrains decompiler
// Type: Protos.ChooseQuestRewardResponse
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

public sealed class ChooseQuestRewardResponse : 
  IMessage<ChooseQuestRewardResponse>,
  IMessage,
  IEquatable<ChooseQuestRewardResponse>,
  IDeepCloneable<ChooseQuestRewardResponse>
{
  private static readonly MessageParser<ChooseQuestRewardResponse> _parser = new MessageParser<ChooseQuestRewardResponse>((Func<ChooseQuestRewardResponse>) (() => new ChooseQuestRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BackPackItemsFieldNumber = 1;
  private static readonly FieldCodec<BackPackItem> _repeated_backPackItems_codec = FieldCodec.ForMessage<BackPackItem>(10U, BackPackItem.Parser);
  private readonly RepeatedField<BackPackItem> backPackItems_ = new RepeatedField<BackPackItem>();

  [DebuggerNonUserCode]
  public static MessageParser<ChooseQuestRewardResponse> Parser
  {
    get => ChooseQuestRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[20];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChooseQuestRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChooseQuestRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public ChooseQuestRewardResponse(ChooseQuestRewardResponse other)
    : this()
  {
    this.backPackItems_ = other.backPackItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChooseQuestRewardResponse Clone() => new ChooseQuestRewardResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<BackPackItem> BackPackItems => this.backPackItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChooseQuestRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(ChooseQuestRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.backPackItems_.Equals(other.backPackItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.backPackItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.backPackItems_.WriteTo(output, ChooseQuestRewardResponse._repeated_backPackItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.backPackItems_.CalculateSize(ChooseQuestRewardResponse._repeated_backPackItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChooseQuestRewardResponse other)
  {
    if (other == null)
      return;
    this.backPackItems_.Add((IEnumerable<BackPackItem>) other.backPackItems_);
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
        this.backPackItems_.AddEntriesFrom(input, ChooseQuestRewardResponse._repeated_backPackItems_codec);
    }
  }
}

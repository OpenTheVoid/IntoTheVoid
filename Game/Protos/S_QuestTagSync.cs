// Decompiled with JetBrains decompiler
// Type: Protos.S_QuestTagSync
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

public sealed class S_QuestTagSync : 
  IMessage<S_QuestTagSync>,
  IMessage,
  IEquatable<S_QuestTagSync>,
  IDeepCloneable<S_QuestTagSync>
{
  private static readonly MessageParser<S_QuestTagSync> _parser = new MessageParser<S_QuestTagSync>((Func<S_QuestTagSync>) (() => new S_QuestTagSync()));
  private UnknownFieldSet _unknownFields;
  public const int TagsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_tags_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> tags_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<S_QuestTagSync> Parser => S_QuestTagSync._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[56];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_QuestTagSync.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_QuestTagSync()
  {
  }

  [DebuggerNonUserCode]
  public S_QuestTagSync(S_QuestTagSync other)
    : this()
  {
    this.tags_ = other.tags_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_QuestTagSync Clone() => new S_QuestTagSync(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> Tags => this.tags_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_QuestTagSync);

  [DebuggerNonUserCode]
  public bool Equals(S_QuestTagSync other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.tags_.Equals(other.tags_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.tags_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.tags_.WriteTo(output, S_QuestTagSync._repeated_tags_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.tags_.CalculateSize(S_QuestTagSync._repeated_tags_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_QuestTagSync other)
  {
    if (other == null)
      return;
    this.tags_.Add((IEnumerable<int>) other.tags_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.tags_.AddEntriesFrom(input, S_QuestTagSync._repeated_tags_codec);
    }
  }
}

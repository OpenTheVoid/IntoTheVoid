// Decompiled with JetBrains decompiler
// Type: Protos.GuildQuestDataPush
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

public sealed class GuildQuestDataPush : 
  IMessage<GuildQuestDataPush>,
  IMessage,
  IEquatable<GuildQuestDataPush>,
  IDeepCloneable<GuildQuestDataPush>
{
  private static readonly MessageParser<GuildQuestDataPush> _parser = new MessageParser<GuildQuestDataPush>((Func<GuildQuestDataPush>) (() => new GuildQuestDataPush()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateQuestArrFieldNumber = 1;
  private static readonly FieldCodec<GuildQuestData> _repeated_updateQuestArr_codec = FieldCodec.ForMessage<GuildQuestData>(10U, GuildQuestData.Parser);
  private readonly RepeatedField<GuildQuestData> updateQuestArr_ = new RepeatedField<GuildQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<GuildQuestDataPush> Parser => GuildQuestDataPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[50];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildQuestDataPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildQuestDataPush()
  {
  }

  [DebuggerNonUserCode]
  public GuildQuestDataPush(GuildQuestDataPush other)
    : this()
  {
    this.updateQuestArr_ = other.updateQuestArr_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildQuestDataPush Clone() => new GuildQuestDataPush(this);

  [DebuggerNonUserCode]
  public RepeatedField<GuildQuestData> UpdateQuestArr => this.updateQuestArr_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildQuestDataPush);

  [DebuggerNonUserCode]
  public bool Equals(GuildQuestDataPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.updateQuestArr_.Equals(other.updateQuestArr_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.updateQuestArr_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.updateQuestArr_.WriteTo(output, GuildQuestDataPush._repeated_updateQuestArr_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.updateQuestArr_.CalculateSize(GuildQuestDataPush._repeated_updateQuestArr_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildQuestDataPush other)
  {
    if (other == null)
      return;
    this.updateQuestArr_.Add((IEnumerable<GuildQuestData>) other.updateQuestArr_);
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
        this.updateQuestArr_.AddEntriesFrom(input, GuildQuestDataPush._repeated_updateQuestArr_codec);
    }
  }
}

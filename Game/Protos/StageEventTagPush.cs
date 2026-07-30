// Decompiled with JetBrains decompiler
// Type: Protos.StageEventTagPush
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

public sealed class StageEventTagPush : 
  IMessage<StageEventTagPush>,
  IMessage,
  IEquatable<StageEventTagPush>,
  IDeepCloneable<StageEventTagPush>
{
  private static readonly MessageParser<StageEventTagPush> _parser = new MessageParser<StageEventTagPush>((Func<StageEventTagPush>) (() => new StageEventTagPush()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int TagUpdateFieldNumber = 2;
  private static readonly MapField<string, int>.Codec _map_tagUpdate_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<string, int> tagUpdate_ = new MapField<string, int>();
  public const int CompleteQuestsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_completeQuests_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> completeQuests_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<StageEventTagPush> Parser => StageEventTagPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[58];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StageEventTagPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public StageEventTagPush()
  {
  }

  [DebuggerNonUserCode]
  public StageEventTagPush(StageEventTagPush other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.tagUpdate_ = other.tagUpdate_.Clone();
    this.completeQuests_ = other.completeQuests_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StageEventTagPush Clone() => new StageEventTagPush(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<string, int> TagUpdate => this.tagUpdate_;

  [DebuggerNonUserCode]
  public RepeatedField<int> CompleteQuests => this.completeQuests_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StageEventTagPush);

  [DebuggerNonUserCode]
  public bool Equals(StageEventTagPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.TagUpdate.Equals(other.TagUpdate) && this.completeQuests_.Equals(other.completeQuests_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.EventID != 0)
      num ^= this.EventID.GetHashCode();
    int hashCode = num ^ this.TagUpdate.GetHashCode() ^ this.completeQuests_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    this.tagUpdate_.WriteTo(output, StageEventTagPush._map_tagUpdate_codec);
    this.completeQuests_.WriteTo(output, StageEventTagPush._repeated_completeQuests_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.EventID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    int size = num + this.tagUpdate_.CalculateSize(StageEventTagPush._map_tagUpdate_codec) + this.completeQuests_.CalculateSize(StageEventTagPush._repeated_completeQuests_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StageEventTagPush other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    this.tagUpdate_.Add((IDictionary<string, int>) other.tagUpdate_);
    this.completeQuests_.Add((IEnumerable<int>) other.completeQuests_);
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
          this.EventID = input.ReadInt32();
          continue;
        case 18:
          this.tagUpdate_.AddEntriesFrom(input, StageEventTagPush._map_tagUpdate_codec);
          continue;
        case 24:
        case 26:
          this.completeQuests_.AddEntriesFrom(input, StageEventTagPush._repeated_completeQuests_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

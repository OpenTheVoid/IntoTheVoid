// Decompiled with JetBrains decompiler
// Type: Protos.SingleEnemyDrop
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

public sealed class SingleEnemyDrop : 
  IMessage<SingleEnemyDrop>,
  IMessage,
  IEquatable<SingleEnemyDrop>,
  IDeepCloneable<SingleEnemyDrop>
{
  private static readonly MessageParser<SingleEnemyDrop> _parser = new MessageParser<SingleEnemyDrop>((Func<SingleEnemyDrop>) (() => new SingleEnemyDrop()));
  private UnknownFieldSet _unknownFields;
  public const int DropsFieldNumber = 1;
  private static readonly FieldCodec<ItemInfo> _repeated_drops_codec = FieldCodec.ForMessage<ItemInfo>(10U, ItemInfo.Parser);
  private readonly RepeatedField<ItemInfo> drops_ = new RepeatedField<ItemInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<SingleEnemyDrop> Parser => SingleEnemyDrop._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SingleEnemyDrop.Descriptor;
  }

  [DebuggerNonUserCode]
  public SingleEnemyDrop()
  {
  }

  [DebuggerNonUserCode]
  public SingleEnemyDrop(SingleEnemyDrop other)
    : this()
  {
    this.drops_ = other.drops_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SingleEnemyDrop Clone() => new SingleEnemyDrop(this);

  [DebuggerNonUserCode]
  public RepeatedField<ItemInfo> Drops => this.drops_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SingleEnemyDrop);

  [DebuggerNonUserCode]
  public bool Equals(SingleEnemyDrop other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.drops_.Equals(other.drops_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.drops_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.drops_.WriteTo(output, SingleEnemyDrop._repeated_drops_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.drops_.CalculateSize(SingleEnemyDrop._repeated_drops_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SingleEnemyDrop other)
  {
    if (other == null)
      return;
    this.drops_.Add((IEnumerable<ItemInfo>) other.drops_);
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
        this.drops_.AddEntriesFrom(input, SingleEnemyDrop._repeated_drops_codec);
    }
  }
}

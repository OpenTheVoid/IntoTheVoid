// Decompiled with JetBrains decompiler
// Type: Protos.S_EnemyGroupThreatBox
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

public sealed class S_EnemyGroupThreatBox : 
  IMessage<S_EnemyGroupThreatBox>,
  IMessage,
  IEquatable<S_EnemyGroupThreatBox>,
  IDeepCloneable<S_EnemyGroupThreatBox>
{
  private static readonly MessageParser<S_EnemyGroupThreatBox> _parser = new MessageParser<S_EnemyGroupThreatBox>((Func<S_EnemyGroupThreatBox>) (() => new S_EnemyGroupThreatBox()));
  private UnknownFieldSet _unknownFields;
  public const int BoxesFieldNumber = 1;
  private static readonly FieldCodec<v3> _repeated_boxes_codec = FieldCodec.ForMessage<v3>(10U, v3.Parser);
  private readonly RepeatedField<v3> boxes_ = new RepeatedField<v3>();

  [DebuggerNonUserCode]
  public static MessageParser<S_EnemyGroupThreatBox> Parser => S_EnemyGroupThreatBox._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[68];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_EnemyGroupThreatBox.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_EnemyGroupThreatBox()
  {
  }

  [DebuggerNonUserCode]
  public S_EnemyGroupThreatBox(S_EnemyGroupThreatBox other)
    : this()
  {
    this.boxes_ = other.boxes_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_EnemyGroupThreatBox Clone() => new S_EnemyGroupThreatBox(this);

  [DebuggerNonUserCode]
  public RepeatedField<v3> Boxes => this.boxes_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_EnemyGroupThreatBox);

  [DebuggerNonUserCode]
  public bool Equals(S_EnemyGroupThreatBox other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.boxes_.Equals(other.boxes_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.boxes_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.boxes_.WriteTo(output, S_EnemyGroupThreatBox._repeated_boxes_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.boxes_.CalculateSize(S_EnemyGroupThreatBox._repeated_boxes_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_EnemyGroupThreatBox other)
  {
    if (other == null)
      return;
    this.boxes_.Add((IEnumerable<v3>) other.boxes_);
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
        this.boxes_.AddEntriesFrom(input, S_EnemyGroupThreatBox._repeated_boxes_codec);
    }
  }
}

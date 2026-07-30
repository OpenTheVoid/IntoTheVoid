// Decompiled with JetBrains decompiler
// Type: Protos.S_EnemyRemove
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

public sealed class S_EnemyRemove : 
  IMessage<S_EnemyRemove>,
  IMessage,
  IEquatable<S_EnemyRemove>,
  IDeepCloneable<S_EnemyRemove>
{
  private static readonly MessageParser<S_EnemyRemove> _parser = new MessageParser<S_EnemyRemove>((Func<S_EnemyRemove>) (() => new S_EnemyRemove()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_networkedId_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> networkedId_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<S_EnemyRemove> Parser => S_EnemyRemove._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[55];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_EnemyRemove.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_EnemyRemove()
  {
  }

  [DebuggerNonUserCode]
  public S_EnemyRemove(S_EnemyRemove other)
    : this()
  {
    this.networkedId_ = other.networkedId_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_EnemyRemove Clone() => new S_EnemyRemove(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> NetworkedId => this.networkedId_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_EnemyRemove);

  [DebuggerNonUserCode]
  public bool Equals(S_EnemyRemove other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.networkedId_.Equals(other.networkedId_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.networkedId_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.networkedId_.WriteTo(output, S_EnemyRemove._repeated_networkedId_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.networkedId_.CalculateSize(S_EnemyRemove._repeated_networkedId_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_EnemyRemove other)
  {
    if (other == null)
      return;
    this.networkedId_.Add((IEnumerable<int>) other.networkedId_);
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
        this.networkedId_.AddEntriesFrom(input, S_EnemyRemove._repeated_networkedId_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.SquadEntity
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

public sealed class SquadEntity : 
  IMessage<SquadEntity>,
  IMessage,
  IEquatable<SquadEntity>,
  IDeepCloneable<SquadEntity>
{
  private static readonly MessageParser<SquadEntity> _parser = new MessageParser<SquadEntity>((Func<SquadEntity>) (() => new SquadEntity()));
  private UnknownFieldSet _unknownFields;
  public const int MembersFieldNumber = 1;
  private static readonly MapField<int, int>.Codec _map_members_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<int, int> members_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<SquadEntity> Parser => SquadEntity._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[26];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SquadEntity.Descriptor;
  }

  [DebuggerNonUserCode]
  public SquadEntity()
  {
  }

  [DebuggerNonUserCode]
  public SquadEntity(SquadEntity other)
    : this()
  {
    this.members_ = other.members_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SquadEntity Clone() => new SquadEntity(this);

  [DebuggerNonUserCode]
  public MapField<int, int> Members => this.members_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SquadEntity);

  [DebuggerNonUserCode]
  public bool Equals(SquadEntity other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Members.Equals(other.Members) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.Members.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.members_.WriteTo(output, SquadEntity._map_members_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.members_.CalculateSize(SquadEntity._map_members_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SquadEntity other)
  {
    if (other == null)
      return;
    this.members_.Add((IDictionary<int, int>) other.members_);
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
        this.members_.AddEntriesFrom(input, SquadEntity._map_members_codec);
    }
  }
}

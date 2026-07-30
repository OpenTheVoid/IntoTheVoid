// Decompiled with JetBrains decompiler
// Type: Protos.S_DropShow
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

public sealed class S_DropShow : 
  IMessage<S_DropShow>,
  IMessage,
  IEquatable<S_DropShow>,
  IDeepCloneable<S_DropShow>
{
  private static readonly MessageParser<S_DropShow> _parser = new MessageParser<S_DropShow>((Func<S_DropShow>) (() => new S_DropShow()));
  private UnknownFieldSet _unknownFields;
  public const int DropItemsFieldNumber = 1;
  private static readonly MapField<int, int>.Codec _map_dropItems_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<int, int> dropItems_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<S_DropShow> Parser => S_DropShow._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[49];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_DropShow.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_DropShow()
  {
  }

  [DebuggerNonUserCode]
  public S_DropShow(S_DropShow other)
    : this()
  {
    this.dropItems_ = other.dropItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_DropShow Clone() => new S_DropShow(this);

  [DebuggerNonUserCode]
  public MapField<int, int> DropItems => this.dropItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_DropShow);

  [DebuggerNonUserCode]
  public bool Equals(S_DropShow other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.DropItems.Equals(other.DropItems) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.DropItems.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.dropItems_.WriteTo(output, S_DropShow._map_dropItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.dropItems_.CalculateSize(S_DropShow._map_dropItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_DropShow other)
  {
    if (other == null)
      return;
    this.dropItems_.Add((IDictionary<int, int>) other.dropItems_);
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
        this.dropItems_.AddEntriesFrom(input, S_DropShow._map_dropItems_codec);
    }
  }
}

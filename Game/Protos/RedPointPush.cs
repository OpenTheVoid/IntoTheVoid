// Decompiled with JetBrains decompiler
// Type: Protos.RedPointPush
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

public sealed class RedPointPush : 
  IMessage<RedPointPush>,
  IMessage,
  IEquatable<RedPointPush>,
  IDeepCloneable<RedPointPush>
{
  private static readonly MessageParser<RedPointPush> _parser = new MessageParser<RedPointPush>((Func<RedPointPush>) (() => new RedPointPush()));
  private UnknownFieldSet _unknownFields;
  public const int RedPointMapFieldNumber = 1;
  private static readonly MapField<int, RedPointList>.Codec _map_redPointMap_codec = new MapField<int, RedPointList>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<RedPointList>(18U, RedPointList.Parser), 10U);
  private readonly MapField<int, RedPointList> redPointMap_ = new MapField<int, RedPointList>();

  [DebuggerNonUserCode]
  public static MessageParser<RedPointPush> Parser => RedPointPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RedPointPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public RedPointPush()
  {
  }

  [DebuggerNonUserCode]
  public RedPointPush(RedPointPush other)
    : this()
  {
    this.redPointMap_ = other.redPointMap_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RedPointPush Clone() => new RedPointPush(this);

  [DebuggerNonUserCode]
  public MapField<int, RedPointList> RedPointMap => this.redPointMap_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RedPointPush);

  [DebuggerNonUserCode]
  public bool Equals(RedPointPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RedPointMap.Equals(other.RedPointMap) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.RedPointMap.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.redPointMap_.WriteTo(output, RedPointPush._map_redPointMap_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.redPointMap_.CalculateSize(RedPointPush._map_redPointMap_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RedPointPush other)
  {
    if (other == null)
      return;
    this.redPointMap_.Add((IDictionary<int, RedPointList>) other.redPointMap_);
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
        this.redPointMap_.AddEntriesFrom(input, RedPointPush._map_redPointMap_codec);
    }
  }
}

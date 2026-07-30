// Decompiled with JetBrains decompiler
// Type: Protos.RedPointListResponse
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

public sealed class RedPointListResponse : 
  IMessage<RedPointListResponse>,
  IMessage,
  IEquatable<RedPointListResponse>,
  IDeepCloneable<RedPointListResponse>
{
  private static readonly MessageParser<RedPointListResponse> _parser = new MessageParser<RedPointListResponse>((Func<RedPointListResponse>) (() => new RedPointListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RedPointMapFieldNumber = 1;
  private static readonly MapField<int, RedPointList>.Codec _map_redPointMap_codec = new MapField<int, RedPointList>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<RedPointList>(18U, RedPointList.Parser), 10U);
  private readonly MapField<int, RedPointList> redPointMap_ = new MapField<int, RedPointList>();

  [DebuggerNonUserCode]
  public static MessageParser<RedPointListResponse> Parser => RedPointListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RedPointListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RedPointListResponse()
  {
  }

  [DebuggerNonUserCode]
  public RedPointListResponse(RedPointListResponse other)
    : this()
  {
    this.redPointMap_ = other.redPointMap_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RedPointListResponse Clone() => new RedPointListResponse(this);

  [DebuggerNonUserCode]
  public MapField<int, RedPointList> RedPointMap => this.redPointMap_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RedPointListResponse);

  [DebuggerNonUserCode]
  public bool Equals(RedPointListResponse other)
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
    this.redPointMap_.WriteTo(output, RedPointListResponse._map_redPointMap_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.redPointMap_.CalculateSize(RedPointListResponse._map_redPointMap_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RedPointListResponse other)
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
        this.redPointMap_.AddEntriesFrom(input, RedPointListResponse._map_redPointMap_codec);
    }
  }
}

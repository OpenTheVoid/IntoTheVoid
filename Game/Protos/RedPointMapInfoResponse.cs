// Decompiled with JetBrains decompiler
// Type: Protos.RedPointMapInfoResponse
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

public sealed class RedPointMapInfoResponse : 
  IMessage<RedPointMapInfoResponse>,
  IMessage,
  IEquatable<RedPointMapInfoResponse>,
  IDeepCloneable<RedPointMapInfoResponse>
{
  private static readonly MessageParser<RedPointMapInfoResponse> _parser = new MessageParser<RedPointMapInfoResponse>((Func<RedPointMapInfoResponse>) (() => new RedPointMapInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RedPointMapFieldNumber = 1;
  private static readonly MapField<string, int>.Codec _map_redPointMap_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<string, int> redPointMap_ = new MapField<string, int>();

  [DebuggerNonUserCode]
  public static MessageParser<RedPointMapInfoResponse> Parser => RedPointMapInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RedPointMapInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RedPointMapInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public RedPointMapInfoResponse(RedPointMapInfoResponse other)
    : this()
  {
    this.redPointMap_ = other.redPointMap_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RedPointMapInfoResponse Clone() => new RedPointMapInfoResponse(this);

  [DebuggerNonUserCode]
  public MapField<string, int> RedPointMap => this.redPointMap_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RedPointMapInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(RedPointMapInfoResponse other)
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
    this.redPointMap_.WriteTo(output, RedPointMapInfoResponse._map_redPointMap_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.redPointMap_.CalculateSize(RedPointMapInfoResponse._map_redPointMap_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RedPointMapInfoResponse other)
  {
    if (other == null)
      return;
    this.redPointMap_.Add((IDictionary<string, int>) other.redPointMap_);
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
        this.redPointMap_.AddEntriesFrom(input, RedPointMapInfoResponse._map_redPointMap_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankBreakProgressResponse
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

public sealed class RoadSRankBreakProgressResponse : 
  IMessage<RoadSRankBreakProgressResponse>,
  IMessage,
  IEquatable<RoadSRankBreakProgressResponse>,
  IDeepCloneable<RoadSRankBreakProgressResponse>
{
  private static readonly MessageParser<RoadSRankBreakProgressResponse> _parser = new MessageParser<RoadSRankBreakProgressResponse>((Func<RoadSRankBreakProgressResponse>) (() => new RoadSRankBreakProgressResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ConditionsFieldNumber = 1;
  private static readonly MapField<int, RoadSRankBreakConditions>.Codec _map_conditions_codec = new MapField<int, RoadSRankBreakConditions>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<RoadSRankBreakConditions>(18U, RoadSRankBreakConditions.Parser), 10U);
  private readonly MapField<int, RoadSRankBreakConditions> conditions_ = new MapField<int, RoadSRankBreakConditions>();

  [DebuggerNonUserCode]
  public static MessageParser<RoadSRankBreakProgressResponse> Parser
  {
    get => RoadSRankBreakProgressResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RoadSRankReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoadSRankBreakProgressResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoadSRankBreakProgressResponse()
  {
  }

  [DebuggerNonUserCode]
  public RoadSRankBreakProgressResponse(RoadSRankBreakProgressResponse other)
    : this()
  {
    this.conditions_ = other.conditions_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoadSRankBreakProgressResponse Clone() => new RoadSRankBreakProgressResponse(this);

  [DebuggerNonUserCode]
  public MapField<int, RoadSRankBreakConditions> Conditions => this.conditions_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoadSRankBreakProgressResponse);

  [DebuggerNonUserCode]
  public bool Equals(RoadSRankBreakProgressResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Conditions.Equals(other.Conditions) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.Conditions.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.conditions_.WriteTo(output, RoadSRankBreakProgressResponse._map_conditions_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.conditions_.CalculateSize(RoadSRankBreakProgressResponse._map_conditions_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoadSRankBreakProgressResponse other)
  {
    if (other == null)
      return;
    this.conditions_.Add((IDictionary<int, RoadSRankBreakConditions>) other.conditions_);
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
        this.conditions_.AddEntriesFrom(input, RoadSRankBreakProgressResponse._map_conditions_codec);
    }
  }
}

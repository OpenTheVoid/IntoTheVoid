// Decompiled with JetBrains decompiler
// Type: Protos.SciencePoint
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

public sealed class SciencePoint : 
  IMessage<SciencePoint>,
  IMessage,
  IEquatable<SciencePoint>,
  IDeepCloneable<SciencePoint>
{
  private static readonly MessageParser<SciencePoint> _parser = new MessageParser<SciencePoint>((Func<SciencePoint>) (() => new SciencePoint()));
  private UnknownFieldSet _unknownFields;
  public const int PointsFieldNumber = 1;
  private static readonly MapField<int, int>.Codec _map_points_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<int, int> points_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<SciencePoint> Parser => SciencePoint._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SciencePoint.Descriptor;
  }

  [DebuggerNonUserCode]
  public SciencePoint()
  {
  }

  [DebuggerNonUserCode]
  public SciencePoint(SciencePoint other)
    : this()
  {
    this.points_ = other.points_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SciencePoint Clone() => new SciencePoint(this);

  [DebuggerNonUserCode]
  public MapField<int, int> Points => this.points_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SciencePoint);

  [DebuggerNonUserCode]
  public bool Equals(SciencePoint other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Points.Equals(other.Points) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.Points.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.points_.WriteTo(output, SciencePoint._map_points_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.points_.CalculateSize(SciencePoint._map_points_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SciencePoint other)
  {
    if (other == null)
      return;
    this.points_.Add((IDictionary<int, int>) other.points_);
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
        this.points_.AddEntriesFrom(input, SciencePoint._map_points_codec);
    }
  }
}

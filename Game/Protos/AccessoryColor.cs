// Decompiled with JetBrains decompiler
// Type: Protos.AccessoryColor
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

public sealed class AccessoryColor : 
  IMessage<AccessoryColor>,
  IMessage,
  IEquatable<AccessoryColor>,
  IDeepCloneable<AccessoryColor>
{
  private static readonly MessageParser<AccessoryColor> _parser = new MessageParser<AccessoryColor>((Func<AccessoryColor>) (() => new AccessoryColor()));
  private UnknownFieldSet _unknownFields;
  public const int ColorInfosFieldNumber = 1;
  private static readonly MapField<int, FrameColor>.Codec _map_colorInfos_codec = new MapField<int, FrameColor>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<FrameColor>(18U, FrameColor.Parser), 10U);
  private readonly MapField<int, FrameColor> colorInfos_ = new MapField<int, FrameColor>();

  [DebuggerNonUserCode]
  public static MessageParser<AccessoryColor> Parser => AccessoryColor._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[106];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AccessoryColor.Descriptor;
  }

  [DebuggerNonUserCode]
  public AccessoryColor()
  {
  }

  [DebuggerNonUserCode]
  public AccessoryColor(AccessoryColor other)
    : this()
  {
    this.colorInfos_ = other.colorInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AccessoryColor Clone() => new AccessoryColor(this);

  [DebuggerNonUserCode]
  public MapField<int, FrameColor> ColorInfos => this.colorInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AccessoryColor);

  [DebuggerNonUserCode]
  public bool Equals(AccessoryColor other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ColorInfos.Equals(other.ColorInfos) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.ColorInfos.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.colorInfos_.WriteTo(output, AccessoryColor._map_colorInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.colorInfos_.CalculateSize(AccessoryColor._map_colorInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AccessoryColor other)
  {
    if (other == null)
      return;
    this.colorInfos_.Add((IDictionary<int, FrameColor>) other.colorInfos_);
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
        this.colorInfos_.AddEntriesFrom(input, AccessoryColor._map_colorInfos_codec);
    }
  }
}

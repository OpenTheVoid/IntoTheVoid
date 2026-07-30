// Decompiled with JetBrains decompiler
// Type: Protos.WheelTypeData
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

public sealed class WheelTypeData : 
  IMessage<WheelTypeData>,
  IMessage,
  IEquatable<WheelTypeData>,
  IDeepCloneable<WheelTypeData>
{
  private static readonly MessageParser<WheelTypeData> _parser = new MessageParser<WheelTypeData>((Func<WheelTypeData>) (() => new WheelTypeData()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private WheelType type_;
  public const int WheelDataFieldNumber = 2;
  private static readonly MapField<int, WheelItem>.Codec _map_wheelData_codec = new MapField<int, WheelItem>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<WheelItem>(18U, WheelItem.Parser), 18U);
  private readonly MapField<int, WheelItem> wheelData_ = new MapField<int, WheelItem>();

  [DebuggerNonUserCode]
  public static MessageParser<WheelTypeData> Parser => WheelTypeData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameReflection.Descriptor.MessageTypes[160 /*0xA0*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WheelTypeData.Descriptor;
  }

  [DebuggerNonUserCode]
  public WheelTypeData()
  {
  }

  [DebuggerNonUserCode]
  public WheelTypeData(WheelTypeData other)
    : this()
  {
    this.type_ = other.type_;
    this.wheelData_ = other.wheelData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WheelTypeData Clone() => new WheelTypeData(this);

  [DebuggerNonUserCode]
  public WheelType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, WheelItem> WheelData => this.wheelData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WheelTypeData);

  [DebuggerNonUserCode]
  public bool Equals(WheelTypeData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && this.WheelData.Equals(other.WheelData) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Type != WheelType.None)
      num ^= this.Type.GetHashCode();
    int hashCode = num ^ this.WheelData.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != WheelType.None)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Type);
    }
    this.wheelData_.WriteTo(output, WheelTypeData._map_wheelData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Type != WheelType.None)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    int size = num + this.wheelData_.CalculateSize(WheelTypeData._map_wheelData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WheelTypeData other)
  {
    if (other == null)
      return;
    if (other.Type != WheelType.None)
      this.Type = other.Type;
    this.wheelData_.Add((IDictionary<int, WheelItem>) other.wheelData_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.Type = (WheelType) input.ReadEnum();
          continue;
        case 18:
          this.wheelData_.AddEntriesFrom(input, WheelTypeData._map_wheelData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

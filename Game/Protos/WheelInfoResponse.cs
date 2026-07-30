// Decompiled with JetBrains decompiler
// Type: Protos.WheelInfoResponse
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

public sealed class WheelInfoResponse : 
  IMessage<WheelInfoResponse>,
  IMessage,
  IEquatable<WheelInfoResponse>,
  IDeepCloneable<WheelInfoResponse>
{
  private static readonly MessageParser<WheelInfoResponse> _parser = new MessageParser<WheelInfoResponse>((Func<WheelInfoResponse>) (() => new WheelInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int WheelItemsFieldNumber = 1;
  private static readonly FieldCodec<WheelTypeData> _repeated_wheelItems_codec = FieldCodec.ForMessage<WheelTypeData>(10U, WheelTypeData.Parser);
  private readonly RepeatedField<WheelTypeData> wheelItems_ = new RepeatedField<WheelTypeData>();

  [DebuggerNonUserCode]
  public static MessageParser<WheelInfoResponse> Parser => WheelInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[159];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WheelInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public WheelInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public WheelInfoResponse(WheelInfoResponse other)
    : this()
  {
    this.wheelItems_ = other.wheelItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WheelInfoResponse Clone() => new WheelInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<WheelTypeData> WheelItems => this.wheelItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WheelInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(WheelInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.wheelItems_.Equals(other.wheelItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.wheelItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.wheelItems_.WriteTo(output, WheelInfoResponse._repeated_wheelItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.wheelItems_.CalculateSize(WheelInfoResponse._repeated_wheelItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WheelInfoResponse other)
  {
    if (other == null)
      return;
    this.wheelItems_.Add((IEnumerable<WheelTypeData>) other.wheelItems_);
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
        this.wheelItems_.AddEntriesFrom(input, WheelInfoResponse._repeated_wheelItems_codec);
    }
  }
}

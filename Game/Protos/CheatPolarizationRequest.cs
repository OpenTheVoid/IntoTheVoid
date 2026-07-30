// Decompiled with JetBrains decompiler
// Type: Protos.CheatPolarizationRequest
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

public sealed class CheatPolarizationRequest : 
  IMessage<CheatPolarizationRequest>,
  IMessage,
  IEquatable<CheatPolarizationRequest>,
  IDeepCloneable<CheatPolarizationRequest>
{
  private static readonly MessageParser<CheatPolarizationRequest> _parser = new MessageParser<CheatPolarizationRequest>((Func<CheatPolarizationRequest>) (() => new CheatPolarizationRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIdFieldNumber = 1;
  private int itemId_;
  public const int SlotPolarityTypeFieldNumber = 2;
  private static readonly MapField<int, int>.Codec _map_slotPolarityType_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<int, int> slotPolarityType_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<CheatPolarizationRequest> Parser => CheatPolarizationRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[36];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatPolarizationRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatPolarizationRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatPolarizationRequest(CheatPolarizationRequest other)
    : this()
  {
    this.itemId_ = other.itemId_;
    this.slotPolarityType_ = other.slotPolarityType_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatPolarizationRequest Clone() => new CheatPolarizationRequest(this);

  [DebuggerNonUserCode]
  public int ItemId
  {
    get => this.itemId_;
    set => this.itemId_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> SlotPolarityType => this.slotPolarityType_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatPolarizationRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatPolarizationRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemId == other.ItemId && this.SlotPolarityType.Equals(other.SlotPolarityType) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.ItemId != 0)
      num ^= this.ItemId.GetHashCode();
    int hashCode = num ^ this.SlotPolarityType.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ItemId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemId);
    }
    this.slotPolarityType_.WriteTo(output, CheatPolarizationRequest._map_slotPolarityType_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.ItemId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ItemId);
    int size = num + this.slotPolarityType_.CalculateSize(CheatPolarizationRequest._map_slotPolarityType_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatPolarizationRequest other)
  {
    if (other == null)
      return;
    if (other.ItemId != 0)
      this.ItemId = other.ItemId;
    this.slotPolarityType_.Add((IDictionary<int, int>) other.slotPolarityType_);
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
          this.ItemId = input.ReadInt32();
          continue;
        case 18:
          this.slotPolarityType_.AddEntriesFrom(input, CheatPolarizationRequest._map_slotPolarityType_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

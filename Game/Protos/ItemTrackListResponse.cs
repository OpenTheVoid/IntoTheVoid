// Decompiled with JetBrains decompiler
// Type: Protos.ItemTrackListResponse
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

public sealed class ItemTrackListResponse : 
  IMessage<ItemTrackListResponse>,
  IMessage,
  IEquatable<ItemTrackListResponse>,
  IDeepCloneable<ItemTrackListResponse>
{
  private static readonly MessageParser<ItemTrackListResponse> _parser = new MessageParser<ItemTrackListResponse>((Func<ItemTrackListResponse>) (() => new ItemTrackListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemTrackIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_itemTrackIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> itemTrackIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<ItemTrackListResponse> Parser => ItemTrackListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ItemTrackListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ItemTrackListResponse()
  {
  }

  [DebuggerNonUserCode]
  public ItemTrackListResponse(ItemTrackListResponse other)
    : this()
  {
    this.itemTrackIDs_ = other.itemTrackIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ItemTrackListResponse Clone() => new ItemTrackListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> ItemTrackIDs => this.itemTrackIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ItemTrackListResponse);

  [DebuggerNonUserCode]
  public bool Equals(ItemTrackListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.itemTrackIDs_.Equals(other.itemTrackIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.itemTrackIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.itemTrackIDs_.WriteTo(output, ItemTrackListResponse._repeated_itemTrackIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.itemTrackIDs_.CalculateSize(ItemTrackListResponse._repeated_itemTrackIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ItemTrackListResponse other)
  {
    if (other == null)
      return;
    this.itemTrackIDs_.Add((IEnumerable<int>) other.itemTrackIDs_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.itemTrackIDs_.AddEntriesFrom(input, ItemTrackListResponse._repeated_itemTrackIDs_codec);
    }
  }
}

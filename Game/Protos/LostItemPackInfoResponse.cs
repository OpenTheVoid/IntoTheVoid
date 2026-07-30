// Decompiled with JetBrains decompiler
// Type: Protos.LostItemPackInfoResponse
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

public sealed class LostItemPackInfoResponse : 
  IMessage<LostItemPackInfoResponse>,
  IMessage,
  IEquatable<LostItemPackInfoResponse>,
  IDeepCloneable<LostItemPackInfoResponse>
{
  private static readonly MessageParser<LostItemPackInfoResponse> _parser = new MessageParser<LostItemPackInfoResponse>((Func<LostItemPackInfoResponse>) (() => new LostItemPackInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemsFieldNumber = 1;
  private static readonly FieldCodec<ItemInfo> _repeated_items_codec = FieldCodec.ForMessage<ItemInfo>(10U, ItemInfo.Parser);
  private readonly RepeatedField<ItemInfo> items_ = new RepeatedField<ItemInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<LostItemPackInfoResponse> Parser => LostItemPackInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LostItemPackInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public LostItemPackInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public LostItemPackInfoResponse(LostItemPackInfoResponse other)
    : this()
  {
    this.items_ = other.items_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LostItemPackInfoResponse Clone() => new LostItemPackInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ItemInfo> Items => this.items_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LostItemPackInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(LostItemPackInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.items_.Equals(other.items_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.items_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.items_.WriteTo(output, LostItemPackInfoResponse._repeated_items_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.items_.CalculateSize(LostItemPackInfoResponse._repeated_items_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LostItemPackInfoResponse other)
  {
    if (other == null)
      return;
    this.items_.Add((IEnumerable<ItemInfo>) other.items_);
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
        this.items_.AddEntriesFrom(input, LostItemPackInfoResponse._repeated_items_codec);
    }
  }
}

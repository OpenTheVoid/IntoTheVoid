// Decompiled with JetBrains decompiler
// Type: Protos.ItemLockRequest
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

public sealed class ItemLockRequest : 
  IMessage<ItemLockRequest>,
  IMessage,
  IEquatable<ItemLockRequest>,
  IDeepCloneable<ItemLockRequest>
{
  private static readonly MessageParser<ItemLockRequest> _parser = new MessageParser<ItemLockRequest>((Func<ItemLockRequest>) (() => new ItemLockRequest()));
  private UnknownFieldSet _unknownFields;
  public const int LockItemsFieldNumber = 1;
  private static readonly FieldCodec<LockItem> _repeated_lockItems_codec = FieldCodec.ForMessage<LockItem>(10U, LockItem.Parser);
  private readonly RepeatedField<LockItem> lockItems_ = new RepeatedField<LockItem>();

  [DebuggerNonUserCode]
  public static MessageParser<ItemLockRequest> Parser => ItemLockRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[81];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ItemLockRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ItemLockRequest()
  {
  }

  [DebuggerNonUserCode]
  public ItemLockRequest(ItemLockRequest other)
    : this()
  {
    this.lockItems_ = other.lockItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ItemLockRequest Clone() => new ItemLockRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<LockItem> LockItems => this.lockItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ItemLockRequest);

  [DebuggerNonUserCode]
  public bool Equals(ItemLockRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.lockItems_.Equals(other.lockItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.lockItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.lockItems_.WriteTo(output, ItemLockRequest._repeated_lockItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.lockItems_.CalculateSize(ItemLockRequest._repeated_lockItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ItemLockRequest other)
  {
    if (other == null)
      return;
    this.lockItems_.Add((IEnumerable<LockItem>) other.lockItems_);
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
        this.lockItems_.AddEntriesFrom(input, ItemLockRequest._repeated_lockItems_codec);
    }
  }
}

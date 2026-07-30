// Decompiled with JetBrains decompiler
// Type: Protos.UseRewardChestItemRequest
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

public sealed class UseRewardChestItemRequest : 
  IMessage<UseRewardChestItemRequest>,
  IMessage,
  IEquatable<UseRewardChestItemRequest>,
  IDeepCloneable<UseRewardChestItemRequest>
{
  private static readonly MessageParser<UseRewardChestItemRequest> _parser = new MessageParser<UseRewardChestItemRequest>((Func<UseRewardChestItemRequest>) (() => new UseRewardChestItemRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemsFieldNumber = 1;
  private static readonly FieldCodec<BackPackItem> _repeated_items_codec = FieldCodec.ForMessage<BackPackItem>(10U, BackPackItem.Parser);
  private readonly RepeatedField<BackPackItem> items_ = new RepeatedField<BackPackItem>();

  [DebuggerNonUserCode]
  public static MessageParser<UseRewardChestItemRequest> Parser
  {
    get => UseRewardChestItemRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => UseRewardChestItemRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public UseRewardChestItemRequest()
  {
  }

  [DebuggerNonUserCode]
  public UseRewardChestItemRequest(UseRewardChestItemRequest other)
    : this()
  {
    this.items_ = other.items_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public UseRewardChestItemRequest Clone() => new UseRewardChestItemRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<BackPackItem> Items => this.items_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as UseRewardChestItemRequest);

  [DebuggerNonUserCode]
  public bool Equals(UseRewardChestItemRequest other)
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
    this.items_.WriteTo(output, UseRewardChestItemRequest._repeated_items_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.items_.CalculateSize(UseRewardChestItemRequest._repeated_items_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(UseRewardChestItemRequest other)
  {
    if (other == null)
      return;
    this.items_.Add((IEnumerable<BackPackItem>) other.items_);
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
        this.items_.AddEntriesFrom(input, UseRewardChestItemRequest._repeated_items_codec);
    }
  }
}

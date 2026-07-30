// Decompiled with JetBrains decompiler
// Type: Protos.TimedItemRefreshResponse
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

public sealed class TimedItemRefreshResponse : 
  IMessage<TimedItemRefreshResponse>,
  IMessage,
  IEquatable<TimedItemRefreshResponse>,
  IDeepCloneable<TimedItemRefreshResponse>
{
  private static readonly MessageParser<TimedItemRefreshResponse> _parser = new MessageParser<TimedItemRefreshResponse>((Func<TimedItemRefreshResponse>) (() => new TimedItemRefreshResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ListFieldNumber = 1;
  private ItemList list_;
  public const int DelItemsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_delItems_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> delItems_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<TimedItemRefreshResponse> Parser => TimedItemRefreshResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[249];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TimedItemRefreshResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public TimedItemRefreshResponse()
  {
  }

  [DebuggerNonUserCode]
  public TimedItemRefreshResponse(TimedItemRefreshResponse other)
    : this()
  {
    this.list_ = other.list_ != null ? other.list_.Clone() : (ItemList) null;
    this.delItems_ = other.delItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TimedItemRefreshResponse Clone() => new TimedItemRefreshResponse(this);

  [DebuggerNonUserCode]
  public ItemList List
  {
    get => this.list_;
    set => this.list_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> DelItems => this.delItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TimedItemRefreshResponse);

  [DebuggerNonUserCode]
  public bool Equals(TimedItemRefreshResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.List, (object) other.List) && this.delItems_.Equals(other.delItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.list_ != null)
      num ^= this.List.GetHashCode();
    int hashCode = num ^ this.delItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.list_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.List);
    }
    this.delItems_.WriteTo(output, TimedItemRefreshResponse._repeated_delItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.list_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.List);
    int size = num + this.delItems_.CalculateSize(TimedItemRefreshResponse._repeated_delItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TimedItemRefreshResponse other)
  {
    if (other == null)
      return;
    if (other.list_ != null)
    {
      if (this.list_ == null)
        this.List = new ItemList();
      this.List.MergeFrom(other.List);
    }
    this.delItems_.Add((IEnumerable<int>) other.delItems_);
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
        case 10:
          if (this.list_ == null)
            this.List = new ItemList();
          input.ReadMessage((IMessage) this.List);
          continue;
        case 16 /*0x10*/:
        case 18:
          this.delItems_.AddEntriesFrom(input, TimedItemRefreshResponse._repeated_delItems_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

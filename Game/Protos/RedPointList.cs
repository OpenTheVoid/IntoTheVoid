// Decompiled with JetBrains decompiler
// Type: Protos.RedPointList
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

public sealed class RedPointList : 
  IMessage<RedPointList>,
  IMessage,
  IEquatable<RedPointList>,
  IDeepCloneable<RedPointList>
{
  private static readonly MessageParser<RedPointList> _parser = new MessageParser<RedPointList>((Func<RedPointList>) (() => new RedPointList()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDListFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_itemIDList_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> itemIDList_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<RedPointList> Parser => RedPointList._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RedPointList.Descriptor;
  }

  [DebuggerNonUserCode]
  public RedPointList()
  {
  }

  [DebuggerNonUserCode]
  public RedPointList(RedPointList other)
    : this()
  {
    this.itemIDList_ = other.itemIDList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RedPointList Clone() => new RedPointList(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> ItemIDList => this.itemIDList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RedPointList);

  [DebuggerNonUserCode]
  public bool Equals(RedPointList other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.itemIDList_.Equals(other.itemIDList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.itemIDList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.itemIDList_.WriteTo(output, RedPointList._repeated_itemIDList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.itemIDList_.CalculateSize(RedPointList._repeated_itemIDList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RedPointList other)
  {
    if (other == null)
      return;
    this.itemIDList_.Add((IEnumerable<int>) other.itemIDList_);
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
        this.itemIDList_.AddEntriesFrom(input, RedPointList._repeated_itemIDList_codec);
    }
  }
}

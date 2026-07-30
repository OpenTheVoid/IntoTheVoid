// Decompiled with JetBrains decompiler
// Type: Protos.PriceLadderList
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

public sealed class PriceLadderList : 
  IMessage<PriceLadderList>,
  IMessage,
  IEquatable<PriceLadderList>,
  IDeepCloneable<PriceLadderList>
{
  private static readonly MessageParser<PriceLadderList> _parser = new MessageParser<PriceLadderList>((Func<PriceLadderList>) (() => new PriceLadderList()));
  private UnknownFieldSet _unknownFields;
  public const int PriceLaddersFieldNumber = 1;
  private static readonly FieldCodec<PriceLadder> _repeated_priceLadders_codec = FieldCodec.ForMessage<PriceLadder>(10U, PriceLadder.Parser);
  private readonly RepeatedField<PriceLadder> priceLadders_ = new RepeatedField<PriceLadder>();

  [DebuggerNonUserCode]
  public static MessageParser<PriceLadderList> Parser => PriceLadderList._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PriceLadderList.Descriptor;
  }

  [DebuggerNonUserCode]
  public PriceLadderList()
  {
  }

  [DebuggerNonUserCode]
  public PriceLadderList(PriceLadderList other)
    : this()
  {
    this.priceLadders_ = other.priceLadders_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PriceLadderList Clone() => new PriceLadderList(this);

  [DebuggerNonUserCode]
  public RepeatedField<PriceLadder> PriceLadders => this.priceLadders_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PriceLadderList);

  [DebuggerNonUserCode]
  public bool Equals(PriceLadderList other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.priceLadders_.Equals(other.priceLadders_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.priceLadders_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.priceLadders_.WriteTo(output, PriceLadderList._repeated_priceLadders_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.priceLadders_.CalculateSize(PriceLadderList._repeated_priceLadders_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PriceLadderList other)
  {
    if (other == null)
      return;
    this.priceLadders_.Add((IEnumerable<PriceLadder>) other.priceLadders_);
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
        this.priceLadders_.AddEntriesFrom(input, PriceLadderList._repeated_priceLadders_codec);
    }
  }
}

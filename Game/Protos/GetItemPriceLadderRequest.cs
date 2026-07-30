// Decompiled with JetBrains decompiler
// Type: Protos.GetItemPriceLadderRequest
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

public sealed class GetItemPriceLadderRequest : 
  IMessage<GetItemPriceLadderRequest>,
  IMessage,
  IEquatable<GetItemPriceLadderRequest>,
  IDeepCloneable<GetItemPriceLadderRequest>
{
  private static readonly MessageParser<GetItemPriceLadderRequest> _parser = new MessageParser<GetItemPriceLadderRequest>((Func<GetItemPriceLadderRequest>) (() => new GetItemPriceLadderRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_itemIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> itemIDs_ = new RepeatedField<int>();
  public const int SearchRankFieldNumber = 2;
  private bool searchRank_;

  [DebuggerNonUserCode]
  public static MessageParser<GetItemPriceLadderRequest> Parser
  {
    get => GetItemPriceLadderRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => MarketReflection.Descriptor.MessageTypes[16 /*0x10*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetItemPriceLadderRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetItemPriceLadderRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetItemPriceLadderRequest(GetItemPriceLadderRequest other)
    : this()
  {
    this.itemIDs_ = other.itemIDs_.Clone();
    this.searchRank_ = other.searchRank_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetItemPriceLadderRequest Clone() => new GetItemPriceLadderRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> ItemIDs => this.itemIDs_;

  [DebuggerNonUserCode]
  public bool SearchRank
  {
    get => this.searchRank_;
    set => this.searchRank_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetItemPriceLadderRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetItemPriceLadderRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.itemIDs_.Equals(other.itemIDs_) && this.SearchRank == other.SearchRank && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.itemIDs_.GetHashCode();
    if (this.SearchRank)
      hashCode ^= this.SearchRank.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.itemIDs_.WriteTo(output, GetItemPriceLadderRequest._repeated_itemIDs_codec);
    if (this.SearchRank)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.SearchRank);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.itemIDs_.CalculateSize(GetItemPriceLadderRequest._repeated_itemIDs_codec);
    if (this.SearchRank)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetItemPriceLadderRequest other)
  {
    if (other == null)
      return;
    this.itemIDs_.Add((IEnumerable<int>) other.itemIDs_);
    if (other.SearchRank)
      this.SearchRank = other.SearchRank;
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
        case 10:
          this.itemIDs_.AddEntriesFrom(input, GetItemPriceLadderRequest._repeated_itemIDs_codec);
          continue;
        case 16 /*0x10*/:
          this.SearchRank = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

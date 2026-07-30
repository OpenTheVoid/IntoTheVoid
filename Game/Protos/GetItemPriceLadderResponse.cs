// Decompiled with JetBrains decompiler
// Type: Protos.GetItemPriceLadderResponse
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

public sealed class GetItemPriceLadderResponse : 
  IMessage<GetItemPriceLadderResponse>,
  IMessage,
  IEquatable<GetItemPriceLadderResponse>,
  IDeepCloneable<GetItemPriceLadderResponse>
{
  private static readonly MessageParser<GetItemPriceLadderResponse> _parser = new MessageParser<GetItemPriceLadderResponse>((Func<GetItemPriceLadderResponse>) (() => new GetItemPriceLadderResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PriceLadderMapFieldNumber = 1;
  private static readonly MapField<int, PriceLadderList>.Codec _map_priceLadderMap_codec = new MapField<int, PriceLadderList>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<PriceLadderList>(18U, PriceLadderList.Parser), 10U);
  private readonly MapField<int, PriceLadderList> priceLadderMap_ = new MapField<int, PriceLadderList>();

  [DebuggerNonUserCode]
  public static MessageParser<GetItemPriceLadderResponse> Parser
  {
    get => GetItemPriceLadderResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[18];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetItemPriceLadderResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetItemPriceLadderResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetItemPriceLadderResponse(GetItemPriceLadderResponse other)
    : this()
  {
    this.priceLadderMap_ = other.priceLadderMap_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetItemPriceLadderResponse Clone() => new GetItemPriceLadderResponse(this);

  [DebuggerNonUserCode]
  public MapField<int, PriceLadderList> PriceLadderMap => this.priceLadderMap_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetItemPriceLadderResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetItemPriceLadderResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.PriceLadderMap.Equals(other.PriceLadderMap) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.PriceLadderMap.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.priceLadderMap_.WriteTo(output, GetItemPriceLadderResponse._map_priceLadderMap_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.priceLadderMap_.CalculateSize(GetItemPriceLadderResponse._map_priceLadderMap_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetItemPriceLadderResponse other)
  {
    if (other == null)
      return;
    this.priceLadderMap_.Add((IDictionary<int, PriceLadderList>) other.priceLadderMap_);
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
        this.priceLadderMap_.AddEntriesFrom(input, GetItemPriceLadderResponse._map_priceLadderMap_codec);
    }
  }
}

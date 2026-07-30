// Decompiled with JetBrains decompiler
// Type: Protos.GetPersonalMarketOrderResponse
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

public sealed class GetPersonalMarketOrderResponse : 
  IMessage<GetPersonalMarketOrderResponse>,
  IMessage,
  IEquatable<GetPersonalMarketOrderResponse>,
  IDeepCloneable<GetPersonalMarketOrderResponse>
{
  private static readonly MessageParser<GetPersonalMarketOrderResponse> _parser = new MessageParser<GetPersonalMarketOrderResponse>((Func<GetPersonalMarketOrderResponse>) (() => new GetPersonalMarketOrderResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SellsFieldNumber = 1;
  private static readonly FieldCodec<MarketSell> _repeated_sells_codec = FieldCodec.ForMessage<MarketSell>(10U, MarketSell.Parser);
  private readonly RepeatedField<MarketSell> sells_ = new RepeatedField<MarketSell>();

  [DebuggerNonUserCode]
  public static MessageParser<GetPersonalMarketOrderResponse> Parser
  {
    get => GetPersonalMarketOrderResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetPersonalMarketOrderResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetPersonalMarketOrderResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetPersonalMarketOrderResponse(GetPersonalMarketOrderResponse other)
    : this()
  {
    this.sells_ = other.sells_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetPersonalMarketOrderResponse Clone() => new GetPersonalMarketOrderResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<MarketSell> Sells => this.sells_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetPersonalMarketOrderResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetPersonalMarketOrderResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.sells_.Equals(other.sells_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.sells_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.sells_.WriteTo(output, GetPersonalMarketOrderResponse._repeated_sells_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.sells_.CalculateSize(GetPersonalMarketOrderResponse._repeated_sells_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetPersonalMarketOrderResponse other)
  {
    if (other == null)
      return;
    this.sells_.Add((IEnumerable<MarketSell>) other.sells_);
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
        this.sells_.AddEntriesFrom(input, GetPersonalMarketOrderResponse._repeated_sells_codec);
    }
  }
}

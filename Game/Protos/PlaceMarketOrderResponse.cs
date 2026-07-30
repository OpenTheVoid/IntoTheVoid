// Decompiled with JetBrains decompiler
// Type: Protos.PlaceMarketOrderResponse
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

public sealed class PlaceMarketOrderResponse : 
  IMessage<PlaceMarketOrderResponse>,
  IMessage,
  IEquatable<PlaceMarketOrderResponse>,
  IDeepCloneable<PlaceMarketOrderResponse>
{
  private static readonly MessageParser<PlaceMarketOrderResponse> _parser = new MessageParser<PlaceMarketOrderResponse>((Func<PlaceMarketOrderResponse>) (() => new PlaceMarketOrderResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;
  public const int OrderFieldNumber = 2;
  private MarketSell order_;
  public const int SubmitItemsFieldNumber = 3;
  private static readonly FieldCodec<BackPackItem> _repeated_submitItems_codec = FieldCodec.ForMessage<BackPackItem>(26U, BackPackItem.Parser);
  private readonly RepeatedField<BackPackItem> submitItems_ = new RepeatedField<BackPackItem>();

  [DebuggerNonUserCode]
  public static MessageParser<PlaceMarketOrderResponse> Parser => PlaceMarketOrderResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlaceMarketOrderResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlaceMarketOrderResponse()
  {
  }

  [DebuggerNonUserCode]
  public PlaceMarketOrderResponse(PlaceMarketOrderResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.order_ = other.order_ != null ? other.order_.Clone() : (MarketSell) null;
    this.submitItems_ = other.submitItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlaceMarketOrderResponse Clone() => new PlaceMarketOrderResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public MarketSell Order
  {
    get => this.order_;
    set => this.order_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BackPackItem> SubmitItems => this.submitItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlaceMarketOrderResponse);

  [DebuggerNonUserCode]
  public bool Equals(PlaceMarketOrderResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this.Order, (object) other.Order) && this.submitItems_.Equals(other.submitItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    if (this.order_ != null)
      num ^= this.Order.GetHashCode();
    int hashCode = num ^ this.submitItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.order_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Order);
    }
    this.submitItems_.WriteTo(output, PlaceMarketOrderResponse._repeated_submitItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.order_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Order);
    int size = num + this.submitItems_.CalculateSize(PlaceMarketOrderResponse._repeated_submitItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlaceMarketOrderResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.order_ != null)
    {
      if (this.order_ == null)
        this.Order = new MarketSell();
      this.Order.MergeFrom(other.Order);
    }
    this.submitItems_.Add((IEnumerable<BackPackItem>) other.submitItems_);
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
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 18:
          if (this.order_ == null)
            this.Order = new MarketSell();
          input.ReadMessage((IMessage) this.Order);
          continue;
        case 26:
          this.submitItems_.AddEntriesFrom(input, PlaceMarketOrderResponse._repeated_submitItems_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

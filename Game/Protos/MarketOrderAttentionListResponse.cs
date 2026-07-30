// Decompiled with JetBrains decompiler
// Type: Protos.MarketOrderAttentionListResponse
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

public sealed class MarketOrderAttentionListResponse : 
  IMessage<MarketOrderAttentionListResponse>,
  IMessage,
  IEquatable<MarketOrderAttentionListResponse>,
  IDeepCloneable<MarketOrderAttentionListResponse>
{
  private static readonly MessageParser<MarketOrderAttentionListResponse> _parser = new MessageParser<MarketOrderAttentionListResponse>((Func<MarketOrderAttentionListResponse>) (() => new MarketOrderAttentionListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int OrderAttendKeysFieldNumber = 1;
  private static readonly FieldCodec<string> _repeated_orderAttendKeys_codec = FieldCodec.ForString(10U);
  private readonly RepeatedField<string> orderAttendKeys_ = new RepeatedField<string>();

  [DebuggerNonUserCode]
  public static MessageParser<MarketOrderAttentionListResponse> Parser
  {
    get => MarketOrderAttentionListResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[49];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketOrderAttentionListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketOrderAttentionListResponse()
  {
  }

  [DebuggerNonUserCode]
  public MarketOrderAttentionListResponse(MarketOrderAttentionListResponse other)
    : this()
  {
    this.orderAttendKeys_ = other.orderAttendKeys_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketOrderAttentionListResponse Clone() => new MarketOrderAttentionListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<string> OrderAttendKeys => this.orderAttendKeys_;

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as MarketOrderAttentionListResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(MarketOrderAttentionListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.orderAttendKeys_.Equals(other.orderAttendKeys_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.orderAttendKeys_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.orderAttendKeys_.WriteTo(output, MarketOrderAttentionListResponse._repeated_orderAttendKeys_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.orderAttendKeys_.CalculateSize(MarketOrderAttentionListResponse._repeated_orderAttendKeys_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketOrderAttentionListResponse other)
  {
    if (other == null)
      return;
    this.orderAttendKeys_.Add((IEnumerable<string>) other.orderAttendKeys_);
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
        this.orderAttendKeys_.AddEntriesFrom(input, MarketOrderAttentionListResponse._repeated_orderAttendKeys_codec);
    }
  }
}

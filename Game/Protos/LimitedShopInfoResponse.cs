// Decompiled with JetBrains decompiler
// Type: Protos.LimitedShopInfoResponse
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

public sealed class LimitedShopInfoResponse : 
  IMessage<LimitedShopInfoResponse>,
  IMessage,
  IEquatable<LimitedShopInfoResponse>,
  IDeepCloneable<LimitedShopInfoResponse>
{
  private static readonly MessageParser<LimitedShopInfoResponse> _parser = new MessageParser<LimitedShopInfoResponse>((Func<LimitedShopInfoResponse>) (() => new LimitedShopInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int LimitedShopsFieldNumber = 1;
  private static readonly FieldCodec<SingleShopShowInfo> _repeated_limitedShops_codec = FieldCodec.ForMessage<SingleShopShowInfo>(10U, SingleShopShowInfo.Parser);
  private readonly RepeatedField<SingleShopShowInfo> limitedShops_ = new RepeatedField<SingleShopShowInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<LimitedShopInfoResponse> Parser => LimitedShopInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[41];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LimitedShopInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public LimitedShopInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public LimitedShopInfoResponse(LimitedShopInfoResponse other)
    : this()
  {
    this.limitedShops_ = other.limitedShops_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LimitedShopInfoResponse Clone() => new LimitedShopInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<SingleShopShowInfo> LimitedShops => this.limitedShops_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LimitedShopInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(LimitedShopInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.limitedShops_.Equals(other.limitedShops_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.limitedShops_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.limitedShops_.WriteTo(output, LimitedShopInfoResponse._repeated_limitedShops_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.limitedShops_.CalculateSize(LimitedShopInfoResponse._repeated_limitedShops_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LimitedShopInfoResponse other)
  {
    if (other == null)
      return;
    this.limitedShops_.Add((IEnumerable<SingleShopShowInfo>) other.limitedShops_);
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
        this.limitedShops_.AddEntriesFrom(input, LimitedShopInfoResponse._repeated_limitedShops_codec);
    }
  }
}

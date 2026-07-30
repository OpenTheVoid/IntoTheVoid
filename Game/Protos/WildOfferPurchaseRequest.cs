// Decompiled with JetBrains decompiler
// Type: Protos.WildOfferPurchaseRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class WildOfferPurchaseRequest : 
  IMessage<WildOfferPurchaseRequest>,
  IMessage,
  IEquatable<WildOfferPurchaseRequest>,
  IDeepCloneable<WildOfferPurchaseRequest>
{
  private static readonly MessageParser<WildOfferPurchaseRequest> _parser = new MessageParser<WildOfferPurchaseRequest>((Func<WildOfferPurchaseRequest>) (() => new WildOfferPurchaseRequest()));
  private UnknownFieldSet _unknownFields;

  [DebuggerNonUserCode]
  public static MessageParser<WildOfferPurchaseRequest> Parser => WildOfferPurchaseRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[37];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WildOfferPurchaseRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public WildOfferPurchaseRequest()
  {
  }

  [DebuggerNonUserCode]
  public WildOfferPurchaseRequest(WildOfferPurchaseRequest other)
    : this()
  {
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WildOfferPurchaseRequest Clone() => new WildOfferPurchaseRequest(this);

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WildOfferPurchaseRequest);

  [DebuggerNonUserCode]
  public bool Equals(WildOfferPurchaseRequest other)
  {
    if (other == null)
      return false;
    return other == this || object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WildOfferPurchaseRequest other)
  {
    if (other == null)
      return;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    while (input.ReadTag() != 0U)
      this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
  }
}

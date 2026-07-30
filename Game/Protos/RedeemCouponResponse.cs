// Decompiled with JetBrains decompiler
// Type: Protos.RedeemCouponResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RedeemCouponResponse : 
  IMessage<RedeemCouponResponse>,
  IMessage,
  IEquatable<RedeemCouponResponse>,
  IDeepCloneable<RedeemCouponResponse>
{
  private static readonly MessageParser<RedeemCouponResponse> _parser = new MessageParser<RedeemCouponResponse>((Func<RedeemCouponResponse>) (() => new RedeemCouponResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CouponCodeFieldNumber = 1;
  private string couponCode_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<RedeemCouponResponse> Parser => RedeemCouponResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[130];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RedeemCouponResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RedeemCouponResponse()
  {
  }

  [DebuggerNonUserCode]
  public RedeemCouponResponse(RedeemCouponResponse other)
    : this()
  {
    this.couponCode_ = other.couponCode_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RedeemCouponResponse Clone() => new RedeemCouponResponse(this);

  [DebuggerNonUserCode]
  public string CouponCode
  {
    get => this.couponCode_;
    set => this.couponCode_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RedeemCouponResponse);

  [DebuggerNonUserCode]
  public bool Equals(RedeemCouponResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.CouponCode != other.CouponCode) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.CouponCode.Length != 0)
      hashCode ^= this.CouponCode.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CouponCode.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.CouponCode);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CouponCode.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.CouponCode);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RedeemCouponResponse other)
  {
    if (other == null)
      return;
    if (other.CouponCode.Length != 0)
      this.CouponCode = other.CouponCode;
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
        this.CouponCode = input.ReadString();
    }
  }
}

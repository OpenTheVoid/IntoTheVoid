// Decompiled with JetBrains decompiler
// Type: Protos.HonorPaymentVerifyRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class HonorPaymentVerifyRequest : 
  IMessage<HonorPaymentVerifyRequest>,
  IMessage,
  IEquatable<HonorPaymentVerifyRequest>,
  IDeepCloneable<HonorPaymentVerifyRequest>
{
  private static readonly MessageParser<HonorPaymentVerifyRequest> _parser = new MessageParser<HonorPaymentVerifyRequest>((Func<HonorPaymentVerifyRequest>) (() => new HonorPaymentVerifyRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PurchaseProductInfoFieldNumber = 1;
  private string purchaseProductInfo_ = "";
  public const int PurchaseProductInfoSignatureFieldNumber = 2;
  private string purchaseProductInfoSignature_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<HonorPaymentVerifyRequest> Parser
  {
    get => HonorPaymentVerifyRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => HonorPaymentVerifyRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public HonorPaymentVerifyRequest()
  {
  }

  [DebuggerNonUserCode]
  public HonorPaymentVerifyRequest(HonorPaymentVerifyRequest other)
    : this()
  {
    this.purchaseProductInfo_ = other.purchaseProductInfo_;
    this.purchaseProductInfoSignature_ = other.purchaseProductInfoSignature_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public HonorPaymentVerifyRequest Clone() => new HonorPaymentVerifyRequest(this);

  [DebuggerNonUserCode]
  public string PurchaseProductInfo
  {
    get => this.purchaseProductInfo_;
    set
    {
      this.purchaseProductInfo_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
    }
  }

  [DebuggerNonUserCode]
  public string PurchaseProductInfoSignature
  {
    get => this.purchaseProductInfoSignature_;
    set
    {
      this.purchaseProductInfoSignature_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
    }
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as HonorPaymentVerifyRequest);

  [DebuggerNonUserCode]
  public bool Equals(HonorPaymentVerifyRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PurchaseProductInfo != other.PurchaseProductInfo) && !(this.PurchaseProductInfoSignature != other.PurchaseProductInfoSignature) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PurchaseProductInfo.Length != 0)
      hashCode ^= this.PurchaseProductInfo.GetHashCode();
    if (this.PurchaseProductInfoSignature.Length != 0)
      hashCode ^= this.PurchaseProductInfoSignature.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.PurchaseProductInfo.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.PurchaseProductInfo);
    }
    if (this.PurchaseProductInfoSignature.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.PurchaseProductInfoSignature);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PurchaseProductInfo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PurchaseProductInfo);
    if (this.PurchaseProductInfoSignature.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PurchaseProductInfoSignature);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(HonorPaymentVerifyRequest other)
  {
    if (other == null)
      return;
    if (other.PurchaseProductInfo.Length != 0)
      this.PurchaseProductInfo = other.PurchaseProductInfo;
    if (other.PurchaseProductInfoSignature.Length != 0)
      this.PurchaseProductInfoSignature = other.PurchaseProductInfoSignature;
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
          this.PurchaseProductInfo = input.ReadString();
          continue;
        case 18:
          this.PurchaseProductInfoSignature = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

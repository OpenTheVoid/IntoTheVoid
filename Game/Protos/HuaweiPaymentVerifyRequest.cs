// Decompiled with JetBrains decompiler
// Type: Protos.HuaweiPaymentVerifyRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class HuaweiPaymentVerifyRequest : 
  IMessage<HuaweiPaymentVerifyRequest>,
  IMessage,
  IEquatable<HuaweiPaymentVerifyRequest>,
  IDeepCloneable<HuaweiPaymentVerifyRequest>
{
  private static readonly MessageParser<HuaweiPaymentVerifyRequest> _parser = new MessageParser<HuaweiPaymentVerifyRequest>((Func<HuaweiPaymentVerifyRequest>) (() => new HuaweiPaymentVerifyRequest()));
  private UnknownFieldSet _unknownFields;
  public const int InAppPurchaseDataFieldNumber = 1;
  private string inAppPurchaseData_ = "";
  public const int InAppPurchaseDataSignatureFieldNumber = 2;
  private string inAppPurchaseDataSignature_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<HuaweiPaymentVerifyRequest> Parser
  {
    get => HuaweiPaymentVerifyRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => HuaweiPaymentVerifyRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public HuaweiPaymentVerifyRequest()
  {
  }

  [DebuggerNonUserCode]
  public HuaweiPaymentVerifyRequest(HuaweiPaymentVerifyRequest other)
    : this()
  {
    this.inAppPurchaseData_ = other.inAppPurchaseData_;
    this.inAppPurchaseDataSignature_ = other.inAppPurchaseDataSignature_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public HuaweiPaymentVerifyRequest Clone() => new HuaweiPaymentVerifyRequest(this);

  [DebuggerNonUserCode]
  public string InAppPurchaseData
  {
    get => this.inAppPurchaseData_;
    set => this.inAppPurchaseData_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string InAppPurchaseDataSignature
  {
    get => this.inAppPurchaseDataSignature_;
    set
    {
      this.inAppPurchaseDataSignature_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
    }
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as HuaweiPaymentVerifyRequest);

  [DebuggerNonUserCode]
  public bool Equals(HuaweiPaymentVerifyRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.InAppPurchaseData != other.InAppPurchaseData) && !(this.InAppPurchaseDataSignature != other.InAppPurchaseDataSignature) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.InAppPurchaseData.Length != 0)
      hashCode ^= this.InAppPurchaseData.GetHashCode();
    if (this.InAppPurchaseDataSignature.Length != 0)
      hashCode ^= this.InAppPurchaseDataSignature.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.InAppPurchaseData.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.InAppPurchaseData);
    }
    if (this.InAppPurchaseDataSignature.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.InAppPurchaseDataSignature);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.InAppPurchaseData.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.InAppPurchaseData);
    if (this.InAppPurchaseDataSignature.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.InAppPurchaseDataSignature);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(HuaweiPaymentVerifyRequest other)
  {
    if (other == null)
      return;
    if (other.InAppPurchaseData.Length != 0)
      this.InAppPurchaseData = other.InAppPurchaseData;
    if (other.InAppPurchaseDataSignature.Length != 0)
      this.InAppPurchaseDataSignature = other.InAppPurchaseDataSignature;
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
          this.InAppPurchaseData = input.ReadString();
          continue;
        case 18:
          this.InAppPurchaseDataSignature = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

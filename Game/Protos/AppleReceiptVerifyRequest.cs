// Decompiled with JetBrains decompiler
// Type: Protos.AppleReceiptVerifyRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class AppleReceiptVerifyRequest : 
  IMessage<AppleReceiptVerifyRequest>,
  IMessage,
  IEquatable<AppleReceiptVerifyRequest>,
  IDeepCloneable<AppleReceiptVerifyRequest>
{
  private static readonly MessageParser<AppleReceiptVerifyRequest> _parser = new MessageParser<AppleReceiptVerifyRequest>((Func<AppleReceiptVerifyRequest>) (() => new AppleReceiptVerifyRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ReceiptFieldNumber = 1;
  private string receipt_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<AppleReceiptVerifyRequest> Parser
  {
    get => AppleReceiptVerifyRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AppleReceiptVerifyRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public AppleReceiptVerifyRequest()
  {
  }

  [DebuggerNonUserCode]
  public AppleReceiptVerifyRequest(AppleReceiptVerifyRequest other)
    : this()
  {
    this.receipt_ = other.receipt_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AppleReceiptVerifyRequest Clone() => new AppleReceiptVerifyRequest(this);

  [DebuggerNonUserCode]
  public string Receipt
  {
    get => this.receipt_;
    set => this.receipt_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AppleReceiptVerifyRequest);

  [DebuggerNonUserCode]
  public bool Equals(AppleReceiptVerifyRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Receipt != other.Receipt) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Receipt.Length != 0)
      hashCode ^= this.Receipt.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Receipt.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Receipt);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Receipt.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Receipt);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AppleReceiptVerifyRequest other)
  {
    if (other == null)
      return;
    if (other.Receipt.Length != 0)
      this.Receipt = other.Receipt;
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
        this.Receipt = input.ReadString();
    }
  }
}

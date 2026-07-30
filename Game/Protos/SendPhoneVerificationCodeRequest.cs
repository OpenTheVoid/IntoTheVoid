// Decompiled with JetBrains decompiler
// Type: Protos.SendPhoneVerificationCodeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SendPhoneVerificationCodeRequest : 
  IMessage<SendPhoneVerificationCodeRequest>,
  IMessage,
  IEquatable<SendPhoneVerificationCodeRequest>,
  IDeepCloneable<SendPhoneVerificationCodeRequest>
{
  private static readonly MessageParser<SendPhoneVerificationCodeRequest> _parser = new MessageParser<SendPhoneVerificationCodeRequest>((Func<SendPhoneVerificationCodeRequest>) (() => new SendPhoneVerificationCodeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PhoneNumberFieldNumber = 1;
  private string phoneNumber_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SendPhoneVerificationCodeRequest> Parser
  {
    get => SendPhoneVerificationCodeRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[89];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SendPhoneVerificationCodeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SendPhoneVerificationCodeRequest()
  {
  }

  [DebuggerNonUserCode]
  public SendPhoneVerificationCodeRequest(SendPhoneVerificationCodeRequest other)
    : this()
  {
    this.phoneNumber_ = other.phoneNumber_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SendPhoneVerificationCodeRequest Clone() => new SendPhoneVerificationCodeRequest(this);

  [DebuggerNonUserCode]
  public string PhoneNumber
  {
    get => this.phoneNumber_;
    set => this.phoneNumber_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as SendPhoneVerificationCodeRequest);
  }

  [DebuggerNonUserCode]
  public bool Equals(SendPhoneVerificationCodeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PhoneNumber != other.PhoneNumber) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PhoneNumber.Length != 0)
      hashCode ^= this.PhoneNumber.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.PhoneNumber.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.PhoneNumber);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PhoneNumber.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PhoneNumber);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SendPhoneVerificationCodeRequest other)
  {
    if (other == null)
      return;
    if (other.PhoneNumber.Length != 0)
      this.PhoneNumber = other.PhoneNumber;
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
        this.PhoneNumber = input.ReadString();
    }
  }
}

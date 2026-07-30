// Decompiled with JetBrains decompiler
// Type: Protos.BindPhoneNumberResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BindPhoneNumberResponse : 
  IMessage<BindPhoneNumberResponse>,
  IMessage,
  IEquatable<BindPhoneNumberResponse>,
  IDeepCloneable<BindPhoneNumberResponse>
{
  private static readonly MessageParser<BindPhoneNumberResponse> _parser = new MessageParser<BindPhoneNumberResponse>((Func<BindPhoneNumberResponse>) (() => new BindPhoneNumberResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PhoneNumberFieldNumber = 1;
  private string phoneNumber_ = "";
  public const int MonthlyVerifyTimeFieldNumber = 2;
  private long monthlyVerifyTime_;

  [DebuggerNonUserCode]
  public static MessageParser<BindPhoneNumberResponse> Parser => BindPhoneNumberResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[94];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BindPhoneNumberResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BindPhoneNumberResponse()
  {
  }

  [DebuggerNonUserCode]
  public BindPhoneNumberResponse(BindPhoneNumberResponse other)
    : this()
  {
    this.phoneNumber_ = other.phoneNumber_;
    this.monthlyVerifyTime_ = other.monthlyVerifyTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BindPhoneNumberResponse Clone() => new BindPhoneNumberResponse(this);

  [DebuggerNonUserCode]
  public string PhoneNumber
  {
    get => this.phoneNumber_;
    set => this.phoneNumber_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public long MonthlyVerifyTime
  {
    get => this.monthlyVerifyTime_;
    set => this.monthlyVerifyTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BindPhoneNumberResponse);

  [DebuggerNonUserCode]
  public bool Equals(BindPhoneNumberResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PhoneNumber != other.PhoneNumber) && this.MonthlyVerifyTime == other.MonthlyVerifyTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PhoneNumber.Length != 0)
      hashCode ^= this.PhoneNumber.GetHashCode();
    if (this.MonthlyVerifyTime != 0L)
      hashCode ^= this.MonthlyVerifyTime.GetHashCode();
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
    if (this.MonthlyVerifyTime != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.MonthlyVerifyTime);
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
    if (this.MonthlyVerifyTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.MonthlyVerifyTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BindPhoneNumberResponse other)
  {
    if (other == null)
      return;
    if (other.PhoneNumber.Length != 0)
      this.PhoneNumber = other.PhoneNumber;
    if (other.MonthlyVerifyTime != 0L)
      this.MonthlyVerifyTime = other.MonthlyVerifyTime;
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
          this.PhoneNumber = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.MonthlyVerifyTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.UnBindPhoneNumberRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class UnBindPhoneNumberRequest : 
  IMessage<UnBindPhoneNumberRequest>,
  IMessage,
  IEquatable<UnBindPhoneNumberRequest>,
  IDeepCloneable<UnBindPhoneNumberRequest>
{
  private static readonly MessageParser<UnBindPhoneNumberRequest> _parser = new MessageParser<UnBindPhoneNumberRequest>((Func<UnBindPhoneNumberRequest>) (() => new UnBindPhoneNumberRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PhoneNumberFieldNumber = 1;
  private string phoneNumber_ = "";
  public const int CodeFieldNumber = 2;
  private string code_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<UnBindPhoneNumberRequest> Parser => UnBindPhoneNumberRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[95];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => UnBindPhoneNumberRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public UnBindPhoneNumberRequest()
  {
  }

  [DebuggerNonUserCode]
  public UnBindPhoneNumberRequest(UnBindPhoneNumberRequest other)
    : this()
  {
    this.phoneNumber_ = other.phoneNumber_;
    this.code_ = other.code_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public UnBindPhoneNumberRequest Clone() => new UnBindPhoneNumberRequest(this);

  [DebuggerNonUserCode]
  public string PhoneNumber
  {
    get => this.phoneNumber_;
    set => this.phoneNumber_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Code
  {
    get => this.code_;
    set => this.code_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as UnBindPhoneNumberRequest);

  [DebuggerNonUserCode]
  public bool Equals(UnBindPhoneNumberRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PhoneNumber != other.PhoneNumber) && !(this.Code != other.Code) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PhoneNumber.Length != 0)
      hashCode ^= this.PhoneNumber.GetHashCode();
    if (this.Code.Length != 0)
      hashCode ^= this.Code.GetHashCode();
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
    if (this.Code.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Code);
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
    if (this.Code.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Code);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(UnBindPhoneNumberRequest other)
  {
    if (other == null)
      return;
    if (other.PhoneNumber.Length != 0)
      this.PhoneNumber = other.PhoneNumber;
    if (other.Code.Length != 0)
      this.Code = other.Code;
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
        case 18:
          this.Code = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

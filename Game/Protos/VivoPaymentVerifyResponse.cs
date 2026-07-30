// Decompiled with JetBrains decompiler
// Type: Protos.VivoPaymentVerifyResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class VivoPaymentVerifyResponse : 
  IMessage<VivoPaymentVerifyResponse>,
  IMessage,
  IEquatable<VivoPaymentVerifyResponse>,
  IDeepCloneable<VivoPaymentVerifyResponse>
{
  private static readonly MessageParser<VivoPaymentVerifyResponse> _parser = new MessageParser<VivoPaymentVerifyResponse>((Func<VivoPaymentVerifyResponse>) (() => new VivoPaymentVerifyResponse()));
  private UnknownFieldSet _unknownFields;
  public const int OutOrderNoFieldNumber = 1;
  private string outOrderNo_ = "";
  public const int ExtInfoFieldNumber = 2;
  private string extInfo_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<VivoPaymentVerifyResponse> Parser
  {
    get => VivoPaymentVerifyResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => VivoPaymentVerifyResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public VivoPaymentVerifyResponse()
  {
  }

  [DebuggerNonUserCode]
  public VivoPaymentVerifyResponse(VivoPaymentVerifyResponse other)
    : this()
  {
    this.outOrderNo_ = other.outOrderNo_;
    this.extInfo_ = other.extInfo_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public VivoPaymentVerifyResponse Clone() => new VivoPaymentVerifyResponse(this);

  [DebuggerNonUserCode]
  public string OutOrderNo
  {
    get => this.outOrderNo_;
    set => this.outOrderNo_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string ExtInfo
  {
    get => this.extInfo_;
    set => this.extInfo_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as VivoPaymentVerifyResponse);

  [DebuggerNonUserCode]
  public bool Equals(VivoPaymentVerifyResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.OutOrderNo != other.OutOrderNo) && !(this.ExtInfo != other.ExtInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.OutOrderNo.Length != 0)
      hashCode ^= this.OutOrderNo.GetHashCode();
    if (this.ExtInfo.Length != 0)
      hashCode ^= this.ExtInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.OutOrderNo.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.OutOrderNo);
    }
    if (this.ExtInfo.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.ExtInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.OutOrderNo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.OutOrderNo);
    if (this.ExtInfo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ExtInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(VivoPaymentVerifyResponse other)
  {
    if (other == null)
      return;
    if (other.OutOrderNo.Length != 0)
      this.OutOrderNo = other.OutOrderNo;
    if (other.ExtInfo.Length != 0)
      this.ExtInfo = other.ExtInfo;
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
          this.OutOrderNo = input.ReadString();
          continue;
        case 18:
          this.ExtInfo = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

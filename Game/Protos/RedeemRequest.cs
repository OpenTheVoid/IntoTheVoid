// Decompiled with JetBrains decompiler
// Type: Protos.RedeemRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RedeemRequest : 
  IMessage<RedeemRequest>,
  IMessage,
  IEquatable<RedeemRequest>,
  IDeepCloneable<RedeemRequest>
{
  private static readonly MessageParser<RedeemRequest> _parser = new MessageParser<RedeemRequest>((Func<RedeemRequest>) (() => new RedeemRequest()));
  private UnknownFieldSet _unknownFields;
  public const int CodeFieldNumber = 1;
  private string code_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<RedeemRequest> Parser => RedeemRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[222];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RedeemRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RedeemRequest()
  {
  }

  [DebuggerNonUserCode]
  public RedeemRequest(RedeemRequest other)
    : this()
  {
    this.code_ = other.code_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RedeemRequest Clone() => new RedeemRequest(this);

  [DebuggerNonUserCode]
  public string Code
  {
    get => this.code_;
    set => this.code_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RedeemRequest);

  [DebuggerNonUserCode]
  public bool Equals(RedeemRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Code != other.Code) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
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
    if (this.Code.Length != 0)
    {
      output.WriteRawTag((byte) 10);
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
    if (this.Code.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Code);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RedeemRequest other)
  {
    if (other == null)
      return;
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
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Code = input.ReadString();
    }
  }
}

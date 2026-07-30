// Decompiled with JetBrains decompiler
// Type: Protos.GetPhoneNumberBindRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetPhoneNumberBindRewardRequest : 
  IMessage<GetPhoneNumberBindRewardRequest>,
  IMessage,
  IEquatable<GetPhoneNumberBindRewardRequest>,
  IDeepCloneable<GetPhoneNumberBindRewardRequest>
{
  private static readonly MessageParser<GetPhoneNumberBindRewardRequest> _parser = new MessageParser<GetPhoneNumberBindRewardRequest>((Func<GetPhoneNumberBindRewardRequest>) (() => new GetPhoneNumberBindRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private int type_;

  [DebuggerNonUserCode]
  public static MessageParser<GetPhoneNumberBindRewardRequest> Parser
  {
    get => GetPhoneNumberBindRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[97];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetPhoneNumberBindRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetPhoneNumberBindRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetPhoneNumberBindRewardRequest(GetPhoneNumberBindRewardRequest other)
    : this()
  {
    this.type_ = other.type_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetPhoneNumberBindRewardRequest Clone() => new GetPhoneNumberBindRewardRequest(this);

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as GetPhoneNumberBindRewardRequest);
  }

  [DebuggerNonUserCode]
  public bool Equals(GetPhoneNumberBindRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Type != 0)
      hashCode ^= this.Type.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Type);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Type != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetPhoneNumberBindRewardRequest other)
  {
    if (other == null)
      return;
    if (other.Type != 0)
      this.Type = other.Type;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Type = input.ReadInt32();
    }
  }
}

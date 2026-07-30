// Decompiled with JetBrains decompiler
// Type: Protos.MarketOrderUnfollowResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MarketOrderUnfollowResponse : 
  IMessage<MarketOrderUnfollowResponse>,
  IMessage,
  IEquatable<MarketOrderUnfollowResponse>,
  IDeepCloneable<MarketOrderUnfollowResponse>
{
  private static readonly MessageParser<MarketOrderUnfollowResponse> _parser = new MessageParser<MarketOrderUnfollowResponse>((Func<MarketOrderUnfollowResponse>) (() => new MarketOrderUnfollowResponse()));
  private UnknownFieldSet _unknownFields;
  public const int OrderAttendKeyFieldNumber = 1;
  private string orderAttendKey_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<MarketOrderUnfollowResponse> Parser
  {
    get => MarketOrderUnfollowResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[53];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketOrderUnfollowResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketOrderUnfollowResponse()
  {
  }

  [DebuggerNonUserCode]
  public MarketOrderUnfollowResponse(MarketOrderUnfollowResponse other)
    : this()
  {
    this.orderAttendKey_ = other.orderAttendKey_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketOrderUnfollowResponse Clone() => new MarketOrderUnfollowResponse(this);

  [DebuggerNonUserCode]
  public string OrderAttendKey
  {
    get => this.orderAttendKey_;
    set => this.orderAttendKey_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketOrderUnfollowResponse);

  [DebuggerNonUserCode]
  public bool Equals(MarketOrderUnfollowResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.OrderAttendKey != other.OrderAttendKey) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.OrderAttendKey.Length != 0)
      hashCode ^= this.OrderAttendKey.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.OrderAttendKey.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.OrderAttendKey);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.OrderAttendKey.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.OrderAttendKey);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketOrderUnfollowResponse other)
  {
    if (other == null)
      return;
    if (other.OrderAttendKey.Length != 0)
      this.OrderAttendKey = other.OrderAttendKey;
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
        this.OrderAttendKey = input.ReadString();
    }
  }
}

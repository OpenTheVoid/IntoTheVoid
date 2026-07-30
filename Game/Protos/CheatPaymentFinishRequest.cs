// Decompiled with JetBrains decompiler
// Type: Protos.CheatPaymentFinishRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatPaymentFinishRequest : 
  IMessage<CheatPaymentFinishRequest>,
  IMessage,
  IEquatable<CheatPaymentFinishRequest>,
  IDeepCloneable<CheatPaymentFinishRequest>
{
  private static readonly MessageParser<CheatPaymentFinishRequest> _parser = new MessageParser<CheatPaymentFinishRequest>((Func<CheatPaymentFinishRequest>) (() => new CheatPaymentFinishRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ShopIDFieldNumber = 1;
  private int shopID_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatPaymentFinishRequest> Parser
  {
    get => CheatPaymentFinishRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[53];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatPaymentFinishRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatPaymentFinishRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatPaymentFinishRequest(CheatPaymentFinishRequest other)
    : this()
  {
    this.shopID_ = other.shopID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatPaymentFinishRequest Clone() => new CheatPaymentFinishRequest(this);

  [DebuggerNonUserCode]
  public int ShopID
  {
    get => this.shopID_;
    set => this.shopID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatPaymentFinishRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatPaymentFinishRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ShopID == other.ShopID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ShopID != 0)
      hashCode ^= this.ShopID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ShopID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ShopID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ShopID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ShopID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatPaymentFinishRequest other)
  {
    if (other == null)
      return;
    if (other.ShopID != 0)
      this.ShopID = other.ShopID;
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
        this.ShopID = input.ReadInt32();
    }
  }
}

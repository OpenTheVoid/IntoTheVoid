// Decompiled with JetBrains decompiler
// Type: Protos.RivenShopInfoRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RivenShopInfoRequest : 
  IMessage<RivenShopInfoRequest>,
  IMessage,
  IEquatable<RivenShopInfoRequest>,
  IDeepCloneable<RivenShopInfoRequest>
{
  private static readonly MessageParser<RivenShopInfoRequest> _parser = new MessageParser<RivenShopInfoRequest>((Func<RivenShopInfoRequest>) (() => new RivenShopInfoRequest()));
  private UnknownFieldSet _unknownFields;

  [DebuggerNonUserCode]
  public static MessageParser<RivenShopInfoRequest> Parser => RivenShopInfoRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => EventReflection.Descriptor.MessageTypes[31 /*0x1F*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RivenShopInfoRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RivenShopInfoRequest()
  {
  }

  [DebuggerNonUserCode]
  public RivenShopInfoRequest(RivenShopInfoRequest other)
    : this()
  {
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RivenShopInfoRequest Clone() => new RivenShopInfoRequest(this);

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RivenShopInfoRequest);

  [DebuggerNonUserCode]
  public bool Equals(RivenShopInfoRequest other)
  {
    if (other == null)
      return false;
    return other == this || object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RivenShopInfoRequest other)
  {
    if (other == null)
      return;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    while (input.ReadTag() != 0U)
      this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
  }
}

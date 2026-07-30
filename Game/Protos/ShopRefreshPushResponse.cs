// Decompiled with JetBrains decompiler
// Type: Protos.ShopRefreshPushResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ShopRefreshPushResponse : 
  IMessage<ShopRefreshPushResponse>,
  IMessage,
  IEquatable<ShopRefreshPushResponse>,
  IDeepCloneable<ShopRefreshPushResponse>
{
  private static readonly MessageParser<ShopRefreshPushResponse> _parser = new MessageParser<ShopRefreshPushResponse>((Func<ShopRefreshPushResponse>) (() => new ShopRefreshPushResponse()));
  private UnknownFieldSet _unknownFields;

  [DebuggerNonUserCode]
  public static MessageParser<ShopRefreshPushResponse> Parser => ShopRefreshPushResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[33];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShopRefreshPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShopRefreshPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public ShopRefreshPushResponse(ShopRefreshPushResponse other)
    : this()
  {
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShopRefreshPushResponse Clone() => new ShopRefreshPushResponse(this);

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShopRefreshPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(ShopRefreshPushResponse other)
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
  public void MergeFrom(ShopRefreshPushResponse other)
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

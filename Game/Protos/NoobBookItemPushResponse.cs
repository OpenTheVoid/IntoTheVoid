// Decompiled with JetBrains decompiler
// Type: Protos.NoobBookItemPushResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class NoobBookItemPushResponse : 
  IMessage<NoobBookItemPushResponse>,
  IMessage,
  IEquatable<NoobBookItemPushResponse>,
  IDeepCloneable<NoobBookItemPushResponse>
{
  private static readonly MessageParser<NoobBookItemPushResponse> _parser = new MessageParser<NoobBookItemPushResponse>((Func<NoobBookItemPushResponse>) (() => new NoobBookItemPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int NoobBookItemFieldNumber = 1;
  private NoobBookItem noobBookItem_;

  [DebuggerNonUserCode]
  public static MessageParser<NoobBookItemPushResponse> Parser => NoobBookItemPushResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[25];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NoobBookItemPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public NoobBookItemPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public NoobBookItemPushResponse(NoobBookItemPushResponse other)
    : this()
  {
    this.noobBookItem_ = other.noobBookItem_ != null ? other.noobBookItem_.Clone() : (NoobBookItem) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NoobBookItemPushResponse Clone() => new NoobBookItemPushResponse(this);

  [DebuggerNonUserCode]
  public NoobBookItem NoobBookItem
  {
    get => this.noobBookItem_;
    set => this.noobBookItem_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NoobBookItemPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(NoobBookItemPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.NoobBookItem, (object) other.NoobBookItem) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.noobBookItem_ != null)
      hashCode ^= this.NoobBookItem.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.noobBookItem_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.NoobBookItem);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.noobBookItem_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.NoobBookItem);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NoobBookItemPushResponse other)
  {
    if (other == null)
      return;
    if (other.noobBookItem_ != null)
    {
      if (this.noobBookItem_ == null)
        this.NoobBookItem = new NoobBookItem();
      this.NoobBookItem.MergeFrom(other.NoobBookItem);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.noobBookItem_ == null)
          this.NoobBookItem = new NoobBookItem();
        input.ReadMessage((IMessage) this.NoobBookItem);
      }
    }
  }
}

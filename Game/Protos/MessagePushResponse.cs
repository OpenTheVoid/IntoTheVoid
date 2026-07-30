// Decompiled with JetBrains decompiler
// Type: Protos.MessagePushResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MessagePushResponse : 
  IMessage<MessagePushResponse>,
  IMessage,
  IEquatable<MessagePushResponse>,
  IDeepCloneable<MessagePushResponse>
{
  private static readonly MessageParser<MessagePushResponse> _parser = new MessageParser<MessagePushResponse>((Func<MessagePushResponse>) (() => new MessagePushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MessageFieldNumber = 1;
  private ChatMessage message_;

  [DebuggerNonUserCode]
  public static MessageParser<MessagePushResponse> Parser => MessagePushResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MessagePushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MessagePushResponse()
  {
  }

  [DebuggerNonUserCode]
  public MessagePushResponse(MessagePushResponse other)
    : this()
  {
    this.message_ = other.message_ != null ? other.message_.Clone() : (ChatMessage) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MessagePushResponse Clone() => new MessagePushResponse(this);

  [DebuggerNonUserCode]
  public ChatMessage Message
  {
    get => this.message_;
    set => this.message_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MessagePushResponse);

  [DebuggerNonUserCode]
  public bool Equals(MessagePushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Message, (object) other.Message) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.message_ != null)
      hashCode ^= this.Message.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.message_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Message);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.message_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Message);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MessagePushResponse other)
  {
    if (other == null)
      return;
    if (other.message_ != null)
    {
      if (this.message_ == null)
        this.Message = new ChatMessage();
      this.Message.MergeFrom(other.Message);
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
        if (this.message_ == null)
          this.Message = new ChatMessage();
        input.ReadMessage((IMessage) this.Message);
      }
    }
  }
}

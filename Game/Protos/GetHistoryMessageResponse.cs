// Decompiled with JetBrains decompiler
// Type: Protos.GetHistoryMessageResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetHistoryMessageResponse : 
  IMessage<GetHistoryMessageResponse>,
  IMessage,
  IEquatable<GetHistoryMessageResponse>,
  IDeepCloneable<GetHistoryMessageResponse>
{
  private static readonly MessageParser<GetHistoryMessageResponse> _parser = new MessageParser<GetHistoryMessageResponse>((Func<GetHistoryMessageResponse>) (() => new GetHistoryMessageResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MessagesFieldNumber = 1;
  private static readonly FieldCodec<ChatMessage> _repeated_messages_codec = FieldCodec.ForMessage<ChatMessage>(10U, ChatMessage.Parser);
  private readonly RepeatedField<ChatMessage> messages_ = new RepeatedField<ChatMessage>();

  [DebuggerNonUserCode]
  public static MessageParser<GetHistoryMessageResponse> Parser
  {
    get => GetHistoryMessageResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetHistoryMessageResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetHistoryMessageResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetHistoryMessageResponse(GetHistoryMessageResponse other)
    : this()
  {
    this.messages_ = other.messages_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetHistoryMessageResponse Clone() => new GetHistoryMessageResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ChatMessage> Messages => this.messages_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetHistoryMessageResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetHistoryMessageResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.messages_.Equals(other.messages_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.messages_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.messages_.WriteTo(output, GetHistoryMessageResponse._repeated_messages_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.messages_.CalculateSize(GetHistoryMessageResponse._repeated_messages_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetHistoryMessageResponse other)
  {
    if (other == null)
      return;
    this.messages_.Add((IEnumerable<ChatMessage>) other.messages_);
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
        this.messages_.AddEntriesFrom(input, GetHistoryMessageResponse._repeated_messages_codec);
    }
  }
}

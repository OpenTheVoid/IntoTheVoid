// Decompiled with JetBrains decompiler
// Type: Protos.EventSingCheckInfoResponse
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

public sealed class EventSingCheckInfoResponse : 
  IMessage<EventSingCheckInfoResponse>,
  IMessage,
  IEquatable<EventSingCheckInfoResponse>,
  IDeepCloneable<EventSingCheckInfoResponse>
{
  private static readonly MessageParser<EventSingCheckInfoResponse> _parser = new MessageParser<EventSingCheckInfoResponse>((Func<EventSingCheckInfoResponse>) (() => new EventSingCheckInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SingEventsFieldNumber = 1;
  private static readonly FieldCodec<SingEventInfo> _repeated_singEvents_codec = FieldCodec.ForMessage<SingEventInfo>(10U, SingEventInfo.Parser);
  private readonly RepeatedField<SingEventInfo> singEvents_ = new RepeatedField<SingEventInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<EventSingCheckInfoResponse> Parser
  {
    get => EventSingCheckInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => EventReflection.Descriptor.MessageTypes[48 /*0x30*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventSingCheckInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventSingCheckInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public EventSingCheckInfoResponse(EventSingCheckInfoResponse other)
    : this()
  {
    this.singEvents_ = other.singEvents_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventSingCheckInfoResponse Clone() => new EventSingCheckInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<SingEventInfo> SingEvents => this.singEvents_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventSingCheckInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(EventSingCheckInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.singEvents_.Equals(other.singEvents_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.singEvents_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.singEvents_.WriteTo(output, EventSingCheckInfoResponse._repeated_singEvents_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.singEvents_.CalculateSize(EventSingCheckInfoResponse._repeated_singEvents_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventSingCheckInfoResponse other)
  {
    if (other == null)
      return;
    this.singEvents_.Add((IEnumerable<SingEventInfo>) other.singEvents_);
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
        this.singEvents_.AddEntriesFrom(input, EventSingCheckInfoResponse._repeated_singEvents_codec);
    }
  }
}

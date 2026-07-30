// Decompiled with JetBrains decompiler
// Type: Protos.EventListResponse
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

public sealed class EventListResponse : 
  IMessage<EventListResponse>,
  IMessage,
  IEquatable<EventListResponse>,
  IDeepCloneable<EventListResponse>
{
  private static readonly MessageParser<EventListResponse> _parser = new MessageParser<EventListResponse>((Func<EventListResponse>) (() => new EventListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int EventListFieldNumber = 1;
  private static readonly FieldCodec<EventItem> _repeated_eventList_codec = FieldCodec.ForMessage<EventItem>(10U, EventItem.Parser);
  private readonly RepeatedField<EventItem> eventList_ = new RepeatedField<EventItem>();

  [DebuggerNonUserCode]
  public static MessageParser<EventListResponse> Parser => EventListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventListResponse()
  {
  }

  [DebuggerNonUserCode]
  public EventListResponse(EventListResponse other)
    : this()
  {
    this.eventList_ = other.eventList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventListResponse Clone() => new EventListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<EventItem> EventList => this.eventList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventListResponse);

  [DebuggerNonUserCode]
  public bool Equals(EventListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.eventList_.Equals(other.eventList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.eventList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.eventList_.WriteTo(output, EventListResponse._repeated_eventList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.eventList_.CalculateSize(EventListResponse._repeated_eventList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventListResponse other)
  {
    if (other == null)
      return;
    this.eventList_.Add((IEnumerable<EventItem>) other.eventList_);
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
        this.eventList_.AddEntriesFrom(input, EventListResponse._repeated_eventList_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.EventRedPointRefreshCheckRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EventRedPointRefreshCheckRequest : 
  IMessage<EventRedPointRefreshCheckRequest>,
  IMessage,
  IEquatable<EventRedPointRefreshCheckRequest>,
  IDeepCloneable<EventRedPointRefreshCheckRequest>
{
  private static readonly MessageParser<EventRedPointRefreshCheckRequest> _parser = new MessageParser<EventRedPointRefreshCheckRequest>((Func<EventRedPointRefreshCheckRequest>) (() => new EventRedPointRefreshCheckRequest()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;

  [DebuggerNonUserCode]
  public static MessageParser<EventRedPointRefreshCheckRequest> Parser
  {
    get => EventRedPointRefreshCheckRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[85];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventRedPointRefreshCheckRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventRedPointRefreshCheckRequest()
  {
  }

  [DebuggerNonUserCode]
  public EventRedPointRefreshCheckRequest(EventRedPointRefreshCheckRequest other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventRedPointRefreshCheckRequest Clone() => new EventRedPointRefreshCheckRequest(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as EventRedPointRefreshCheckRequest);
  }

  [DebuggerNonUserCode]
  public bool Equals(EventRedPointRefreshCheckRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.EventID != 0)
      hashCode ^= this.EventID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.EventID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventRedPointRefreshCheckRequest other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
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
        this.EventID = input.ReadInt32();
    }
  }
}

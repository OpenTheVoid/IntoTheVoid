// Decompiled with JetBrains decompiler
// Type: Protos.EventMilestoneInfoResponse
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

public sealed class EventMilestoneInfoResponse : 
  IMessage<EventMilestoneInfoResponse>,
  IMessage,
  IEquatable<EventMilestoneInfoResponse>,
  IDeepCloneable<EventMilestoneInfoResponse>
{
  private static readonly MessageParser<EventMilestoneInfoResponse> _parser = new MessageParser<EventMilestoneInfoResponse>((Func<EventMilestoneInfoResponse>) (() => new EventMilestoneInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InfosFieldNumber = 1;
  private static readonly FieldCodec<MileInfoByEvent> _repeated_infos_codec = FieldCodec.ForMessage<MileInfoByEvent>(10U, MileInfoByEvent.Parser);
  private readonly RepeatedField<MileInfoByEvent> infos_ = new RepeatedField<MileInfoByEvent>();

  [DebuggerNonUserCode]
  public static MessageParser<EventMilestoneInfoResponse> Parser
  {
    get => EventMilestoneInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[61];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventMilestoneInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventMilestoneInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public EventMilestoneInfoResponse(EventMilestoneInfoResponse other)
    : this()
  {
    this.infos_ = other.infos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventMilestoneInfoResponse Clone() => new EventMilestoneInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<MileInfoByEvent> Infos => this.infos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventMilestoneInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(EventMilestoneInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.infos_.Equals(other.infos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.infos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.infos_.WriteTo(output, EventMilestoneInfoResponse._repeated_infos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.infos_.CalculateSize(EventMilestoneInfoResponse._repeated_infos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventMilestoneInfoResponse other)
  {
    if (other == null)
      return;
    this.infos_.Add((IEnumerable<MileInfoByEvent>) other.infos_);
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
        this.infos_.AddEntriesFrom(input, EventMilestoneInfoResponse._repeated_infos_codec);
    }
  }
}

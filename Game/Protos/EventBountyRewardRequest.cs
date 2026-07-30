// Decompiled with JetBrains decompiler
// Type: Protos.EventBountyRewardRequest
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

public sealed class EventBountyRewardRequest : 
  IMessage<EventBountyRewardRequest>,
  IMessage,
  IEquatable<EventBountyRewardRequest>,
  IDeepCloneable<EventBountyRewardRequest>
{
  private static readonly MessageParser<EventBountyRewardRequest> _parser = new MessageParser<EventBountyRewardRequest>((Func<EventBountyRewardRequest>) (() => new EventBountyRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int BountyIDFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_bountyID_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> bountyID_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<EventBountyRewardRequest> Parser => EventBountyRewardRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[76];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventBountyRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventBountyRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public EventBountyRewardRequest(EventBountyRewardRequest other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.bountyID_ = other.bountyID_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventBountyRewardRequest Clone() => new EventBountyRewardRequest(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> BountyID => this.bountyID_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventBountyRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(EventBountyRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.bountyID_.Equals(other.bountyID_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.EventID != 0)
      num ^= this.EventID.GetHashCode();
    int hashCode = num ^ this.bountyID_.GetHashCode();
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
    this.bountyID_.WriteTo(output, EventBountyRewardRequest._repeated_bountyID_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.EventID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    int size = num + this.bountyID_.CalculateSize(EventBountyRewardRequest._repeated_bountyID_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventBountyRewardRequest other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    this.bountyID_.Add((IEnumerable<int>) other.bountyID_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.EventID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.bountyID_.AddEntriesFrom(input, EventBountyRewardRequest._repeated_bountyID_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

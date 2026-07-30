// Decompiled with JetBrains decompiler
// Type: Protos.EventCancelBountyResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EventCancelBountyResponse : 
  IMessage<EventCancelBountyResponse>,
  IMessage,
  IEquatable<EventCancelBountyResponse>,
  IDeepCloneable<EventCancelBountyResponse>
{
  private static readonly MessageParser<EventCancelBountyResponse> _parser = new MessageParser<EventCancelBountyResponse>((Func<EventCancelBountyResponse>) (() => new EventCancelBountyResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BountyInfoFieldNumber = 1;
  private BountyInEvent bountyInfo_;
  public const int BountyIDFieldNumber = 2;
  private int bountyID_;

  [DebuggerNonUserCode]
  public static MessageParser<EventCancelBountyResponse> Parser
  {
    get => EventCancelBountyResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[79];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventCancelBountyResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventCancelBountyResponse()
  {
  }

  [DebuggerNonUserCode]
  public EventCancelBountyResponse(EventCancelBountyResponse other)
    : this()
  {
    this.bountyInfo_ = other.bountyInfo_ != null ? other.bountyInfo_.Clone() : (BountyInEvent) null;
    this.bountyID_ = other.bountyID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventCancelBountyResponse Clone() => new EventCancelBountyResponse(this);

  [DebuggerNonUserCode]
  public BountyInEvent BountyInfo
  {
    get => this.bountyInfo_;
    set => this.bountyInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int BountyID
  {
    get => this.bountyID_;
    set => this.bountyID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventCancelBountyResponse);

  [DebuggerNonUserCode]
  public bool Equals(EventCancelBountyResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.BountyInfo, (object) other.BountyInfo) && this.BountyID == other.BountyID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.bountyInfo_ != null)
      hashCode ^= this.BountyInfo.GetHashCode();
    if (this.BountyID != 0)
      hashCode ^= this.BountyID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.bountyInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.BountyInfo);
    }
    if (this.BountyID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.BountyID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.bountyInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BountyInfo);
    if (this.BountyID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BountyID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventCancelBountyResponse other)
  {
    if (other == null)
      return;
    if (other.bountyInfo_ != null)
    {
      if (this.bountyInfo_ == null)
        this.BountyInfo = new BountyInEvent();
      this.BountyInfo.MergeFrom(other.BountyInfo);
    }
    if (other.BountyID != 0)
      this.BountyID = other.BountyID;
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
        case 10:
          if (this.bountyInfo_ == null)
            this.BountyInfo = new BountyInEvent();
          input.ReadMessage((IMessage) this.BountyInfo);
          continue;
        case 16 /*0x10*/:
          this.BountyID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

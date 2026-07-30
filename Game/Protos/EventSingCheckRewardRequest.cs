// Decompiled with JetBrains decompiler
// Type: Protos.EventSingCheckRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EventSingCheckRewardRequest : 
  IMessage<EventSingCheckRewardRequest>,
  IMessage,
  IEquatable<EventSingCheckRewardRequest>,
  IDeepCloneable<EventSingCheckRewardRequest>
{
  private static readonly MessageParser<EventSingCheckRewardRequest> _parser = new MessageParser<EventSingCheckRewardRequest>((Func<EventSingCheckRewardRequest>) (() => new EventSingCheckRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int RewardDayFieldNumber = 2;
  private int rewardDay_;

  [DebuggerNonUserCode]
  public static MessageParser<EventSingCheckRewardRequest> Parser
  {
    get => EventSingCheckRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[49];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventSingCheckRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventSingCheckRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public EventSingCheckRewardRequest(EventSingCheckRewardRequest other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.rewardDay_ = other.rewardDay_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventSingCheckRewardRequest Clone() => new EventSingCheckRewardRequest(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public int RewardDay
  {
    get => this.rewardDay_;
    set => this.rewardDay_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventSingCheckRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(EventSingCheckRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.RewardDay == other.RewardDay && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.EventID != 0)
    {
      int num2 = hashCode1;
      num1 = this.EventID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.RewardDay != 0)
    {
      int num3 = hashCode1;
      num1 = this.RewardDay;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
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
    if (this.RewardDay != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RewardDay);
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
    if (this.RewardDay != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardDay);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventSingCheckRewardRequest other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.RewardDay != 0)
      this.RewardDay = other.RewardDay;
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
          this.RewardDay = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

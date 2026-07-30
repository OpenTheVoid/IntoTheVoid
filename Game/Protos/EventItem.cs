// Decompiled with JetBrains decompiler
// Type: Protos.EventItem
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

public sealed class EventItem : 
  IMessage<EventItem>,
  IMessage,
  IEquatable<EventItem>,
  IDeepCloneable<EventItem>
{
  private static readonly MessageParser<EventItem> _parser = new MessageParser<EventItem>((Func<EventItem>) (() => new EventItem()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int StartTimestampFieldNumber = 2;
  private long startTimestamp_;
  public const int EndTimestampFieldNumber = 3;
  private long endTimestamp_;
  public const int StageIDsFieldNumber = 4;
  private static readonly FieldCodec<int> _repeated_stageIDs_codec = FieldCodec.ForInt32(34U);
  private readonly RepeatedField<int> stageIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<EventItem> Parser => EventItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventItem()
  {
  }

  [DebuggerNonUserCode]
  public EventItem(EventItem other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.startTimestamp_ = other.startTimestamp_;
    this.endTimestamp_ = other.endTimestamp_;
    this.stageIDs_ = other.stageIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventItem Clone() => new EventItem(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public long StartTimestamp
  {
    get => this.startTimestamp_;
    set => this.startTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public long EndTimestamp
  {
    get => this.endTimestamp_;
    set => this.endTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> StageIDs => this.stageIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventItem);

  [DebuggerNonUserCode]
  public bool Equals(EventItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.StartTimestamp == other.StartTimestamp && this.EndTimestamp == other.EndTimestamp && this.stageIDs_.Equals(other.stageIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.EventID != 0)
      num1 ^= this.EventID.GetHashCode();
    long num2;
    if (this.StartTimestamp != 0L)
    {
      int num3 = num1;
      num2 = this.StartTimestamp;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.EndTimestamp != 0L)
    {
      int num4 = num1;
      num2 = this.EndTimestamp;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.stageIDs_.GetHashCode();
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
    if (this.StartTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.StartTimestamp);
    }
    if (this.EndTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.EndTimestamp);
    }
    this.stageIDs_.WriteTo(output, EventItem._repeated_stageIDs_codec);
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
    if (this.StartTimestamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.StartTimestamp);
    if (this.EndTimestamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.EndTimestamp);
    int size = num + this.stageIDs_.CalculateSize(EventItem._repeated_stageIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventItem other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.StartTimestamp != 0L)
      this.StartTimestamp = other.StartTimestamp;
    if (other.EndTimestamp != 0L)
      this.EndTimestamp = other.EndTimestamp;
    this.stageIDs_.Add((IEnumerable<int>) other.stageIDs_);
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
          this.StartTimestamp = input.ReadInt64();
          continue;
        case 24:
          this.EndTimestamp = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
        case 34:
          this.stageIDs_.AddEntriesFrom(input, EventItem._repeated_stageIDs_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

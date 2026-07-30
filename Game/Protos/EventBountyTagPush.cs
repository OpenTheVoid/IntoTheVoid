// Decompiled with JetBrains decompiler
// Type: Protos.EventBountyTagPush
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

public sealed class EventBountyTagPush : 
  IMessage<EventBountyTagPush>,
  IMessage,
  IEquatable<EventBountyTagPush>,
  IDeepCloneable<EventBountyTagPush>
{
  private static readonly MessageParser<EventBountyTagPush> _parser = new MessageParser<EventBountyTagPush>((Func<EventBountyTagPush>) (() => new EventBountyTagPush()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int InfosFieldNumber = 2;
  private static readonly FieldCodec<BountyInfo> _repeated_infos_codec = FieldCodec.ForMessage<BountyInfo>(18U, BountyInfo.Parser);
  private readonly RepeatedField<BountyInfo> infos_ = new RepeatedField<BountyInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<EventBountyTagPush> Parser => EventBountyTagPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[75];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventBountyTagPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventBountyTagPush()
  {
  }

  [DebuggerNonUserCode]
  public EventBountyTagPush(EventBountyTagPush other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.infos_ = other.infos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventBountyTagPush Clone() => new EventBountyTagPush(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BountyInfo> Infos => this.infos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventBountyTagPush);

  [DebuggerNonUserCode]
  public bool Equals(EventBountyTagPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.infos_.Equals(other.infos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.EventID != 0)
      num ^= this.EventID.GetHashCode();
    int hashCode = num ^ this.infos_.GetHashCode();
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
    this.infos_.WriteTo(output, EventBountyTagPush._repeated_infos_codec);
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
    int size = num + this.infos_.CalculateSize(EventBountyTagPush._repeated_infos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventBountyTagPush other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    this.infos_.Add((IEnumerable<BountyInfo>) other.infos_);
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
        case 18:
          this.infos_.AddEntriesFrom(input, EventBountyTagPush._repeated_infos_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

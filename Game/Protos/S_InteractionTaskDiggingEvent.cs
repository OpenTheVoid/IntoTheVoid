// Decompiled with JetBrains decompiler
// Type: Protos.S_InteractionTaskDiggingEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_InteractionTaskDiggingEvent : 
  IMessage<S_InteractionTaskDiggingEvent>,
  IMessage,
  IEquatable<S_InteractionTaskDiggingEvent>,
  IDeepCloneable<S_InteractionTaskDiggingEvent>
{
  private static readonly MessageParser<S_InteractionTaskDiggingEvent> _parser = new MessageParser<S_InteractionTaskDiggingEvent>((Func<S_InteractionTaskDiggingEvent>) (() => new S_InteractionTaskDiggingEvent()));
  private UnknownFieldSet _unknownFields;
  public const int EntityIdFieldNumber = 1;
  private int entityId_;
  public const int EventTypeFieldNumber = 2;
  private int eventType_;
  public const int CurDigginTimeFieldNumber = 3;
  private int curDigginTime_;

  [DebuggerNonUserCode]
  public static MessageParser<S_InteractionTaskDiggingEvent> Parser
  {
    get => S_InteractionTaskDiggingEvent._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[47];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_InteractionTaskDiggingEvent.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_InteractionTaskDiggingEvent()
  {
  }

  [DebuggerNonUserCode]
  public S_InteractionTaskDiggingEvent(S_InteractionTaskDiggingEvent other)
    : this()
  {
    this.entityId_ = other.entityId_;
    this.eventType_ = other.eventType_;
    this.curDigginTime_ = other.curDigginTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_InteractionTaskDiggingEvent Clone() => new S_InteractionTaskDiggingEvent(this);

  [DebuggerNonUserCode]
  public int EntityId
  {
    get => this.entityId_;
    set => this.entityId_ = value;
  }

  [DebuggerNonUserCode]
  public int EventType
  {
    get => this.eventType_;
    set => this.eventType_ = value;
  }

  [DebuggerNonUserCode]
  public int CurDigginTime
  {
    get => this.curDigginTime_;
    set => this.curDigginTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_InteractionTaskDiggingEvent);

  [DebuggerNonUserCode]
  public bool Equals(S_InteractionTaskDiggingEvent other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EntityId == other.EntityId && this.EventType == other.EventType && this.CurDigginTime == other.CurDigginTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.EntityId != 0)
    {
      int num2 = hashCode1;
      num1 = this.EntityId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.EventType != 0)
    {
      int num3 = hashCode1;
      num1 = this.EventType;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.CurDigginTime != 0)
    {
      int num4 = hashCode1;
      num1 = this.CurDigginTime;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.EntityId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EntityId);
    }
    if (this.EventType != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.EventType);
    }
    if (this.CurDigginTime != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.CurDigginTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.EntityId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EntityId);
    if (this.EventType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EventType);
    if (this.CurDigginTime != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CurDigginTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_InteractionTaskDiggingEvent other)
  {
    if (other == null)
      return;
    if (other.EntityId != 0)
      this.EntityId = other.EntityId;
    if (other.EventType != 0)
      this.EventType = other.EventType;
    if (other.CurDigginTime != 0)
      this.CurDigginTime = other.CurDigginTime;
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
          this.EntityId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.EventType = input.ReadInt32();
          continue;
        case 24:
          this.CurDigginTime = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

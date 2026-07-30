// Decompiled with JetBrains decompiler
// Type: Protos.S_InteractionTaskStayTimeEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_InteractionTaskStayTimeEvent : 
  IMessage<S_InteractionTaskStayTimeEvent>,
  IMessage,
  IEquatable<S_InteractionTaskStayTimeEvent>,
  IDeepCloneable<S_InteractionTaskStayTimeEvent>
{
  private static readonly MessageParser<S_InteractionTaskStayTimeEvent> _parser = new MessageParser<S_InteractionTaskStayTimeEvent>((Func<S_InteractionTaskStayTimeEvent>) (() => new S_InteractionTaskStayTimeEvent()));
  private UnknownFieldSet _unknownFields;
  public const int EntityIdFieldNumber = 1;
  private int entityId_;
  public const int EventTypeFieldNumber = 2;
  private int eventType_;

  [DebuggerNonUserCode]
  public static MessageParser<S_InteractionTaskStayTimeEvent> Parser
  {
    get => S_InteractionTaskStayTimeEvent._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[26];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_InteractionTaskStayTimeEvent.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_InteractionTaskStayTimeEvent()
  {
  }

  [DebuggerNonUserCode]
  public S_InteractionTaskStayTimeEvent(S_InteractionTaskStayTimeEvent other)
    : this()
  {
    this.entityId_ = other.entityId_;
    this.eventType_ = other.eventType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_InteractionTaskStayTimeEvent Clone() => new S_InteractionTaskStayTimeEvent(this);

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
  public override bool Equals(object other) => this.Equals(other as S_InteractionTaskStayTimeEvent);

  [DebuggerNonUserCode]
  public bool Equals(S_InteractionTaskStayTimeEvent other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EntityId == other.EntityId && this.EventType == other.EventType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_InteractionTaskStayTimeEvent other)
  {
    if (other == null)
      return;
    if (other.EntityId != 0)
      this.EntityId = other.EntityId;
    if (other.EventType != 0)
      this.EventType = other.EventType;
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
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

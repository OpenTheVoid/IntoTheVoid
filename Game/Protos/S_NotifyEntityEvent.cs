// Decompiled with JetBrains decompiler
// Type: Protos.S_NotifyEntityEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_NotifyEntityEvent : 
  IMessage<S_NotifyEntityEvent>,
  IMessage,
  IEquatable<S_NotifyEntityEvent>,
  IDeepCloneable<S_NotifyEntityEvent>
{
  private static readonly MessageParser<S_NotifyEntityEvent> _parser = new MessageParser<S_NotifyEntityEvent>((Func<S_NotifyEntityEvent>) (() => new S_NotifyEntityEvent()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int EntityIdFieldNumber = 2;
  private int entityId_;
  public const int EventIdFieldNumber = 3;
  private int eventId_;

  [DebuggerNonUserCode]
  public static MessageParser<S_NotifyEntityEvent> Parser => S_NotifyEntityEvent._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[57];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_NotifyEntityEvent.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_NotifyEntityEvent()
  {
  }

  [DebuggerNonUserCode]
  public S_NotifyEntityEvent(S_NotifyEntityEvent other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.entityId_ = other.entityId_;
    this.eventId_ = other.eventId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_NotifyEntityEvent Clone() => new S_NotifyEntityEvent(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int EntityId
  {
    get => this.entityId_;
    set => this.entityId_ = value;
  }

  [DebuggerNonUserCode]
  public int EventId
  {
    get => this.eventId_;
    set => this.eventId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_NotifyEntityEvent);

  [DebuggerNonUserCode]
  public bool Equals(S_NotifyEntityEvent other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.EntityId == other.EntityId && this.EventId == other.EventId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NetworkedId != 0)
    {
      int num2 = hashCode1;
      num1 = this.NetworkedId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.EntityId != 0)
    {
      int num3 = hashCode1;
      num1 = this.EntityId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.EventId != 0)
    {
      int num4 = hashCode1;
      num1 = this.EventId;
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
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this.EntityId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.EntityId);
    }
    if (this.EventId != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.EventId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.EntityId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EntityId);
    if (this.EventId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EventId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_NotifyEntityEvent other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.EntityId != 0)
      this.EntityId = other.EntityId;
    if (other.EventId != 0)
      this.EventId = other.EventId;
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
          this.NetworkedId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.EntityId = input.ReadInt32();
          continue;
        case 24:
          this.EventId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

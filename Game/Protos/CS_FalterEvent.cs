// Decompiled with JetBrains decompiler
// Type: Protos.CS_FalterEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_FalterEvent : 
  IMessage<CS_FalterEvent>,
  IMessage,
  IEquatable<CS_FalterEvent>,
  IDeepCloneable<CS_FalterEvent>
{
  private static readonly MessageParser<CS_FalterEvent> _parser = new MessageParser<CS_FalterEvent>((Func<CS_FalterEvent>) (() => new CS_FalterEvent()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int EventTypeFieldNumber = 2;
  private int eventType_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_FalterEvent> Parser => CS_FalterEvent._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[42];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_FalterEvent.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_FalterEvent()
  {
  }

  [DebuggerNonUserCode]
  public CS_FalterEvent(CS_FalterEvent other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.eventType_ = other.eventType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_FalterEvent Clone() => new CS_FalterEvent(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int EventType
  {
    get => this.eventType_;
    set => this.eventType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_FalterEvent);

  [DebuggerNonUserCode]
  public bool Equals(CS_FalterEvent other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.EventType == other.EventType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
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
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.EventType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EventType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_FalterEvent other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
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
          this.NetworkedId = input.ReadInt32();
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

// Decompiled with JetBrains decompiler
// Type: Protos.EventChangePush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EventChangePush : 
  IMessage<EventChangePush>,
  IMessage,
  IEquatable<EventChangePush>,
  IDeepCloneable<EventChangePush>
{
  private static readonly MessageParser<EventChangePush> _parser = new MessageParser<EventChangePush>((Func<EventChangePush>) (() => new EventChangePush()));
  private UnknownFieldSet _unknownFields;
  public const int IsOpeningFieldNumber = 1;
  private bool isOpening_;
  public const int EventIDFieldNumber = 2;
  private int eventID_;
  public const int StageIDFieldNumber = 3;
  private int stageID_;

  [DebuggerNonUserCode]
  public static MessageParser<EventChangePush> Parser => EventChangePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[39];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventChangePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventChangePush()
  {
  }

  [DebuggerNonUserCode]
  public EventChangePush(EventChangePush other)
    : this()
  {
    this.isOpening_ = other.isOpening_;
    this.eventID_ = other.eventID_;
    this.stageID_ = other.stageID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventChangePush Clone() => new EventChangePush(this);

  [DebuggerNonUserCode]
  public bool IsOpening
  {
    get => this.isOpening_;
    set => this.isOpening_ = value;
  }

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public int StageID
  {
    get => this.stageID_;
    set => this.stageID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventChangePush);

  [DebuggerNonUserCode]
  public bool Equals(EventChangePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.IsOpening == other.IsOpening && this.EventID == other.EventID && this.StageID == other.StageID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.IsOpening)
      hashCode1 ^= this.IsOpening.GetHashCode();
    int num1;
    if (this.EventID != 0)
    {
      int num2 = hashCode1;
      num1 = this.EventID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.StageID != 0)
    {
      int num3 = hashCode1;
      num1 = this.StageID;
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
    if (this.IsOpening)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.IsOpening);
    }
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.EventID);
    }
    if (this.StageID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.StageID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.IsOpening)
      size += 2;
    if (this.EventID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    if (this.StageID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StageID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventChangePush other)
  {
    if (other == null)
      return;
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.StageID != 0)
      this.StageID = other.StageID;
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
          this.IsOpening = input.ReadBool();
          continue;
        case 16 /*0x10*/:
          this.EventID = input.ReadInt32();
          continue;
        case 24:
          this.StageID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

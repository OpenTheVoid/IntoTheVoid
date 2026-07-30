// Decompiled with JetBrains decompiler
// Type: Protos.EventChangeInfoRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EventChangeInfoRequest : 
  IMessage<EventChangeInfoRequest>,
  IMessage,
  IEquatable<EventChangeInfoRequest>,
  IDeepCloneable<EventChangeInfoRequest>
{
  private static readonly MessageParser<EventChangeInfoRequest> _parser = new MessageParser<EventChangeInfoRequest>((Func<EventChangeInfoRequest>) (() => new EventChangeInfoRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IsOpeningFieldNumber = 1;
  private bool isOpening_;
  public const int EventIDFieldNumber = 2;
  private int eventID_;
  public const int StageIDFieldNumber = 3;
  private int stageID_;
  public const int IsStageOpeningFieldNumber = 4;
  private bool isStageOpening_;

  [DebuggerNonUserCode]
  public static MessageParser<EventChangeInfoRequest> Parser => EventChangeInfoRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[40];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventChangeInfoRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventChangeInfoRequest()
  {
  }

  [DebuggerNonUserCode]
  public EventChangeInfoRequest(EventChangeInfoRequest other)
    : this()
  {
    this.isOpening_ = other.isOpening_;
    this.eventID_ = other.eventID_;
    this.stageID_ = other.stageID_;
    this.isStageOpening_ = other.isStageOpening_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventChangeInfoRequest Clone() => new EventChangeInfoRequest(this);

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
  public bool IsStageOpening
  {
    get => this.isStageOpening_;
    set => this.isStageOpening_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventChangeInfoRequest);

  [DebuggerNonUserCode]
  public bool Equals(EventChangeInfoRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.IsOpening == other.IsOpening && this.EventID == other.EventID && this.StageID == other.StageID && this.IsStageOpening == other.IsStageOpening && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    bool flag;
    if (this.IsOpening)
    {
      int num = hashCode1;
      flag = this.IsOpening;
      int hashCode2 = flag.GetHashCode();
      hashCode1 = num ^ hashCode2;
    }
    int num1;
    if (this.EventID != 0)
    {
      int num2 = hashCode1;
      num1 = this.EventID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode3;
    }
    if (this.StageID != 0)
    {
      int num3 = hashCode1;
      num1 = this.StageID;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode4;
    }
    if (this.IsStageOpening)
    {
      int num4 = hashCode1;
      flag = this.IsStageOpening;
      int hashCode5 = flag.GetHashCode();
      hashCode1 = num4 ^ hashCode5;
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
    if (this.IsStageOpening)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.IsStageOpening);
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
    if (this.IsStageOpening)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventChangeInfoRequest other)
  {
    if (other == null)
      return;
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.StageID != 0)
      this.StageID = other.StageID;
    if (other.IsStageOpening)
      this.IsStageOpening = other.IsStageOpening;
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
        case 32 /*0x20*/:
          this.IsStageOpening = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

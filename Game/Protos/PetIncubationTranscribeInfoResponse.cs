// Decompiled with JetBrains decompiler
// Type: Protos.PetIncubationTranscribeInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PetIncubationTranscribeInfoResponse : 
  IMessage<PetIncubationTranscribeInfoResponse>,
  IMessage,
  IEquatable<PetIncubationTranscribeInfoResponse>,
  IDeepCloneable<PetIncubationTranscribeInfoResponse>
{
  private static readonly MessageParser<PetIncubationTranscribeInfoResponse> _parser = new MessageParser<PetIncubationTranscribeInfoResponse>((Func<PetIncubationTranscribeInfoResponse>) (() => new PetIncubationTranscribeInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private int id_;
  public const int ActionTypeFieldNumber = 2;
  private int actionType_;
  public const int TimeFieldNumber = 3;
  private long time_;
  public const int StartTimeFieldNumber = 4;
  private long startTime_;

  [DebuggerNonUserCode]
  public static MessageParser<PetIncubationTranscribeInfoResponse> Parser
  {
    get => PetIncubationTranscribeInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[15];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetIncubationTranscribeInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetIncubationTranscribeInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public PetIncubationTranscribeInfoResponse(PetIncubationTranscribeInfoResponse other)
    : this()
  {
    this.id_ = other.id_;
    this.actionType_ = other.actionType_;
    this.time_ = other.time_;
    this.startTime_ = other.startTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetIncubationTranscribeInfoResponse Clone()
  {
    return new PetIncubationTranscribeInfoResponse(this);
  }

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public int ActionType
  {
    get => this.actionType_;
    set => this.actionType_ = value;
  }

  [DebuggerNonUserCode]
  public long Time
  {
    get => this.time_;
    set => this.time_ = value;
  }

  [DebuggerNonUserCode]
  public long StartTime
  {
    get => this.startTime_;
    set => this.startTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as PetIncubationTranscribeInfoResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(PetIncubationTranscribeInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.ActionType == other.ActionType && this.Time == other.Time && this.StartTime == other.StartTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.Id != 0)
    {
      int num2 = hashCode1;
      num1 = this.Id;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ActionType != 0)
    {
      int num3 = hashCode1;
      num1 = this.ActionType;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    long num4;
    if (this.Time != 0L)
    {
      int num5 = hashCode1;
      num4 = this.Time;
      int hashCode4 = num4.GetHashCode();
      hashCode1 = num5 ^ hashCode4;
    }
    if (this.StartTime != 0L)
    {
      int num6 = hashCode1;
      num4 = this.StartTime;
      int hashCode5 = num4.GetHashCode();
      hashCode1 = num6 ^ hashCode5;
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
    if (this.Id != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Id);
    }
    if (this.ActionType != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ActionType);
    }
    if (this.Time != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.Time);
    }
    if (this.StartTime != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.StartTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Id != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Id);
    if (this.ActionType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ActionType);
    if (this.Time != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Time);
    if (this.StartTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.StartTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetIncubationTranscribeInfoResponse other)
  {
    if (other == null)
      return;
    if (other.Id != 0)
      this.Id = other.Id;
    if (other.ActionType != 0)
      this.ActionType = other.ActionType;
    if (other.Time != 0L)
      this.Time = other.Time;
    if (other.StartTime != 0L)
      this.StartTime = other.StartTime;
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
          this.Id = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ActionType = input.ReadInt32();
          continue;
        case 24:
          this.Time = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
          this.StartTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

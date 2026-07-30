// Decompiled with JetBrains decompiler
// Type: Protos.SingEventInfo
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

public sealed class SingEventInfo : 
  IMessage<SingEventInfo>,
  IMessage,
  IEquatable<SingEventInfo>,
  IDeepCloneable<SingEventInfo>
{
  private static readonly MessageParser<SingEventInfo> _parser = new MessageParser<SingEventInfo>((Func<SingEventInfo>) (() => new SingEventInfo()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int CheckedDayFieldNumber = 2;
  private int checkedDay_;
  public const int RewardDayFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_rewardDay_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> rewardDay_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<SingEventInfo> Parser => SingEventInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[46];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SingEventInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SingEventInfo()
  {
  }

  [DebuggerNonUserCode]
  public SingEventInfo(SingEventInfo other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.checkedDay_ = other.checkedDay_;
    this.rewardDay_ = other.rewardDay_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SingEventInfo Clone() => new SingEventInfo(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public int CheckedDay
  {
    get => this.checkedDay_;
    set => this.checkedDay_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardDay => this.rewardDay_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SingEventInfo);

  [DebuggerNonUserCode]
  public bool Equals(SingEventInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.CheckedDay == other.CheckedDay && this.rewardDay_.Equals(other.rewardDay_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.EventID != 0)
    {
      int num3 = num1;
      num2 = this.EventID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.CheckedDay != 0)
    {
      int num4 = num1;
      num2 = this.CheckedDay;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.rewardDay_.GetHashCode();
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
    if (this.CheckedDay != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CheckedDay);
    }
    this.rewardDay_.WriteTo(output, SingEventInfo._repeated_rewardDay_codec);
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
    if (this.CheckedDay != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CheckedDay);
    int size = num + this.rewardDay_.CalculateSize(SingEventInfo._repeated_rewardDay_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SingEventInfo other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.CheckedDay != 0)
      this.CheckedDay = other.CheckedDay;
    this.rewardDay_.Add((IEnumerable<int>) other.rewardDay_);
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
          this.CheckedDay = input.ReadInt32();
          continue;
        case 24:
        case 26:
          this.rewardDay_.AddEntriesFrom(input, SingEventInfo._repeated_rewardDay_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

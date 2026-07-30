// Decompiled with JetBrains decompiler
// Type: Protos.BountyInEvent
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

public sealed class BountyInEvent : 
  IMessage<BountyInEvent>,
  IMessage,
  IEquatable<BountyInEvent>,
  IDeepCloneable<BountyInEvent>
{
  private static readonly MessageParser<BountyInEvent> _parser = new MessageParser<BountyInEvent>((Func<BountyInEvent>) (() => new BountyInEvent()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int DailyWaitBountiesFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_dailyWaitBounties_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> dailyWaitBounties_ = new RepeatedField<int>();
  public const int WeeklyWaitBountiesFieldNumber = 4;
  private static readonly FieldCodec<int> _repeated_weeklyWaitBounties_codec = FieldCodec.ForInt32(34U);
  private readonly RepeatedField<int> weeklyWaitBounties_ = new RepeatedField<int>();
  public const int DailyRunningBountiesFieldNumber = 3;
  private static readonly FieldCodec<BountyInfo> _repeated_dailyRunningBounties_codec = FieldCodec.ForMessage<BountyInfo>(26U, BountyInfo.Parser);
  private readonly RepeatedField<BountyInfo> dailyRunningBounties_ = new RepeatedField<BountyInfo>();
  public const int WeeklyRunningBountiesFieldNumber = 5;
  private static readonly FieldCodec<BountyInfo> _repeated_weeklyRunningBounties_codec = FieldCodec.ForMessage<BountyInfo>(42U, BountyInfo.Parser);
  private readonly RepeatedField<BountyInfo> weeklyRunningBounties_ = new RepeatedField<BountyInfo>();
  public const int PickedBountiesFieldNumber = 6;
  private static readonly FieldCodec<BountyInfo> _repeated_pickedBounties_codec = FieldCodec.ForMessage<BountyInfo>(50U, BountyInfo.Parser);
  private readonly RepeatedField<BountyInfo> pickedBounties_ = new RepeatedField<BountyInfo>();
  public const int StageIDFieldNumber = 7;
  private int stageID_;

  [DebuggerNonUserCode]
  public static MessageParser<BountyInEvent> Parser => BountyInEvent._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[69];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BountyInEvent.Descriptor;
  }

  [DebuggerNonUserCode]
  public BountyInEvent()
  {
  }

  [DebuggerNonUserCode]
  public BountyInEvent(BountyInEvent other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.dailyWaitBounties_ = other.dailyWaitBounties_.Clone();
    this.weeklyWaitBounties_ = other.weeklyWaitBounties_.Clone();
    this.dailyRunningBounties_ = other.dailyRunningBounties_.Clone();
    this.weeklyRunningBounties_ = other.weeklyRunningBounties_.Clone();
    this.pickedBounties_ = other.pickedBounties_.Clone();
    this.stageID_ = other.stageID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BountyInEvent Clone() => new BountyInEvent(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> DailyWaitBounties => this.dailyWaitBounties_;

  [DebuggerNonUserCode]
  public RepeatedField<int> WeeklyWaitBounties => this.weeklyWaitBounties_;

  [DebuggerNonUserCode]
  public RepeatedField<BountyInfo> DailyRunningBounties => this.dailyRunningBounties_;

  [DebuggerNonUserCode]
  public RepeatedField<BountyInfo> WeeklyRunningBounties => this.weeklyRunningBounties_;

  [DebuggerNonUserCode]
  public RepeatedField<BountyInfo> PickedBounties => this.pickedBounties_;

  [DebuggerNonUserCode]
  public int StageID
  {
    get => this.stageID_;
    set => this.stageID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BountyInEvent);

  [DebuggerNonUserCode]
  public bool Equals(BountyInEvent other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.dailyWaitBounties_.Equals(other.dailyWaitBounties_) && this.weeklyWaitBounties_.Equals(other.weeklyWaitBounties_) && this.dailyRunningBounties_.Equals(other.dailyRunningBounties_) && this.weeklyRunningBounties_.Equals(other.weeklyRunningBounties_) && this.pickedBounties_.Equals(other.pickedBounties_) && this.StageID == other.StageID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    int hashCode1 = num1 ^ this.dailyWaitBounties_.GetHashCode() ^ this.weeklyWaitBounties_.GetHashCode() ^ this.dailyRunningBounties_.GetHashCode() ^ this.weeklyRunningBounties_.GetHashCode() ^ this.pickedBounties_.GetHashCode();
    if (this.StageID != 0)
    {
      int num4 = hashCode1;
      num2 = this.StageID;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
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
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    this.dailyWaitBounties_.WriteTo(output, BountyInEvent._repeated_dailyWaitBounties_codec);
    this.dailyRunningBounties_.WriteTo(output, BountyInEvent._repeated_dailyRunningBounties_codec);
    this.weeklyWaitBounties_.WriteTo(output, BountyInEvent._repeated_weeklyWaitBounties_codec);
    this.weeklyRunningBounties_.WriteTo(output, BountyInEvent._repeated_weeklyRunningBounties_codec);
    this.pickedBounties_.WriteTo(output, BountyInEvent._repeated_pickedBounties_codec);
    if (this.StageID != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.StageID);
    }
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
    int size = num + this.dailyWaitBounties_.CalculateSize(BountyInEvent._repeated_dailyWaitBounties_codec) + this.weeklyWaitBounties_.CalculateSize(BountyInEvent._repeated_weeklyWaitBounties_codec) + this.dailyRunningBounties_.CalculateSize(BountyInEvent._repeated_dailyRunningBounties_codec) + this.weeklyRunningBounties_.CalculateSize(BountyInEvent._repeated_weeklyRunningBounties_codec) + this.pickedBounties_.CalculateSize(BountyInEvent._repeated_pickedBounties_codec);
    if (this.StageID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StageID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BountyInEvent other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    this.dailyWaitBounties_.Add((IEnumerable<int>) other.dailyWaitBounties_);
    this.weeklyWaitBounties_.Add((IEnumerable<int>) other.weeklyWaitBounties_);
    this.dailyRunningBounties_.Add((IEnumerable<BountyInfo>) other.dailyRunningBounties_);
    this.weeklyRunningBounties_.Add((IEnumerable<BountyInfo>) other.weeklyRunningBounties_);
    this.pickedBounties_.Add((IEnumerable<BountyInfo>) other.pickedBounties_);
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
          this.EventID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.dailyWaitBounties_.AddEntriesFrom(input, BountyInEvent._repeated_dailyWaitBounties_codec);
          continue;
        case 26:
          this.dailyRunningBounties_.AddEntriesFrom(input, BountyInEvent._repeated_dailyRunningBounties_codec);
          continue;
        case 32 /*0x20*/:
        case 34:
          this.weeklyWaitBounties_.AddEntriesFrom(input, BountyInEvent._repeated_weeklyWaitBounties_codec);
          continue;
        case 42:
          this.weeklyRunningBounties_.AddEntriesFrom(input, BountyInEvent._repeated_weeklyRunningBounties_codec);
          continue;
        case 50:
          this.pickedBounties_.AddEntriesFrom(input, BountyInEvent._repeated_pickedBounties_codec);
          continue;
        case 56:
          this.StageID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

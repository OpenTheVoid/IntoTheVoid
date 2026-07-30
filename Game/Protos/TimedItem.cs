// Decompiled with JetBrains decompiler
// Type: Protos.TimedItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class TimedItem : 
  IMessage<TimedItem>,
  IMessage,
  IEquatable<TimedItem>,
  IDeepCloneable<TimedItem>
{
  private static readonly MessageParser<TimedItem> _parser = new MessageParser<TimedItem>((Func<TimedItem>) (() => new TimedItem()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int AmountFieldNumber = 3;
  private int amount_;
  public const int GainTimeStampFieldNumber = 4;
  private long gainTimeStamp_;
  public const int RefreshTimeFieldNumber = 5;
  private long refreshTime_;

  [DebuggerNonUserCode]
  public static MessageParser<TimedItem> Parser => TimedItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[247];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TimedItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public TimedItem()
  {
  }

  [DebuggerNonUserCode]
  public TimedItem(TimedItem other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.itemID_ = other.itemID_;
    this.amount_ = other.amount_;
    this.gainTimeStamp_ = other.gainTimeStamp_;
    this.refreshTime_ = other.refreshTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TimedItem Clone() => new TimedItem(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int Amount
  {
    get => this.amount_;
    set => this.amount_ = value;
  }

  [DebuggerNonUserCode]
  public long GainTimeStamp
  {
    get => this.gainTimeStamp_;
    set => this.gainTimeStamp_ = value;
  }

  [DebuggerNonUserCode]
  public long RefreshTime
  {
    get => this.refreshTime_;
    set => this.refreshTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TimedItem);

  [DebuggerNonUserCode]
  public bool Equals(TimedItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.ItemID == other.ItemID && this.Amount == other.Amount && this.GainTimeStamp == other.GainTimeStamp && this.RefreshTime == other.RefreshTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.SeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.SeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ItemID != 0)
    {
      int num3 = hashCode1;
      num1 = this.ItemID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Amount != 0)
    {
      int num4 = hashCode1;
      num1 = this.Amount;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    long num5;
    if (this.GainTimeStamp != 0L)
    {
      int num6 = hashCode1;
      num5 = this.GainTimeStamp;
      int hashCode5 = num5.GetHashCode();
      hashCode1 = num6 ^ hashCode5;
    }
    if (this.RefreshTime != 0L)
    {
      int num7 = hashCode1;
      num5 = this.RefreshTime;
      int hashCode6 = num5.GetHashCode();
      hashCode1 = num7 ^ hashCode6;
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
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemID);
    }
    if (this.Amount != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Amount);
    }
    if (this.GainTimeStamp != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.GainTimeStamp);
    }
    if (this.RefreshTime != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.RefreshTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.Amount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Amount);
    if (this.GainTimeStamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.GainTimeStamp);
    if (this.RefreshTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TimedItem other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.Amount != 0)
      this.Amount = other.Amount;
    if (other.GainTimeStamp != 0L)
      this.GainTimeStamp = other.GainTimeStamp;
    if (other.RefreshTime != 0L)
      this.RefreshTime = other.RefreshTime;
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
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ItemID = input.ReadInt32();
          continue;
        case 24:
          this.Amount = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.GainTimeStamp = input.ReadInt64();
          continue;
        case 40:
          this.RefreshTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

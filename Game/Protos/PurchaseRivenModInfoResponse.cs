// Decompiled with JetBrains decompiler
// Type: Protos.PurchaseRivenModInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PurchaseRivenModInfoResponse : 
  IMessage<PurchaseRivenModInfoResponse>,
  IMessage,
  IEquatable<PurchaseRivenModInfoResponse>,
  IDeepCloneable<PurchaseRivenModInfoResponse>
{
  private static readonly MessageParser<PurchaseRivenModInfoResponse> _parser = new MessageParser<PurchaseRivenModInfoResponse>((Func<PurchaseRivenModInfoResponse>) (() => new PurchaseRivenModInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int OrderIDFieldNumber = 1;
  private int orderID_;
  public const int LowCountFieldNumber = 2;
  private int lowCount_;
  public const int MidCountFieldNumber = 3;
  private int midCount_;
  public const int HighCountFieldNumber = 4;
  private int highCount_;
  public const int StartTimeFieldNumber = 5;
  private long startTime_;
  public const int EndTimeFieldNumber = 6;
  private long endTime_;

  [DebuggerNonUserCode]
  public static MessageParser<PurchaseRivenModInfoResponse> Parser
  {
    get => PurchaseRivenModInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[48 /*0x30*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PurchaseRivenModInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PurchaseRivenModInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public PurchaseRivenModInfoResponse(PurchaseRivenModInfoResponse other)
    : this()
  {
    this.orderID_ = other.orderID_;
    this.lowCount_ = other.lowCount_;
    this.midCount_ = other.midCount_;
    this.highCount_ = other.highCount_;
    this.startTime_ = other.startTime_;
    this.endTime_ = other.endTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PurchaseRivenModInfoResponse Clone() => new PurchaseRivenModInfoResponse(this);

  [DebuggerNonUserCode]
  public int OrderID
  {
    get => this.orderID_;
    set => this.orderID_ = value;
  }

  [DebuggerNonUserCode]
  public int LowCount
  {
    get => this.lowCount_;
    set => this.lowCount_ = value;
  }

  [DebuggerNonUserCode]
  public int MidCount
  {
    get => this.midCount_;
    set => this.midCount_ = value;
  }

  [DebuggerNonUserCode]
  public int HighCount
  {
    get => this.highCount_;
    set => this.highCount_ = value;
  }

  [DebuggerNonUserCode]
  public long StartTime
  {
    get => this.startTime_;
    set => this.startTime_ = value;
  }

  [DebuggerNonUserCode]
  public long EndTime
  {
    get => this.endTime_;
    set => this.endTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PurchaseRivenModInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(PurchaseRivenModInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.OrderID == other.OrderID && this.LowCount == other.LowCount && this.MidCount == other.MidCount && this.HighCount == other.HighCount && this.StartTime == other.StartTime && this.EndTime == other.EndTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.OrderID != 0)
    {
      int num2 = hashCode1;
      num1 = this.OrderID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.LowCount != 0)
    {
      int num3 = hashCode1;
      num1 = this.LowCount;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.MidCount != 0)
    {
      int num4 = hashCode1;
      num1 = this.MidCount;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.HighCount != 0)
    {
      int num5 = hashCode1;
      num1 = this.HighCount;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    long num6;
    if (this.StartTime != 0L)
    {
      int num7 = hashCode1;
      num6 = this.StartTime;
      int hashCode6 = num6.GetHashCode();
      hashCode1 = num7 ^ hashCode6;
    }
    if (this.EndTime != 0L)
    {
      int num8 = hashCode1;
      num6 = this.EndTime;
      int hashCode7 = num6.GetHashCode();
      hashCode1 = num8 ^ hashCode7;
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
    if (this.OrderID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.OrderID);
    }
    if (this.LowCount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.LowCount);
    }
    if (this.MidCount != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.MidCount);
    }
    if (this.HighCount != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.HighCount);
    }
    if (this.StartTime != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.StartTime);
    }
    if (this.EndTime != 0L)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt64(this.EndTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.OrderID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.OrderID);
    if (this.LowCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LowCount);
    if (this.MidCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MidCount);
    if (this.HighCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.HighCount);
    if (this.StartTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.StartTime);
    if (this.EndTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.EndTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PurchaseRivenModInfoResponse other)
  {
    if (other == null)
      return;
    if (other.OrderID != 0)
      this.OrderID = other.OrderID;
    if (other.LowCount != 0)
      this.LowCount = other.LowCount;
    if (other.MidCount != 0)
      this.MidCount = other.MidCount;
    if (other.HighCount != 0)
      this.HighCount = other.HighCount;
    if (other.StartTime != 0L)
      this.StartTime = other.StartTime;
    if (other.EndTime != 0L)
      this.EndTime = other.EndTime;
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
          this.OrderID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.LowCount = input.ReadInt32();
          continue;
        case 24:
          this.MidCount = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.HighCount = input.ReadInt32();
          continue;
        case 40:
          this.StartTime = input.ReadInt64();
          continue;
        case 48 /*0x30*/:
          this.EndTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

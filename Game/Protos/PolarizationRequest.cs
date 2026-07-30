// Decompiled with JetBrains decompiler
// Type: Protos.PolarizationRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PolarizationRequest : 
  IMessage<PolarizationRequest>,
  IMessage,
  IEquatable<PolarizationRequest>,
  IDeepCloneable<PolarizationRequest>
{
  private static readonly MessageParser<PolarizationRequest> _parser = new MessageParser<PolarizationRequest>((Func<PolarizationRequest>) (() => new PolarizationRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemTypeFieldNumber = 1;
  private int itemType_;
  public const int CarrierSeqIDFieldNumber = 2;
  private int carrierSeqID_;
  public const int SlotFieldNumber = 3;
  private int slot_;
  public const int PolarityTypeFieldNumber = 4;
  private int polarityType_;
  public const int IsRankHoldFieldNumber = 5;
  private bool isRankHold_;

  [DebuggerNonUserCode]
  public static MessageParser<PolarizationRequest> Parser => PolarizationRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[15];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PolarizationRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public PolarizationRequest()
  {
  }

  [DebuggerNonUserCode]
  public PolarizationRequest(PolarizationRequest other)
    : this()
  {
    this.itemType_ = other.itemType_;
    this.carrierSeqID_ = other.carrierSeqID_;
    this.slot_ = other.slot_;
    this.polarityType_ = other.polarityType_;
    this.isRankHold_ = other.isRankHold_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PolarizationRequest Clone() => new PolarizationRequest(this);

  [DebuggerNonUserCode]
  public int ItemType
  {
    get => this.itemType_;
    set => this.itemType_ = value;
  }

  [DebuggerNonUserCode]
  public int CarrierSeqID
  {
    get => this.carrierSeqID_;
    set => this.carrierSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int Slot
  {
    get => this.slot_;
    set => this.slot_ = value;
  }

  [DebuggerNonUserCode]
  public int PolarityType
  {
    get => this.polarityType_;
    set => this.polarityType_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsRankHold
  {
    get => this.isRankHold_;
    set => this.isRankHold_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PolarizationRequest);

  [DebuggerNonUserCode]
  public bool Equals(PolarizationRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemType == other.ItemType && this.CarrierSeqID == other.CarrierSeqID && this.Slot == other.Slot && this.PolarityType == other.PolarityType && this.IsRankHold == other.IsRankHold && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ItemType != 0)
    {
      int num2 = hashCode1;
      num1 = this.ItemType;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.CarrierSeqID != 0)
    {
      int num3 = hashCode1;
      num1 = this.CarrierSeqID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Slot != 0)
    {
      int num4 = hashCode1;
      num1 = this.Slot;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.PolarityType != 0)
    {
      int num5 = hashCode1;
      num1 = this.PolarityType;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.IsRankHold)
      hashCode1 ^= this.IsRankHold.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ItemType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemType);
    }
    if (this.CarrierSeqID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CarrierSeqID);
    }
    if (this.Slot != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Slot);
    }
    if (this.PolarityType != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.PolarityType);
    }
    if (this.IsRankHold)
    {
      output.WriteRawTag((byte) 40);
      output.WriteBool(this.IsRankHold);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemType);
    if (this.CarrierSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CarrierSeqID);
    if (this.Slot != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Slot);
    if (this.PolarityType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PolarityType);
    if (this.IsRankHold)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PolarizationRequest other)
  {
    if (other == null)
      return;
    if (other.ItemType != 0)
      this.ItemType = other.ItemType;
    if (other.CarrierSeqID != 0)
      this.CarrierSeqID = other.CarrierSeqID;
    if (other.Slot != 0)
      this.Slot = other.Slot;
    if (other.PolarityType != 0)
      this.PolarityType = other.PolarityType;
    if (other.IsRankHold)
      this.IsRankHold = other.IsRankHold;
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
          this.ItemType = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.CarrierSeqID = input.ReadInt32();
          continue;
        case 24:
          this.Slot = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.PolarityType = input.ReadInt32();
          continue;
        case 40:
          this.IsRankHold = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

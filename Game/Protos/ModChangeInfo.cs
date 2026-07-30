// Decompiled with JetBrains decompiler
// Type: Protos.ModChangeInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ModChangeInfo : 
  IMessage<ModChangeInfo>,
  IMessage,
  IEquatable<ModChangeInfo>,
  IDeepCloneable<ModChangeInfo>
{
  private static readonly MessageParser<ModChangeInfo> _parser = new MessageParser<ModChangeInfo>((Func<ModChangeInfo>) (() => new ModChangeInfo()));
  private UnknownFieldSet _unknownFields;
  public const int CarrierSeqIDFieldNumber = 1;
  private int carrierSeqID_;
  public const int ModSeqIDFieldNumber = 2;
  private int modSeqID_;
  public const int SlotFieldNumber = 3;
  private int slot_;
  public const int CarrierGroupIDFieldNumber = 4;
  private int carrierGroupID_;
  public const int ItemTypeFieldNumber = 5;
  private int itemType_;

  [DebuggerNonUserCode]
  public static MessageParser<ModChangeInfo> Parser => ModChangeInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModChangeInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModChangeInfo()
  {
  }

  [DebuggerNonUserCode]
  public ModChangeInfo(ModChangeInfo other)
    : this()
  {
    this.carrierSeqID_ = other.carrierSeqID_;
    this.modSeqID_ = other.modSeqID_;
    this.slot_ = other.slot_;
    this.carrierGroupID_ = other.carrierGroupID_;
    this.itemType_ = other.itemType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModChangeInfo Clone() => new ModChangeInfo(this);

  [DebuggerNonUserCode]
  public int CarrierSeqID
  {
    get => this.carrierSeqID_;
    set => this.carrierSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ModSeqID
  {
    get => this.modSeqID_;
    set => this.modSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int Slot
  {
    get => this.slot_;
    set => this.slot_ = value;
  }

  [DebuggerNonUserCode]
  public int CarrierGroupID
  {
    get => this.carrierGroupID_;
    set => this.carrierGroupID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemType
  {
    get => this.itemType_;
    set => this.itemType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModChangeInfo);

  [DebuggerNonUserCode]
  public bool Equals(ModChangeInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CarrierSeqID == other.CarrierSeqID && this.ModSeqID == other.ModSeqID && this.Slot == other.Slot && this.CarrierGroupID == other.CarrierGroupID && this.ItemType == other.ItemType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CarrierSeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.CarrierSeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ModSeqID != 0)
    {
      int num3 = hashCode1;
      num1 = this.ModSeqID;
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
    if (this.CarrierGroupID != 0)
    {
      int num5 = hashCode1;
      num1 = this.CarrierGroupID;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.ItemType != 0)
    {
      int num6 = hashCode1;
      num1 = this.ItemType;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num6 ^ hashCode6;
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
    if (this.CarrierSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CarrierSeqID);
    }
    if (this.ModSeqID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ModSeqID);
    }
    if (this.Slot != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Slot);
    }
    if (this.CarrierGroupID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.CarrierGroupID);
    }
    if (this.ItemType != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.ItemType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CarrierSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CarrierSeqID);
    if (this.ModSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ModSeqID);
    if (this.Slot != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Slot);
    if (this.CarrierGroupID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CarrierGroupID);
    if (this.ItemType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModChangeInfo other)
  {
    if (other == null)
      return;
    if (other.CarrierSeqID != 0)
      this.CarrierSeqID = other.CarrierSeqID;
    if (other.ModSeqID != 0)
      this.ModSeqID = other.ModSeqID;
    if (other.Slot != 0)
      this.Slot = other.Slot;
    if (other.CarrierGroupID != 0)
      this.CarrierGroupID = other.CarrierGroupID;
    if (other.ItemType != 0)
      this.ItemType = other.ItemType;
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
          this.CarrierSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ModSeqID = input.ReadInt32();
          continue;
        case 24:
          this.Slot = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.CarrierGroupID = input.ReadInt32();
          continue;
        case 40:
          this.ItemType = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

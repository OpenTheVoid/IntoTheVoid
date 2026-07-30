// Decompiled with JetBrains decompiler
// Type: Protos.ProductionDevice
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProductionDevice : 
  IMessage<ProductionDevice>,
  IMessage,
  IEquatable<ProductionDevice>,
  IDeepCloneable<ProductionDevice>
{
  private static readonly MessageParser<ProductionDevice> _parser = new MessageParser<ProductionDevice>((Func<ProductionDevice>) (() => new ProductionDevice()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private long id_;
  public const int DeviceIdFieldNumber = 2;
  private int deviceId_;
  public const int LevelFieldNumber = 3;
  private int level_;
  public const int ResIdFieldNumber = 4;
  private int resId_;
  public const int CalStartTimeFieldNumber = 6;
  private long calStartTime_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductionDevice> Parser => ProductionDevice._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProductionReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductionDevice.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductionDevice()
  {
  }

  [DebuggerNonUserCode]
  public ProductionDevice(ProductionDevice other)
    : this()
  {
    this.id_ = other.id_;
    this.deviceId_ = other.deviceId_;
    this.level_ = other.level_;
    this.resId_ = other.resId_;
    this.calStartTime_ = other.calStartTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductionDevice Clone() => new ProductionDevice(this);

  [DebuggerNonUserCode]
  public long Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public int DeviceId
  {
    get => this.deviceId_;
    set => this.deviceId_ = value;
  }

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public int ResId
  {
    get => this.resId_;
    set => this.resId_ = value;
  }

  [DebuggerNonUserCode]
  public long CalStartTime
  {
    get => this.calStartTime_;
    set => this.calStartTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProductionDevice);

  [DebuggerNonUserCode]
  public bool Equals(ProductionDevice other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.DeviceId == other.DeviceId && this.Level == other.Level && this.ResId == other.ResId && this.CalStartTime == other.CalStartTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    long num1;
    if (this.Id != 0L)
    {
      int num2 = hashCode1;
      num1 = this.Id;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    int num3;
    if (this.DeviceId != 0)
    {
      int num4 = hashCode1;
      num3 = this.DeviceId;
      int hashCode3 = num3.GetHashCode();
      hashCode1 = num4 ^ hashCode3;
    }
    if (this.Level != 0)
    {
      int num5 = hashCode1;
      num3 = this.Level;
      int hashCode4 = num3.GetHashCode();
      hashCode1 = num5 ^ hashCode4;
    }
    if (this.ResId != 0)
    {
      int num6 = hashCode1;
      num3 = this.ResId;
      int hashCode5 = num3.GetHashCode();
      hashCode1 = num6 ^ hashCode5;
    }
    if (this.CalStartTime != 0L)
    {
      int num7 = hashCode1;
      num1 = this.CalStartTime;
      int hashCode6 = num1.GetHashCode();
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
    if (this.Id != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.Id);
    }
    if (this.DeviceId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.DeviceId);
    }
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Level);
    }
    if (this.ResId != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ResId);
    }
    if (this.CalStartTime != 0L)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt64(this.CalStartTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Id != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Id);
    if (this.DeviceId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.DeviceId);
    if (this.Level != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.ResId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ResId);
    if (this.CalStartTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.CalStartTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductionDevice other)
  {
    if (other == null)
      return;
    if (other.Id != 0L)
      this.Id = other.Id;
    if (other.DeviceId != 0)
      this.DeviceId = other.DeviceId;
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.ResId != 0)
      this.ResId = other.ResId;
    if (other.CalStartTime != 0L)
      this.CalStartTime = other.CalStartTime;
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
          this.Id = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.DeviceId = input.ReadInt32();
          continue;
        case 24:
          this.Level = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.ResId = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.CalStartTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.ProductionInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProductionInfo : 
  IMessage<ProductionInfo>,
  IMessage,
  IEquatable<ProductionInfo>,
  IDeepCloneable<ProductionInfo>
{
  private static readonly MessageParser<ProductionInfo> _parser = new MessageParser<ProductionInfo>((Func<ProductionInfo>) (() => new ProductionInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ReactorSlotFieldNumber = 1;
  private int reactorSlot_;
  public const int MaterialIDFieldNumber = 2;
  private int materialID_;
  public const int ProductionFieldNumber = 3;
  private float production_;
  public const int StartCalculateTimestampFieldNumber = 4;
  private long startCalculateTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductionInfo> Parser => ProductionInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReactorReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductionInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductionInfo()
  {
  }

  [DebuggerNonUserCode]
  public ProductionInfo(ProductionInfo other)
    : this()
  {
    this.reactorSlot_ = other.reactorSlot_;
    this.materialID_ = other.materialID_;
    this.production_ = other.production_;
    this.startCalculateTimestamp_ = other.startCalculateTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductionInfo Clone() => new ProductionInfo(this);

  [DebuggerNonUserCode]
  public int ReactorSlot
  {
    get => this.reactorSlot_;
    set => this.reactorSlot_ = value;
  }

  [DebuggerNonUserCode]
  public int MaterialID
  {
    get => this.materialID_;
    set => this.materialID_ = value;
  }

  [DebuggerNonUserCode]
  public float Production
  {
    get => this.production_;
    set => this.production_ = value;
  }

  [DebuggerNonUserCode]
  public long StartCalculateTimestamp
  {
    get => this.startCalculateTimestamp_;
    set => this.startCalculateTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProductionInfo);

  [DebuggerNonUserCode]
  public bool Equals(ProductionInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ReactorSlot == other.ReactorSlot && this.MaterialID == other.MaterialID && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Production, other.Production) && this.StartCalculateTimestamp == other.StartCalculateTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ReactorSlot != 0)
    {
      int num2 = hashCode1;
      num1 = this.ReactorSlot;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.MaterialID != 0)
    {
      int num3 = hashCode1;
      num1 = this.MaterialID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if ((double) this.Production != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Production);
    if (this.StartCalculateTimestamp != 0L)
      hashCode1 ^= this.StartCalculateTimestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ReactorSlot != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ReactorSlot);
    }
    if (this.MaterialID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.MaterialID);
    }
    if ((double) this.Production != 0.0)
    {
      output.WriteRawTag((byte) 29);
      output.WriteFloat(this.Production);
    }
    if (this.StartCalculateTimestamp != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.StartCalculateTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ReactorSlot != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ReactorSlot);
    if (this.MaterialID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MaterialID);
    if ((double) this.Production != 0.0)
      size += 5;
    if (this.StartCalculateTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.StartCalculateTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductionInfo other)
  {
    if (other == null)
      return;
    if (other.ReactorSlot != 0)
      this.ReactorSlot = other.ReactorSlot;
    if (other.MaterialID != 0)
      this.MaterialID = other.MaterialID;
    if ((double) other.Production != 0.0)
      this.Production = other.Production;
    if (other.StartCalculateTimestamp != 0L)
      this.StartCalculateTimestamp = other.StartCalculateTimestamp;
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
          this.ReactorSlot = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.MaterialID = input.ReadInt32();
          continue;
        case 29:
          this.Production = input.ReadFloat();
          continue;
        case 32 /*0x20*/:
          this.StartCalculateTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

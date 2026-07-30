// Decompiled with JetBrains decompiler
// Type: Protos.SettleData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SettleData : 
  IMessage<SettleData>,
  IMessage,
  IEquatable<SettleData>,
  IDeepCloneable<SettleData>
{
  private static readonly MessageParser<SettleData> _parser = new MessageParser<SettleData>((Func<SettleData>) (() => new SettleData()));
  private UnknownFieldSet _unknownFields;
  public const int MapCountFieldNumber = 1;
  private int mapCount_;
  public const int ChestAmountFieldNumber = 2;
  private int chestAmount_;

  [DebuggerNonUserCode]
  public static MessageParser<SettleData> Parser => SettleData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SettleData.Descriptor;
  }

  [DebuggerNonUserCode]
  public SettleData()
  {
  }

  [DebuggerNonUserCode]
  public SettleData(SettleData other)
    : this()
  {
    this.mapCount_ = other.mapCount_;
    this.chestAmount_ = other.chestAmount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SettleData Clone() => new SettleData(this);

  [DebuggerNonUserCode]
  public int MapCount
  {
    get => this.mapCount_;
    set => this.mapCount_ = value;
  }

  [DebuggerNonUserCode]
  public int ChestAmount
  {
    get => this.chestAmount_;
    set => this.chestAmount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SettleData);

  [DebuggerNonUserCode]
  public bool Equals(SettleData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MapCount == other.MapCount && this.ChestAmount == other.ChestAmount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.MapCount != 0)
    {
      int num2 = hashCode1;
      num1 = this.MapCount;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ChestAmount != 0)
    {
      int num3 = hashCode1;
      num1 = this.ChestAmount;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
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
    if (this.MapCount != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.MapCount);
    }
    if (this.ChestAmount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ChestAmount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MapCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MapCount);
    if (this.ChestAmount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ChestAmount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SettleData other)
  {
    if (other == null)
      return;
    if (other.MapCount != 0)
      this.MapCount = other.MapCount;
    if (other.ChestAmount != 0)
      this.ChestAmount = other.ChestAmount;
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
          this.MapCount = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ChestAmount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

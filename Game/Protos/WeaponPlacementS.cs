// Decompiled with JetBrains decompiler
// Type: Protos.WeaponPlacementS
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class WeaponPlacementS : 
  IMessage<WeaponPlacementS>,
  IMessage,
  IEquatable<WeaponPlacementS>,
  IDeepCloneable<WeaponPlacementS>
{
  private static readonly MessageParser<WeaponPlacementS> _parser = new MessageParser<WeaponPlacementS>((Func<WeaponPlacementS>) (() => new WeaponPlacementS()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDFieldNumber = 1;
  private int itemID_;
  public const int StartXFieldNumber = 2;
  private int startX_;
  public const int StartYFieldNumber = 3;
  private int startY_;
  public const int DirectionFieldNumber = 4;
  private int direction_;

  [DebuggerNonUserCode]
  public static MessageParser<WeaponPlacementS> Parser => WeaponPlacementS._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[120];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeaponPlacementS.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeaponPlacementS()
  {
  }

  [DebuggerNonUserCode]
  public WeaponPlacementS(WeaponPlacementS other)
    : this()
  {
    this.itemID_ = other.itemID_;
    this.startX_ = other.startX_;
    this.startY_ = other.startY_;
    this.direction_ = other.direction_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeaponPlacementS Clone() => new WeaponPlacementS(this);

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int StartX
  {
    get => this.startX_;
    set => this.startX_ = value;
  }

  [DebuggerNonUserCode]
  public int StartY
  {
    get => this.startY_;
    set => this.startY_ = value;
  }

  [DebuggerNonUserCode]
  public int Direction
  {
    get => this.direction_;
    set => this.direction_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WeaponPlacementS);

  [DebuggerNonUserCode]
  public bool Equals(WeaponPlacementS other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemID == other.ItemID && this.StartX == other.StartX && this.StartY == other.StartY && this.Direction == other.Direction && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ItemID != 0)
    {
      int num2 = hashCode1;
      num1 = this.ItemID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.StartX != 0)
    {
      int num3 = hashCode1;
      num1 = this.StartX;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.StartY != 0)
    {
      int num4 = hashCode1;
      num1 = this.StartY;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.Direction != 0)
    {
      int num5 = hashCode1;
      num1 = this.Direction;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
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
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemID);
    }
    if (this.StartX != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.StartX);
    }
    if (this.StartY != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.StartY);
    }
    if (this.Direction != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Direction);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.StartX != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StartX);
    if (this.StartY != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StartY);
    if (this.Direction != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Direction);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WeaponPlacementS other)
  {
    if (other == null)
      return;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.StartX != 0)
      this.StartX = other.StartX;
    if (other.StartY != 0)
      this.StartY = other.StartY;
    if (other.Direction != 0)
      this.Direction = other.Direction;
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
          this.ItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.StartX = input.ReadInt32();
          continue;
        case 24:
          this.StartY = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Direction = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

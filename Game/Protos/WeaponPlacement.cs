// Decompiled with JetBrains decompiler
// Type: Protos.WeaponPlacement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class WeaponPlacement : 
  IMessage<WeaponPlacement>,
  IMessage,
  IEquatable<WeaponPlacement>,
  IDeepCloneable<WeaponPlacement>
{
  private static readonly MessageParser<WeaponPlacement> _parser = new MessageParser<WeaponPlacement>((Func<WeaponPlacement>) (() => new WeaponPlacement()));
  private UnknownFieldSet _unknownFields;
  public const int StartXFieldNumber = 1;
  private int startX_;
  public const int StartYFieldNumber = 2;
  private int startY_;
  public const int DirectionFieldNumber = 3;
  private int direction_;

  [DebuggerNonUserCode]
  public static MessageParser<WeaponPlacement> Parser => WeaponPlacement._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[187];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeaponPlacement.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeaponPlacement()
  {
  }

  [DebuggerNonUserCode]
  public WeaponPlacement(WeaponPlacement other)
    : this()
  {
    this.startX_ = other.startX_;
    this.startY_ = other.startY_;
    this.direction_ = other.direction_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeaponPlacement Clone() => new WeaponPlacement(this);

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
  public override bool Equals(object other) => this.Equals(other as WeaponPlacement);

  [DebuggerNonUserCode]
  public bool Equals(WeaponPlacement other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.StartX == other.StartX && this.StartY == other.StartY && this.Direction == other.Direction && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.StartX != 0)
    {
      int num2 = hashCode1;
      num1 = this.StartX;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.StartY != 0)
    {
      int num3 = hashCode1;
      num1 = this.StartY;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Direction != 0)
    {
      int num4 = hashCode1;
      num1 = this.Direction;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.StartX != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.StartX);
    }
    if (this.StartY != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.StartY);
    }
    if (this.Direction != 0)
    {
      output.WriteRawTag((byte) 24);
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
  public void MergeFrom(WeaponPlacement other)
  {
    if (other == null)
      return;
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
          this.StartX = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.StartY = input.ReadInt32();
          continue;
        case 24:
          this.Direction = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.CS_MonsterMove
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

public sealed class CS_MonsterMove : 
  IMessage<CS_MonsterMove>,
  IMessage,
  IEquatable<CS_MonsterMove>,
  IDeepCloneable<CS_MonsterMove>
{
  private static readonly MessageParser<CS_MonsterMove> _parser = new MessageParser<CS_MonsterMove>((Func<CS_MonsterMove>) (() => new CS_MonsterMove()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int XFieldNumber = 2;
  private float x_;
  public const int YFieldNumber = 3;
  private float y_;
  public const int ZFieldNumber = 4;
  private float z_;
  public const int RxFieldNumber = 5;
  private float rx_;
  public const int RyFieldNumber = 6;
  private float ry_;
  public const int RzFieldNumber = 7;
  private float rz_;
  public const int RichAiSpeedFieldNumber = 8;
  private float richAiSpeed_;
  public const int RichAiDestXFieldNumber = 9;
  private float richAiDestX_;
  public const int RichAiDestYFieldNumber = 10;
  private float richAiDestY_;
  public const int RichAiDestZFieldNumber = 11;
  private float richAiDestZ_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_MonsterMove> Parser => CS_MonsterMove._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[15];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_MonsterMove.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_MonsterMove()
  {
  }

  [DebuggerNonUserCode]
  public CS_MonsterMove(CS_MonsterMove other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.x_ = other.x_;
    this.y_ = other.y_;
    this.z_ = other.z_;
    this.rx_ = other.rx_;
    this.ry_ = other.ry_;
    this.rz_ = other.rz_;
    this.richAiSpeed_ = other.richAiSpeed_;
    this.richAiDestX_ = other.richAiDestX_;
    this.richAiDestY_ = other.richAiDestY_;
    this.richAiDestZ_ = other.richAiDestZ_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_MonsterMove Clone() => new CS_MonsterMove(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public float X
  {
    get => this.x_;
    set => this.x_ = value;
  }

  [DebuggerNonUserCode]
  public float Y
  {
    get => this.y_;
    set => this.y_ = value;
  }

  [DebuggerNonUserCode]
  public float Z
  {
    get => this.z_;
    set => this.z_ = value;
  }

  [DebuggerNonUserCode]
  public float Rx
  {
    get => this.rx_;
    set => this.rx_ = value;
  }

  [DebuggerNonUserCode]
  public float Ry
  {
    get => this.ry_;
    set => this.ry_ = value;
  }

  [DebuggerNonUserCode]
  public float Rz
  {
    get => this.rz_;
    set => this.rz_ = value;
  }

  [DebuggerNonUserCode]
  public float RichAiSpeed
  {
    get => this.richAiSpeed_;
    set => this.richAiSpeed_ = value;
  }

  [DebuggerNonUserCode]
  public float RichAiDestX
  {
    get => this.richAiDestX_;
    set => this.richAiDestX_ = value;
  }

  [DebuggerNonUserCode]
  public float RichAiDestY
  {
    get => this.richAiDestY_;
    set => this.richAiDestY_ = value;
  }

  [DebuggerNonUserCode]
  public float RichAiDestZ
  {
    get => this.richAiDestZ_;
    set => this.richAiDestZ_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_MonsterMove);

  [DebuggerNonUserCode]
  public bool Equals(CS_MonsterMove other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.X, other.X) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Y, other.Y) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Z, other.Z) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Rx, other.Rx) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Ry, other.Ry) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Rz, other.Rz) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.RichAiSpeed, other.RichAiSpeed) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.RichAiDestX, other.RichAiDestX) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.RichAiDestY, other.RichAiDestY) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.RichAiDestZ, other.RichAiDestZ) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.NetworkedId != 0)
      hashCode ^= this.NetworkedId.GetHashCode();
    if ((double) this.X != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.X);
    if ((double) this.Y != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Y);
    if ((double) this.Z != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Z);
    if ((double) this.Rx != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Rx);
    if ((double) this.Ry != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Ry);
    if ((double) this.Rz != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Rz);
    if ((double) this.RichAiSpeed != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.RichAiSpeed);
    if ((double) this.RichAiDestX != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.RichAiDestX);
    if ((double) this.RichAiDestY != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.RichAiDestY);
    if ((double) this.RichAiDestZ != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.RichAiDestZ);
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if ((double) this.X != 0.0)
    {
      output.WriteRawTag((byte) 21);
      output.WriteFloat(this.X);
    }
    if ((double) this.Y != 0.0)
    {
      output.WriteRawTag((byte) 29);
      output.WriteFloat(this.Y);
    }
    if ((double) this.Z != 0.0)
    {
      output.WriteRawTag((byte) 37);
      output.WriteFloat(this.Z);
    }
    if ((double) this.Rx != 0.0)
    {
      output.WriteRawTag((byte) 45);
      output.WriteFloat(this.Rx);
    }
    if ((double) this.Ry != 0.0)
    {
      output.WriteRawTag((byte) 53);
      output.WriteFloat(this.Ry);
    }
    if ((double) this.Rz != 0.0)
    {
      output.WriteRawTag((byte) 61);
      output.WriteFloat(this.Rz);
    }
    if ((double) this.RichAiSpeed != 0.0)
    {
      output.WriteRawTag((byte) 69);
      output.WriteFloat(this.RichAiSpeed);
    }
    if ((double) this.RichAiDestX != 0.0)
    {
      output.WriteRawTag((byte) 77);
      output.WriteFloat(this.RichAiDestX);
    }
    if ((double) this.RichAiDestY != 0.0)
    {
      output.WriteRawTag((byte) 85);
      output.WriteFloat(this.RichAiDestY);
    }
    if ((double) this.RichAiDestZ != 0.0)
    {
      output.WriteRawTag((byte) 93);
      output.WriteFloat(this.RichAiDestZ);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if ((double) this.X != 0.0)
      size += 5;
    if ((double) this.Y != 0.0)
      size += 5;
    if ((double) this.Z != 0.0)
      size += 5;
    if ((double) this.Rx != 0.0)
      size += 5;
    if ((double) this.Ry != 0.0)
      size += 5;
    if ((double) this.Rz != 0.0)
      size += 5;
    if ((double) this.RichAiSpeed != 0.0)
      size += 5;
    if ((double) this.RichAiDestX != 0.0)
      size += 5;
    if ((double) this.RichAiDestY != 0.0)
      size += 5;
    if ((double) this.RichAiDestZ != 0.0)
      size += 5;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_MonsterMove other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if ((double) other.X != 0.0)
      this.X = other.X;
    if ((double) other.Y != 0.0)
      this.Y = other.Y;
    if ((double) other.Z != 0.0)
      this.Z = other.Z;
    if ((double) other.Rx != 0.0)
      this.Rx = other.Rx;
    if ((double) other.Ry != 0.0)
      this.Ry = other.Ry;
    if ((double) other.Rz != 0.0)
      this.Rz = other.Rz;
    if ((double) other.RichAiSpeed != 0.0)
      this.RichAiSpeed = other.RichAiSpeed;
    if ((double) other.RichAiDestX != 0.0)
      this.RichAiDestX = other.RichAiDestX;
    if ((double) other.RichAiDestY != 0.0)
      this.RichAiDestY = other.RichAiDestY;
    if ((double) other.RichAiDestZ != 0.0)
      this.RichAiDestZ = other.RichAiDestZ;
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
          this.NetworkedId = input.ReadInt32();
          continue;
        case 21:
          this.X = input.ReadFloat();
          continue;
        case 29:
          this.Y = input.ReadFloat();
          continue;
        case 37:
          this.Z = input.ReadFloat();
          continue;
        case 45:
          this.Rx = input.ReadFloat();
          continue;
        case 53:
          this.Ry = input.ReadFloat();
          continue;
        case 61:
          this.Rz = input.ReadFloat();
          continue;
        case 69:
          this.RichAiSpeed = input.ReadFloat();
          continue;
        case 77:
          this.RichAiDestX = input.ReadFloat();
          continue;
        case 85:
          this.RichAiDestY = input.ReadFloat();
          continue;
        case 93:
          this.RichAiDestZ = input.ReadFloat();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

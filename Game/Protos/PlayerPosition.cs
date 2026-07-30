// Decompiled with JetBrains decompiler
// Type: Protos.PlayerPosition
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

public sealed class PlayerPosition : 
  IMessage<PlayerPosition>,
  IMessage,
  IEquatable<PlayerPosition>,
  IDeepCloneable<PlayerPosition>
{
  private static readonly MessageParser<PlayerPosition> _parser = new MessageParser<PlayerPosition>((Func<PlayerPosition>) (() => new PlayerPosition()));
  private UnknownFieldSet _unknownFields;
  public const int XFieldNumber = 1;
  private float x_;
  public const int YFieldNumber = 2;
  private float y_;
  public const int ZFieldNumber = 3;
  private float z_;

  [DebuggerNonUserCode]
  public static MessageParser<PlayerPosition> Parser => PlayerPosition._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[78];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlayerPosition.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlayerPosition()
  {
  }

  [DebuggerNonUserCode]
  public PlayerPosition(PlayerPosition other)
    : this()
  {
    this.x_ = other.x_;
    this.y_ = other.y_;
    this.z_ = other.z_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlayerPosition Clone() => new PlayerPosition(this);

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
  public override bool Equals(object other) => this.Equals(other as PlayerPosition);

  [DebuggerNonUserCode]
  public bool Equals(PlayerPosition other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.X, other.X) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Y, other.Y) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Z, other.Z) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if ((double) this.X != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.X);
    if ((double) this.Y != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Y);
    if ((double) this.Z != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Z);
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if ((double) this.X != 0.0)
    {
      output.WriteRawTag((byte) 13);
      output.WriteFloat(this.X);
    }
    if ((double) this.Y != 0.0)
    {
      output.WriteRawTag((byte) 21);
      output.WriteFloat(this.Y);
    }
    if ((double) this.Z != 0.0)
    {
      output.WriteRawTag((byte) 29);
      output.WriteFloat(this.Z);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if ((double) this.X != 0.0)
      size += 5;
    if ((double) this.Y != 0.0)
      size += 5;
    if ((double) this.Z != 0.0)
      size += 5;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlayerPosition other)
  {
    if (other == null)
      return;
    if ((double) other.X != 0.0)
      this.X = other.X;
    if ((double) other.Y != 0.0)
      this.Y = other.Y;
    if ((double) other.Z != 0.0)
      this.Z = other.Z;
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
        case 13:
          this.X = input.ReadFloat();
          continue;
        case 21:
          this.Y = input.ReadFloat();
          continue;
        case 29:
          this.Z = input.ReadFloat();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

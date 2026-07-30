// Decompiled with JetBrains decompiler
// Type: Protos.HitFlyData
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

public sealed class HitFlyData : 
  IMessage<HitFlyData>,
  IMessage,
  IEquatable<HitFlyData>,
  IDeepCloneable<HitFlyData>
{
  private static readonly MessageParser<HitFlyData> _parser = new MessageParser<HitFlyData>((Func<HitFlyData>) (() => new HitFlyData()));
  private UnknownFieldSet _unknownFields;
  public const int VelocityFieldNumber = 1;
  private v3 velocity_;
  public const int DurationFieldNumber = 2;
  private int duration_;
  public const int StopLayerFieldNumber = 3;
  private int stopLayer_;
  public const int StuckLayerFieldNumber = 4;
  private int stuckLayer_;
  public const int GravityFieldNumber = 5;
  private float gravity_;
  public const int DamageValueFieldNumber = 6;
  private float damageValue_;

  [DebuggerNonUserCode]
  public static MessageParser<HitFlyData> Parser => HitFlyData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[50];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => HitFlyData.Descriptor;
  }

  [DebuggerNonUserCode]
  public HitFlyData()
  {
  }

  [DebuggerNonUserCode]
  public HitFlyData(HitFlyData other)
    : this()
  {
    this.velocity_ = other.velocity_ != null ? other.velocity_.Clone() : (v3) null;
    this.duration_ = other.duration_;
    this.stopLayer_ = other.stopLayer_;
    this.stuckLayer_ = other.stuckLayer_;
    this.gravity_ = other.gravity_;
    this.damageValue_ = other.damageValue_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public HitFlyData Clone() => new HitFlyData(this);

  [DebuggerNonUserCode]
  public v3 Velocity
  {
    get => this.velocity_;
    set => this.velocity_ = value;
  }

  [DebuggerNonUserCode]
  public int Duration
  {
    get => this.duration_;
    set => this.duration_ = value;
  }

  [DebuggerNonUserCode]
  public int StopLayer
  {
    get => this.stopLayer_;
    set => this.stopLayer_ = value;
  }

  [DebuggerNonUserCode]
  public int StuckLayer
  {
    get => this.stuckLayer_;
    set => this.stuckLayer_ = value;
  }

  [DebuggerNonUserCode]
  public float Gravity
  {
    get => this.gravity_;
    set => this.gravity_ = value;
  }

  [DebuggerNonUserCode]
  public float DamageValue
  {
    get => this.damageValue_;
    set => this.damageValue_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as HitFlyData);

  [DebuggerNonUserCode]
  public bool Equals(HitFlyData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Velocity, (object) other.Velocity) && this.Duration == other.Duration && this.StopLayer == other.StopLayer && this.StuckLayer == other.StuckLayer && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Gravity, other.Gravity) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.DamageValue, other.DamageValue) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.velocity_ != null)
      hashCode1 ^= this.Velocity.GetHashCode();
    int num1;
    if (this.Duration != 0)
    {
      int num2 = hashCode1;
      num1 = this.Duration;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.StopLayer != 0)
    {
      int num3 = hashCode1;
      num1 = this.StopLayer;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.StuckLayer != 0)
    {
      int num4 = hashCode1;
      num1 = this.StuckLayer;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if ((double) this.Gravity != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Gravity);
    if ((double) this.DamageValue != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.DamageValue);
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.velocity_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Velocity);
    }
    if (this.Duration != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Duration);
    }
    if (this.StopLayer != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.StopLayer);
    }
    if (this.StuckLayer != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.StuckLayer);
    }
    if ((double) this.Gravity != 0.0)
    {
      output.WriteRawTag((byte) 45);
      output.WriteFloat(this.Gravity);
    }
    if ((double) this.DamageValue != 0.0)
    {
      output.WriteRawTag((byte) 53);
      output.WriteFloat(this.DamageValue);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.velocity_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Velocity);
    if (this.Duration != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Duration);
    if (this.StopLayer != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StopLayer);
    if (this.StuckLayer != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StuckLayer);
    if ((double) this.Gravity != 0.0)
      size += 5;
    if ((double) this.DamageValue != 0.0)
      size += 5;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(HitFlyData other)
  {
    if (other == null)
      return;
    if (other.velocity_ != null)
    {
      if (this.velocity_ == null)
        this.Velocity = new v3();
      this.Velocity.MergeFrom(other.Velocity);
    }
    if (other.Duration != 0)
      this.Duration = other.Duration;
    if (other.StopLayer != 0)
      this.StopLayer = other.StopLayer;
    if (other.StuckLayer != 0)
      this.StuckLayer = other.StuckLayer;
    if ((double) other.Gravity != 0.0)
      this.Gravity = other.Gravity;
    if ((double) other.DamageValue != 0.0)
      this.DamageValue = other.DamageValue;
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
        case 10:
          if (this.velocity_ == null)
            this.Velocity = new v3();
          input.ReadMessage((IMessage) this.Velocity);
          continue;
        case 16 /*0x10*/:
          this.Duration = input.ReadInt32();
          continue;
        case 24:
          this.StopLayer = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.StuckLayer = input.ReadInt32();
          continue;
        case 45:
          this.Gravity = input.ReadFloat();
          continue;
        case 53:
          this.DamageValue = input.ReadFloat();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

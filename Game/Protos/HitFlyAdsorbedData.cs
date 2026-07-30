// Decompiled with JetBrains decompiler
// Type: Protos.HitFlyAdsorbedData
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

public sealed class HitFlyAdsorbedData : 
  IMessage<HitFlyAdsorbedData>,
  IMessage,
  IEquatable<HitFlyAdsorbedData>,
  IDeepCloneable<HitFlyAdsorbedData>
{
  private static readonly MessageParser<HitFlyAdsorbedData> _parser = new MessageParser<HitFlyAdsorbedData>((Func<HitFlyAdsorbedData>) (() => new HitFlyAdsorbedData()));
  private UnknownFieldSet _unknownFields;
  public const int VelocityFieldNumber = 1;
  private v3 velocity_;
  public const int DurationFieldNumber = 2;
  private int duration_;
  public const int StopLayerFieldNumber = 3;
  private int stopLayer_;
  public const int StuckLayerFieldNumber = 4;
  private int stuckLayer_;
  public const int ForceFieldNumber = 5;
  private float force_;
  public const int FollowTargetNidFieldNumber = 6;
  private int followTargetNid_;
  public const int StickOnGroundFieldNumber = 7;
  private bool stickOnGround_;
  public const int HitFlyDurationFieldNumber = 8;
  private int hitFlyDuration_;
  public const int AdsorptionIntervalFieldNumber = 9;
  private int adsorptionInterval_;
  public const int AdsorbMoveDurationFieldNumber = 10;
  private int adsorbMoveDuration_;
  public const int UseRealtimeTargetFieldNumber = 11;
  private bool useRealtimeTarget_;

  [DebuggerNonUserCode]
  public static MessageParser<HitFlyAdsorbedData> Parser => HitFlyAdsorbedData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[64 /*0x40*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => HitFlyAdsorbedData.Descriptor;
  }

  [DebuggerNonUserCode]
  public HitFlyAdsorbedData()
  {
  }

  [DebuggerNonUserCode]
  public HitFlyAdsorbedData(HitFlyAdsorbedData other)
    : this()
  {
    this.velocity_ = other.velocity_ != null ? other.velocity_.Clone() : (v3) null;
    this.duration_ = other.duration_;
    this.stopLayer_ = other.stopLayer_;
    this.stuckLayer_ = other.stuckLayer_;
    this.force_ = other.force_;
    this.followTargetNid_ = other.followTargetNid_;
    this.stickOnGround_ = other.stickOnGround_;
    this.hitFlyDuration_ = other.hitFlyDuration_;
    this.adsorptionInterval_ = other.adsorptionInterval_;
    this.adsorbMoveDuration_ = other.adsorbMoveDuration_;
    this.useRealtimeTarget_ = other.useRealtimeTarget_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public HitFlyAdsorbedData Clone() => new HitFlyAdsorbedData(this);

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
  public float Force
  {
    get => this.force_;
    set => this.force_ = value;
  }

  [DebuggerNonUserCode]
  public int FollowTargetNid
  {
    get => this.followTargetNid_;
    set => this.followTargetNid_ = value;
  }

  [DebuggerNonUserCode]
  public bool StickOnGround
  {
    get => this.stickOnGround_;
    set => this.stickOnGround_ = value;
  }

  [DebuggerNonUserCode]
  public int HitFlyDuration
  {
    get => this.hitFlyDuration_;
    set => this.hitFlyDuration_ = value;
  }

  [DebuggerNonUserCode]
  public int AdsorptionInterval
  {
    get => this.adsorptionInterval_;
    set => this.adsorptionInterval_ = value;
  }

  [DebuggerNonUserCode]
  public int AdsorbMoveDuration
  {
    get => this.adsorbMoveDuration_;
    set => this.adsorbMoveDuration_ = value;
  }

  [DebuggerNonUserCode]
  public bool UseRealtimeTarget
  {
    get => this.useRealtimeTarget_;
    set => this.useRealtimeTarget_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as HitFlyAdsorbedData);

  [DebuggerNonUserCode]
  public bool Equals(HitFlyAdsorbedData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Velocity, (object) other.Velocity) && this.Duration == other.Duration && this.StopLayer == other.StopLayer && this.StuckLayer == other.StuckLayer && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Force, other.Force) && this.FollowTargetNid == other.FollowTargetNid && this.StickOnGround == other.StickOnGround && this.HitFlyDuration == other.HitFlyDuration && this.AdsorptionInterval == other.AdsorptionInterval && this.AdsorbMoveDuration == other.AdsorbMoveDuration && this.UseRealtimeTarget == other.UseRealtimeTarget && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if ((double) this.Force != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Force);
    if (this.FollowTargetNid != 0)
    {
      int num5 = hashCode1;
      num1 = this.FollowTargetNid;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    bool flag;
    if (this.StickOnGround)
    {
      int num6 = hashCode1;
      flag = this.StickOnGround;
      int hashCode6 = flag.GetHashCode();
      hashCode1 = num6 ^ hashCode6;
    }
    if (this.HitFlyDuration != 0)
    {
      int num7 = hashCode1;
      num1 = this.HitFlyDuration;
      int hashCode7 = num1.GetHashCode();
      hashCode1 = num7 ^ hashCode7;
    }
    if (this.AdsorptionInterval != 0)
    {
      int num8 = hashCode1;
      num1 = this.AdsorptionInterval;
      int hashCode8 = num1.GetHashCode();
      hashCode1 = num8 ^ hashCode8;
    }
    if (this.AdsorbMoveDuration != 0)
    {
      int num9 = hashCode1;
      num1 = this.AdsorbMoveDuration;
      int hashCode9 = num1.GetHashCode();
      hashCode1 = num9 ^ hashCode9;
    }
    if (this.UseRealtimeTarget)
    {
      int num10 = hashCode1;
      flag = this.UseRealtimeTarget;
      int hashCode10 = flag.GetHashCode();
      hashCode1 = num10 ^ hashCode10;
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
    if ((double) this.Force != 0.0)
    {
      output.WriteRawTag((byte) 45);
      output.WriteFloat(this.Force);
    }
    if (this.FollowTargetNid != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.FollowTargetNid);
    }
    if (this.StickOnGround)
    {
      output.WriteRawTag((byte) 56);
      output.WriteBool(this.StickOnGround);
    }
    if (this.HitFlyDuration != 0)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt32(this.HitFlyDuration);
    }
    if (this.AdsorptionInterval != 0)
    {
      output.WriteRawTag((byte) 72);
      output.WriteInt32(this.AdsorptionInterval);
    }
    if (this.AdsorbMoveDuration != 0)
    {
      output.WriteRawTag((byte) 80 /*0x50*/);
      output.WriteInt32(this.AdsorbMoveDuration);
    }
    if (this.UseRealtimeTarget)
    {
      output.WriteRawTag((byte) 88);
      output.WriteBool(this.UseRealtimeTarget);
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
    if ((double) this.Force != 0.0)
      size += 5;
    if (this.FollowTargetNid != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FollowTargetNid);
    if (this.StickOnGround)
      size += 2;
    if (this.HitFlyDuration != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.HitFlyDuration);
    if (this.AdsorptionInterval != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AdsorptionInterval);
    if (this.AdsorbMoveDuration != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AdsorbMoveDuration);
    if (this.UseRealtimeTarget)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(HitFlyAdsorbedData other)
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
    if ((double) other.Force != 0.0)
      this.Force = other.Force;
    if (other.FollowTargetNid != 0)
      this.FollowTargetNid = other.FollowTargetNid;
    if (other.StickOnGround)
      this.StickOnGround = other.StickOnGround;
    if (other.HitFlyDuration != 0)
      this.HitFlyDuration = other.HitFlyDuration;
    if (other.AdsorptionInterval != 0)
      this.AdsorptionInterval = other.AdsorptionInterval;
    if (other.AdsorbMoveDuration != 0)
      this.AdsorbMoveDuration = other.AdsorbMoveDuration;
    if (other.UseRealtimeTarget)
      this.UseRealtimeTarget = other.UseRealtimeTarget;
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
          this.Force = input.ReadFloat();
          continue;
        case 48 /*0x30*/:
          this.FollowTargetNid = input.ReadInt32();
          continue;
        case 56:
          this.StickOnGround = input.ReadBool();
          continue;
        case 64 /*0x40*/:
          this.HitFlyDuration = input.ReadInt32();
          continue;
        case 72:
          this.AdsorptionInterval = input.ReadInt32();
          continue;
        case 80 /*0x50*/:
          this.AdsorbMoveDuration = input.ReadInt32();
          continue;
        case 88:
          this.UseRealtimeTarget = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

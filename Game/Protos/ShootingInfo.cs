// Decompiled with JetBrains decompiler
// Type: Protos.ShootingInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ShootingInfo : 
  IMessage<ShootingInfo>,
  IMessage,
  IEquatable<ShootingInfo>,
  IDeepCloneable<ShootingInfo>
{
  private static readonly MessageParser<ShootingInfo> _parser = new MessageParser<ShootingInfo>((Func<ShootingInfo>) (() => new ShootingInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ActivityIDFieldNumber = 1;
  private int activityID_;
  public const int ActivityChapterTopPointsFieldNumber = 2;
  private static readonly MapField<int, int>.Codec _map_activityChapterTopPoints_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<int, int> activityChapterTopPoints_ = new MapField<int, int>();
  public const int LevelsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_levels_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> levels_ = new RepeatedField<int>();
  public const int PickRewardsFieldNumber = 4;
  private int pickRewards_;

  [DebuggerNonUserCode]
  public static MessageParser<ShootingInfo> Parser => ShootingInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ActivityShootReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShootingInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShootingInfo()
  {
  }

  [DebuggerNonUserCode]
  public ShootingInfo(ShootingInfo other)
    : this()
  {
    this.activityID_ = other.activityID_;
    this.activityChapterTopPoints_ = other.activityChapterTopPoints_.Clone();
    this.levels_ = other.levels_.Clone();
    this.pickRewards_ = other.pickRewards_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShootingInfo Clone() => new ShootingInfo(this);

  [DebuggerNonUserCode]
  public int ActivityID
  {
    get => this.activityID_;
    set => this.activityID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> ActivityChapterTopPoints => this.activityChapterTopPoints_;

  [DebuggerNonUserCode]
  public RepeatedField<int> Levels => this.levels_;

  [DebuggerNonUserCode]
  public int PickRewards
  {
    get => this.pickRewards_;
    set => this.pickRewards_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShootingInfo);

  [DebuggerNonUserCode]
  public bool Equals(ShootingInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ActivityID == other.ActivityID && this.ActivityChapterTopPoints.Equals(other.ActivityChapterTopPoints) && this.levels_.Equals(other.levels_) && this.PickRewards == other.PickRewards && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.ActivityID != 0)
    {
      int num3 = num1;
      num2 = this.ActivityID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.ActivityChapterTopPoints.GetHashCode() ^ this.levels_.GetHashCode();
    if (this.PickRewards != 0)
    {
      int num4 = hashCode1;
      num2 = this.PickRewards;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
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
    if (this.ActivityID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ActivityID);
    }
    this.activityChapterTopPoints_.WriteTo(output, ShootingInfo._map_activityChapterTopPoints_codec);
    this.levels_.WriteTo(output, ShootingInfo._repeated_levels_codec);
    if (this.PickRewards != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.PickRewards);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.ActivityID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ActivityID);
    int size = num + this.activityChapterTopPoints_.CalculateSize(ShootingInfo._map_activityChapterTopPoints_codec) + this.levels_.CalculateSize(ShootingInfo._repeated_levels_codec);
    if (this.PickRewards != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PickRewards);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ShootingInfo other)
  {
    if (other == null)
      return;
    if (other.ActivityID != 0)
      this.ActivityID = other.ActivityID;
    this.activityChapterTopPoints_.Add((IDictionary<int, int>) other.activityChapterTopPoints_);
    this.levels_.Add((IEnumerable<int>) other.levels_);
    if (other.PickRewards != 0)
      this.PickRewards = other.PickRewards;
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
          this.ActivityID = input.ReadInt32();
          continue;
        case 18:
          this.activityChapterTopPoints_.AddEntriesFrom(input, ShootingInfo._map_activityChapterTopPoints_codec);
          continue;
        case 24:
        case 26:
          this.levels_.AddEntriesFrom(input, ShootingInfo._repeated_levels_codec);
          continue;
        case 32 /*0x20*/:
          this.PickRewards = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

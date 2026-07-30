// Decompiled with JetBrains decompiler
// Type: Protos.BackMissionInfo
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

public sealed class BackMissionInfo : 
  IMessage<BackMissionInfo>,
  IMessage,
  IEquatable<BackMissionInfo>,
  IDeepCloneable<BackMissionInfo>
{
  private static readonly MessageParser<BackMissionInfo> _parser = new MessageParser<BackMissionInfo>((Func<BackMissionInfo>) (() => new BackMissionInfo()));
  private UnknownFieldSet _unknownFields;
  public const int MissionIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_missionIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> missionIDs_ = new RepeatedField<int>();
  public const int MissionDataFieldNumber = 2;
  private static readonly FieldCodec<Protos.MissionData> _repeated_missionData_codec = FieldCodec.ForMessage<Protos.MissionData>(18U, Protos.MissionData.Parser);
  private readonly RepeatedField<Protos.MissionData> missionData_ = new RepeatedField<Protos.MissionData>();
  public const int PickedRewardFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_pickedReward_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> pickedReward_ = new RepeatedField<int>();
  public const int ProgressFieldNumber = 4;
  private int progress_;

  [DebuggerNonUserCode]
  public static MessageParser<BackMissionInfo> Parser => BackMissionInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackMissionInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackMissionInfo()
  {
  }

  [DebuggerNonUserCode]
  public BackMissionInfo(BackMissionInfo other)
    : this()
  {
    this.missionIDs_ = other.missionIDs_.Clone();
    this.missionData_ = other.missionData_.Clone();
    this.pickedReward_ = other.pickedReward_.Clone();
    this.progress_ = other.progress_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackMissionInfo Clone() => new BackMissionInfo(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> MissionIDs => this.missionIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<Protos.MissionData> MissionData => this.missionData_;

  [DebuggerNonUserCode]
  public RepeatedField<int> PickedReward => this.pickedReward_;

  [DebuggerNonUserCode]
  public int Progress
  {
    get => this.progress_;
    set => this.progress_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackMissionInfo);

  [DebuggerNonUserCode]
  public bool Equals(BackMissionInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.missionIDs_.Equals(other.missionIDs_) && this.missionData_.Equals(other.missionData_) && this.pickedReward_.Equals(other.pickedReward_) && this.Progress == other.Progress && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.missionIDs_.GetHashCode() ^ this.missionData_.GetHashCode() ^ this.pickedReward_.GetHashCode();
    if (this.Progress != 0)
      hashCode ^= this.Progress.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.missionIDs_.WriteTo(output, BackMissionInfo._repeated_missionIDs_codec);
    this.missionData_.WriteTo(output, BackMissionInfo._repeated_missionData_codec);
    this.pickedReward_.WriteTo(output, BackMissionInfo._repeated_pickedReward_codec);
    if (this.Progress != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Progress);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.missionIDs_.CalculateSize(BackMissionInfo._repeated_missionIDs_codec) + this.missionData_.CalculateSize(BackMissionInfo._repeated_missionData_codec) + this.pickedReward_.CalculateSize(BackMissionInfo._repeated_pickedReward_codec);
    if (this.Progress != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Progress);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackMissionInfo other)
  {
    if (other == null)
      return;
    this.missionIDs_.Add((IEnumerable<int>) other.missionIDs_);
    this.missionData_.Add((IEnumerable<Protos.MissionData>) other.missionData_);
    this.pickedReward_.Add((IEnumerable<int>) other.pickedReward_);
    if (other.Progress != 0)
      this.Progress = other.Progress;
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
        case 10:
          this.missionIDs_.AddEntriesFrom(input, BackMissionInfo._repeated_missionIDs_codec);
          continue;
        case 18:
          this.missionData_.AddEntriesFrom(input, BackMissionInfo._repeated_missionData_codec);
          continue;
        case 24:
        case 26:
          this.pickedReward_.AddEntriesFrom(input, BackMissionInfo._repeated_pickedReward_codec);
          continue;
        case 32 /*0x20*/:
          this.Progress = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

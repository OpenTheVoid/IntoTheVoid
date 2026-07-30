// Decompiled with JetBrains decompiler
// Type: Protos.ActivationInfoResponse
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

public sealed class ActivationInfoResponse : 
  IMessage<ActivationInfoResponse>,
  IMessage,
  IEquatable<ActivationInfoResponse>,
  IDeepCloneable<ActivationInfoResponse>
{
  private static readonly MessageParser<ActivationInfoResponse> _parser = new MessageParser<ActivationInfoResponse>((Func<ActivationInfoResponse>) (() => new ActivationInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ActivationPointsFieldNumber = 1;
  private int activationPoints_;
  public const int RewardedRankFieldNumber = 2;
  private int rewardedRank_;
  public const int CompletedTasksFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_completedTasks_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> completedTasks_ = new RepeatedField<int>();
  public const int TagInfoFieldNumber = 4;
  private static readonly MapField<string, int>.Codec _map_tagInfo_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 34U);
  private readonly MapField<string, int> tagInfo_ = new MapField<string, int>();

  [DebuggerNonUserCode]
  public static MessageParser<ActivationInfoResponse> Parser => ActivationInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[164];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ActivationInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ActivationInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public ActivationInfoResponse(ActivationInfoResponse other)
    : this()
  {
    this.activationPoints_ = other.activationPoints_;
    this.rewardedRank_ = other.rewardedRank_;
    this.completedTasks_ = other.completedTasks_.Clone();
    this.tagInfo_ = other.tagInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ActivationInfoResponse Clone() => new ActivationInfoResponse(this);

  [DebuggerNonUserCode]
  public int ActivationPoints
  {
    get => this.activationPoints_;
    set => this.activationPoints_ = value;
  }

  [DebuggerNonUserCode]
  public int RewardedRank
  {
    get => this.rewardedRank_;
    set => this.rewardedRank_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> CompletedTasks => this.completedTasks_;

  [DebuggerNonUserCode]
  public MapField<string, int> TagInfo => this.tagInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ActivationInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(ActivationInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ActivationPoints == other.ActivationPoints && this.RewardedRank == other.RewardedRank && this.completedTasks_.Equals(other.completedTasks_) && this.TagInfo.Equals(other.TagInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.ActivationPoints != 0)
    {
      int num3 = num1;
      num2 = this.ActivationPoints;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.RewardedRank != 0)
    {
      int num4 = num1;
      num2 = this.RewardedRank;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.completedTasks_.GetHashCode() ^ this.TagInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ActivationPoints != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ActivationPoints);
    }
    if (this.RewardedRank != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RewardedRank);
    }
    this.completedTasks_.WriteTo(output, ActivationInfoResponse._repeated_completedTasks_codec);
    this.tagInfo_.WriteTo(output, ActivationInfoResponse._map_tagInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.ActivationPoints != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ActivationPoints);
    if (this.RewardedRank != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.RewardedRank);
    int size = num + this.completedTasks_.CalculateSize(ActivationInfoResponse._repeated_completedTasks_codec) + this.tagInfo_.CalculateSize(ActivationInfoResponse._map_tagInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ActivationInfoResponse other)
  {
    if (other == null)
      return;
    if (other.ActivationPoints != 0)
      this.ActivationPoints = other.ActivationPoints;
    if (other.RewardedRank != 0)
      this.RewardedRank = other.RewardedRank;
    this.completedTasks_.Add((IEnumerable<int>) other.completedTasks_);
    this.tagInfo_.Add((IDictionary<string, int>) other.tagInfo_);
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
          this.ActivationPoints = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RewardedRank = input.ReadInt32();
          continue;
        case 24:
        case 26:
          this.completedTasks_.AddEntriesFrom(input, ActivationInfoResponse._repeated_completedTasks_codec);
          continue;
        case 34:
          this.tagInfo_.AddEntriesFrom(input, ActivationInfoResponse._map_tagInfo_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

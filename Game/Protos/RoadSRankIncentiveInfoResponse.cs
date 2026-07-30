// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankIncentiveInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RoadSRankIncentiveInfoResponse : 
  IMessage<RoadSRankIncentiveInfoResponse>,
  IMessage,
  IEquatable<RoadSRankIncentiveInfoResponse>,
  IDeepCloneable<RoadSRankIncentiveInfoResponse>
{
  private static readonly MessageParser<RoadSRankIncentiveInfoResponse> _parser = new MessageParser<RoadSRankIncentiveInfoResponse>((Func<RoadSRankIncentiveInfoResponse>) (() => new RoadSRankIncentiveInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardedRankIndexFieldNumber = 1;
  private int rewardedRankIndex_;
  public const int MaxRankAvailableFieldNumber = 2;
  private int maxRankAvailable_;

  [DebuggerNonUserCode]
  public static MessageParser<RoadSRankIncentiveInfoResponse> Parser
  {
    get => RoadSRankIncentiveInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoadSRankIncentiveInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoadSRankIncentiveInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public RoadSRankIncentiveInfoResponse(RoadSRankIncentiveInfoResponse other)
    : this()
  {
    this.rewardedRankIndex_ = other.rewardedRankIndex_;
    this.maxRankAvailable_ = other.maxRankAvailable_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoadSRankIncentiveInfoResponse Clone() => new RoadSRankIncentiveInfoResponse(this);

  [DebuggerNonUserCode]
  public int RewardedRankIndex
  {
    get => this.rewardedRankIndex_;
    set => this.rewardedRankIndex_ = value;
  }

  [DebuggerNonUserCode]
  public int MaxRankAvailable
  {
    get => this.maxRankAvailable_;
    set => this.maxRankAvailable_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoadSRankIncentiveInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(RoadSRankIncentiveInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardedRankIndex == other.RewardedRankIndex && this.MaxRankAvailable == other.MaxRankAvailable && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.RewardedRankIndex != 0)
    {
      int num2 = hashCode1;
      num1 = this.RewardedRankIndex;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.MaxRankAvailable != 0)
    {
      int num3 = hashCode1;
      num1 = this.MaxRankAvailable;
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
    if (this.RewardedRankIndex != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RewardedRankIndex);
    }
    if (this.MaxRankAvailable != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.MaxRankAvailable);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RewardedRankIndex != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardedRankIndex);
    if (this.MaxRankAvailable != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MaxRankAvailable);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoadSRankIncentiveInfoResponse other)
  {
    if (other == null)
      return;
    if (other.RewardedRankIndex != 0)
      this.RewardedRankIndex = other.RewardedRankIndex;
    if (other.MaxRankAvailable != 0)
      this.MaxRankAvailable = other.MaxRankAvailable;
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
          this.RewardedRankIndex = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.MaxRankAvailable = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

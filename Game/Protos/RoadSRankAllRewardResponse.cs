// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankAllRewardResponse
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

public sealed class RoadSRankAllRewardResponse : 
  IMessage<RoadSRankAllRewardResponse>,
  IMessage,
  IEquatable<RoadSRankAllRewardResponse>,
  IDeepCloneable<RoadSRankAllRewardResponse>
{
  private static readonly MessageParser<RoadSRankAllRewardResponse> _parser = new MessageParser<RoadSRankAllRewardResponse>((Func<RoadSRankAllRewardResponse>) (() => new RoadSRankAllRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;
  public const int RewardedRankFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_rewardedRank_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> rewardedRank_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<RoadSRankAllRewardResponse> Parser
  {
    get => RoadSRankAllRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RoadSRankReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoadSRankAllRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoadSRankAllRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public RoadSRankAllRewardResponse(RoadSRankAllRewardResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.rewardedRank_ = other.rewardedRank_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoadSRankAllRewardResponse Clone() => new RoadSRankAllRewardResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedRank => this.rewardedRank_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoadSRankAllRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(RoadSRankAllRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.rewardedRank_.Equals(other.rewardedRank_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.rewardedRank_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.rewardedRank_.WriteTo(output, RoadSRankAllRewardResponse._repeated_rewardedRank_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.rewardedRank_.CalculateSize(RoadSRankAllRewardResponse._repeated_rewardedRank_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoadSRankAllRewardResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this.rewardedRank_.Add((IEnumerable<int>) other.rewardedRank_);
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
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 16 /*0x10*/:
        case 18:
          this.rewardedRank_.AddEntriesFrom(input, RoadSRankAllRewardResponse._repeated_rewardedRank_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

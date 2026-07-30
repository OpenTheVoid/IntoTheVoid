// Decompiled with JetBrains decompiler
// Type: Protos.BattlePassRewardedInfoResponse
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

public sealed class BattlePassRewardedInfoResponse : 
  IMessage<BattlePassRewardedInfoResponse>,
  IMessage,
  IEquatable<BattlePassRewardedInfoResponse>,
  IDeepCloneable<BattlePassRewardedInfoResponse>
{
  private static readonly MessageParser<BattlePassRewardedInfoResponse> _parser = new MessageParser<BattlePassRewardedInfoResponse>((Func<BattlePassRewardedInfoResponse>) (() => new BattlePassRewardedInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardedRankFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_rewardedRank_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> rewardedRank_ = new RepeatedField<int>();
  public const int RewardedPremierRankFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_rewardedPremierRank_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> rewardedPremierRank_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<BattlePassRewardedInfoResponse> Parser
  {
    get => BattlePassRewardedInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattlePassRewardedInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattlePassRewardedInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public BattlePassRewardedInfoResponse(BattlePassRewardedInfoResponse other)
    : this()
  {
    this.rewardedRank_ = other.rewardedRank_.Clone();
    this.rewardedPremierRank_ = other.rewardedPremierRank_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattlePassRewardedInfoResponse Clone() => new BattlePassRewardedInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedRank => this.rewardedRank_;

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedPremierRank => this.rewardedPremierRank_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattlePassRewardedInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(BattlePassRewardedInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.rewardedRank_.Equals(other.rewardedRank_) && this.rewardedPremierRank_.Equals(other.rewardedPremierRank_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.rewardedRank_.GetHashCode() ^ this.rewardedPremierRank_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.rewardedRank_.WriteTo(output, BattlePassRewardedInfoResponse._repeated_rewardedRank_codec);
    this.rewardedPremierRank_.WriteTo(output, BattlePassRewardedInfoResponse._repeated_rewardedPremierRank_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.rewardedRank_.CalculateSize(BattlePassRewardedInfoResponse._repeated_rewardedRank_codec) + this.rewardedPremierRank_.CalculateSize(BattlePassRewardedInfoResponse._repeated_rewardedPremierRank_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattlePassRewardedInfoResponse other)
  {
    if (other == null)
      return;
    this.rewardedRank_.Add((IEnumerable<int>) other.rewardedRank_);
    this.rewardedPremierRank_.Add((IEnumerable<int>) other.rewardedPremierRank_);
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
          this.rewardedRank_.AddEntriesFrom(input, BattlePassRewardedInfoResponse._repeated_rewardedRank_codec);
          continue;
        case 16 /*0x10*/:
        case 18:
          this.rewardedPremierRank_.AddEntriesFrom(input, BattlePassRewardedInfoResponse._repeated_rewardedPremierRank_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

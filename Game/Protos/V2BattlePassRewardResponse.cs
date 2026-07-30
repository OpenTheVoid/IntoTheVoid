// Decompiled with JetBrains decompiler
// Type: Protos.V2BattlePassRewardResponse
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

public sealed class V2BattlePassRewardResponse : 
  IMessage<V2BattlePassRewardResponse>,
  IMessage,
  IEquatable<V2BattlePassRewardResponse>,
  IDeepCloneable<V2BattlePassRewardResponse>
{
  private static readonly MessageParser<V2BattlePassRewardResponse> _parser = new MessageParser<V2BattlePassRewardResponse>((Func<V2BattlePassRewardResponse>) (() => new V2BattlePassRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardedRankFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_rewardedRank_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> rewardedRank_ = new RepeatedField<int>();
  public const int RewardedPremierRankFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_rewardedPremierRank_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> rewardedPremierRank_ = new RepeatedField<int>();
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<V2BattlePassRewardResponse> Parser
  {
    get => V2BattlePassRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[23];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => V2BattlePassRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public V2BattlePassRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public V2BattlePassRewardResponse(V2BattlePassRewardResponse other)
    : this()
  {
    this.rewardedRank_ = other.rewardedRank_.Clone();
    this.rewardedPremierRank_ = other.rewardedPremierRank_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public V2BattlePassRewardResponse Clone() => new V2BattlePassRewardResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedRank => this.rewardedRank_;

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedPremierRank => this.rewardedPremierRank_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as V2BattlePassRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(V2BattlePassRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.rewardedRank_.Equals(other.rewardedRank_) && this.rewardedPremierRank_.Equals(other.rewardedPremierRank_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.rewardedRank_.GetHashCode() ^ this.rewardedPremierRank_.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.rewardedRank_.WriteTo(output, V2BattlePassRewardResponse._repeated_rewardedRank_codec);
    this.rewardedPremierRank_.WriteTo(output, V2BattlePassRewardResponse._repeated_rewardedPremierRank_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.rewardedRank_.CalculateSize(V2BattlePassRewardResponse._repeated_rewardedRank_codec) + this.rewardedPremierRank_.CalculateSize(V2BattlePassRewardResponse._repeated_rewardedPremierRank_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(V2BattlePassRewardResponse other)
  {
    if (other == null)
      return;
    this.rewardedRank_.Add((IEnumerable<int>) other.rewardedRank_);
    this.rewardedPremierRank_.Add((IEnumerable<int>) other.rewardedPremierRank_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          this.rewardedRank_.AddEntriesFrom(input, V2BattlePassRewardResponse._repeated_rewardedRank_codec);
          continue;
        case 16 /*0x10*/:
        case 18:
          this.rewardedPremierRank_.AddEntriesFrom(input, V2BattlePassRewardResponse._repeated_rewardedPremierRank_codec);
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

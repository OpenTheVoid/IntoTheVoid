// Decompiled with JetBrains decompiler
// Type: Protos.V2BattlePassInfoResponse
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

public sealed class V2BattlePassInfoResponse : 
  IMessage<V2BattlePassInfoResponse>,
  IMessage,
  IEquatable<V2BattlePassInfoResponse>,
  IDeepCloneable<V2BattlePassInfoResponse>
{
  private static readonly MessageParser<V2BattlePassInfoResponse> _parser = new MessageParser<V2BattlePassInfoResponse>((Func<V2BattlePassInfoResponse>) (() => new V2BattlePassInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BattlePassInfoFieldNumber = 1;
  private BattlePassInfo battlePassInfo_;
  public const int RewardedRankFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_rewardedRank_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> rewardedRank_ = new RepeatedField<int>();
  public const int RewardedPremierRankFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_rewardedPremierRank_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> rewardedPremierRank_ = new RepeatedField<int>();
  public const int BPNormalTagsFieldNumber = 4;
  private static readonly MapField<string, int>.Codec _map_bPNormalTags_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 34U);
  private readonly MapField<string, int> bPNormalTags_ = new MapField<string, int>();
  public const int BPWeeklyTagsFieldNumber = 5;
  private static readonly MapField<string, int>.Codec _map_bPWeeklyTags_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 42U);
  private readonly MapField<string, int> bPWeeklyTags_ = new MapField<string, int>();
  public const int BPChallengeTagsFieldNumber = 6;
  private static readonly MapField<string, int>.Codec _map_bPChallengeTags_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 50U);
  private readonly MapField<string, int> bPChallengeTags_ = new MapField<string, int>();
  public const int CurrentWeeklyTasksFieldNumber = 7;
  private static readonly FieldCodec<int> _repeated_currentWeeklyTasks_codec = FieldCodec.ForInt32(58U);
  private readonly RepeatedField<int> currentWeeklyTasks_ = new RepeatedField<int>();
  public const int FinishedTasksFieldNumber = 8;
  private static readonly FieldCodec<int> _repeated_finishedTasks_codec = FieldCodec.ForInt32(66U);
  private readonly RepeatedField<int> finishedTasks_ = new RepeatedField<int>();
  public const int IsOpeningFieldNumber = 9;
  private bool isOpening_;
  public const int CurrentWeekIndexFieldNumber = 10;
  private int currentWeekIndex_;
  public const int SeasonFieldNumber = 11;
  private int season_;

  [DebuggerNonUserCode]
  public static MessageParser<V2BattlePassInfoResponse> Parser => V2BattlePassInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[21];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => V2BattlePassInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public V2BattlePassInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public V2BattlePassInfoResponse(V2BattlePassInfoResponse other)
    : this()
  {
    this.battlePassInfo_ = other.battlePassInfo_ != null ? other.battlePassInfo_.Clone() : (BattlePassInfo) null;
    this.rewardedRank_ = other.rewardedRank_.Clone();
    this.rewardedPremierRank_ = other.rewardedPremierRank_.Clone();
    this.bPNormalTags_ = other.bPNormalTags_.Clone();
    this.bPWeeklyTags_ = other.bPWeeklyTags_.Clone();
    this.bPChallengeTags_ = other.bPChallengeTags_.Clone();
    this.currentWeeklyTasks_ = other.currentWeeklyTasks_.Clone();
    this.finishedTasks_ = other.finishedTasks_.Clone();
    this.isOpening_ = other.isOpening_;
    this.currentWeekIndex_ = other.currentWeekIndex_;
    this.season_ = other.season_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public V2BattlePassInfoResponse Clone() => new V2BattlePassInfoResponse(this);

  [DebuggerNonUserCode]
  public BattlePassInfo BattlePassInfo
  {
    get => this.battlePassInfo_;
    set => this.battlePassInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedRank => this.rewardedRank_;

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedPremierRank => this.rewardedPremierRank_;

  [DebuggerNonUserCode]
  public MapField<string, int> BPNormalTags => this.bPNormalTags_;

  [DebuggerNonUserCode]
  public MapField<string, int> BPWeeklyTags => this.bPWeeklyTags_;

  [DebuggerNonUserCode]
  public MapField<string, int> BPChallengeTags => this.bPChallengeTags_;

  [DebuggerNonUserCode]
  public RepeatedField<int> CurrentWeeklyTasks => this.currentWeeklyTasks_;

  [DebuggerNonUserCode]
  public RepeatedField<int> FinishedTasks => this.finishedTasks_;

  [DebuggerNonUserCode]
  public bool IsOpening
  {
    get => this.isOpening_;
    set => this.isOpening_ = value;
  }

  [DebuggerNonUserCode]
  public int CurrentWeekIndex
  {
    get => this.currentWeekIndex_;
    set => this.currentWeekIndex_ = value;
  }

  [DebuggerNonUserCode]
  public int Season
  {
    get => this.season_;
    set => this.season_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as V2BattlePassInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(V2BattlePassInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.BattlePassInfo, (object) other.BattlePassInfo) && this.rewardedRank_.Equals(other.rewardedRank_) && this.rewardedPremierRank_.Equals(other.rewardedPremierRank_) && this.BPNormalTags.Equals(other.BPNormalTags) && this.BPWeeklyTags.Equals(other.BPWeeklyTags) && this.BPChallengeTags.Equals(other.BPChallengeTags) && this.currentWeeklyTasks_.Equals(other.currentWeeklyTasks_) && this.finishedTasks_.Equals(other.finishedTasks_) && this.IsOpening == other.IsOpening && this.CurrentWeekIndex == other.CurrentWeekIndex && this.Season == other.Season && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.battlePassInfo_ != null)
      num1 ^= this.BattlePassInfo.GetHashCode();
    int hashCode1 = num1 ^ this.rewardedRank_.GetHashCode() ^ this.rewardedPremierRank_.GetHashCode() ^ this.BPNormalTags.GetHashCode() ^ this.BPWeeklyTags.GetHashCode() ^ this.BPChallengeTags.GetHashCode() ^ this.currentWeeklyTasks_.GetHashCode() ^ this.finishedTasks_.GetHashCode();
    if (this.IsOpening)
      hashCode1 ^= this.IsOpening.GetHashCode();
    int num2;
    if (this.CurrentWeekIndex != 0)
    {
      int num3 = hashCode1;
      num2 = this.CurrentWeekIndex;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num3 ^ hashCode2;
    }
    if (this.Season != 0)
    {
      int num4 = hashCode1;
      num2 = this.Season;
      int hashCode3 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode3;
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
    if (this.battlePassInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.BattlePassInfo);
    }
    this.rewardedRank_.WriteTo(output, V2BattlePassInfoResponse._repeated_rewardedRank_codec);
    this.rewardedPremierRank_.WriteTo(output, V2BattlePassInfoResponse._repeated_rewardedPremierRank_codec);
    this.bPNormalTags_.WriteTo(output, V2BattlePassInfoResponse._map_bPNormalTags_codec);
    this.bPWeeklyTags_.WriteTo(output, V2BattlePassInfoResponse._map_bPWeeklyTags_codec);
    this.bPChallengeTags_.WriteTo(output, V2BattlePassInfoResponse._map_bPChallengeTags_codec);
    this.currentWeeklyTasks_.WriteTo(output, V2BattlePassInfoResponse._repeated_currentWeeklyTasks_codec);
    this.finishedTasks_.WriteTo(output, V2BattlePassInfoResponse._repeated_finishedTasks_codec);
    if (this.IsOpening)
    {
      output.WriteRawTag((byte) 72);
      output.WriteBool(this.IsOpening);
    }
    if (this.CurrentWeekIndex != 0)
    {
      output.WriteRawTag((byte) 80 /*0x50*/);
      output.WriteInt32(this.CurrentWeekIndex);
    }
    if (this.Season != 0)
    {
      output.WriteRawTag((byte) 88);
      output.WriteInt32(this.Season);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.battlePassInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BattlePassInfo);
    int size = num + this.rewardedRank_.CalculateSize(V2BattlePassInfoResponse._repeated_rewardedRank_codec) + this.rewardedPremierRank_.CalculateSize(V2BattlePassInfoResponse._repeated_rewardedPremierRank_codec) + this.bPNormalTags_.CalculateSize(V2BattlePassInfoResponse._map_bPNormalTags_codec) + this.bPWeeklyTags_.CalculateSize(V2BattlePassInfoResponse._map_bPWeeklyTags_codec) + this.bPChallengeTags_.CalculateSize(V2BattlePassInfoResponse._map_bPChallengeTags_codec) + this.currentWeeklyTasks_.CalculateSize(V2BattlePassInfoResponse._repeated_currentWeeklyTasks_codec) + this.finishedTasks_.CalculateSize(V2BattlePassInfoResponse._repeated_finishedTasks_codec);
    if (this.IsOpening)
      size += 2;
    if (this.CurrentWeekIndex != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentWeekIndex);
    if (this.Season != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Season);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(V2BattlePassInfoResponse other)
  {
    if (other == null)
      return;
    if (other.battlePassInfo_ != null)
    {
      if (this.battlePassInfo_ == null)
        this.BattlePassInfo = new BattlePassInfo();
      this.BattlePassInfo.MergeFrom(other.BattlePassInfo);
    }
    this.rewardedRank_.Add((IEnumerable<int>) other.rewardedRank_);
    this.rewardedPremierRank_.Add((IEnumerable<int>) other.rewardedPremierRank_);
    this.bPNormalTags_.Add((IDictionary<string, int>) other.bPNormalTags_);
    this.bPWeeklyTags_.Add((IDictionary<string, int>) other.bPWeeklyTags_);
    this.bPChallengeTags_.Add((IDictionary<string, int>) other.bPChallengeTags_);
    this.currentWeeklyTasks_.Add((IEnumerable<int>) other.currentWeeklyTasks_);
    this.finishedTasks_.Add((IEnumerable<int>) other.finishedTasks_);
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
    if (other.CurrentWeekIndex != 0)
      this.CurrentWeekIndex = other.CurrentWeekIndex;
    if (other.Season != 0)
      this.Season = other.Season;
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
          if (this.battlePassInfo_ == null)
            this.BattlePassInfo = new BattlePassInfo();
          input.ReadMessage((IMessage) this.BattlePassInfo);
          continue;
        case 16 /*0x10*/:
        case 18:
          this.rewardedRank_.AddEntriesFrom(input, V2BattlePassInfoResponse._repeated_rewardedRank_codec);
          continue;
        case 24:
        case 26:
          this.rewardedPremierRank_.AddEntriesFrom(input, V2BattlePassInfoResponse._repeated_rewardedPremierRank_codec);
          continue;
        case 34:
          this.bPNormalTags_.AddEntriesFrom(input, V2BattlePassInfoResponse._map_bPNormalTags_codec);
          continue;
        case 42:
          this.bPWeeklyTags_.AddEntriesFrom(input, V2BattlePassInfoResponse._map_bPWeeklyTags_codec);
          continue;
        case 50:
          this.bPChallengeTags_.AddEntriesFrom(input, V2BattlePassInfoResponse._map_bPChallengeTags_codec);
          continue;
        case 56:
        case 58:
          this.currentWeeklyTasks_.AddEntriesFrom(input, V2BattlePassInfoResponse._repeated_currentWeeklyTasks_codec);
          continue;
        case 64 /*0x40*/:
        case 66:
          this.finishedTasks_.AddEntriesFrom(input, V2BattlePassInfoResponse._repeated_finishedTasks_codec);
          continue;
        case 72:
          this.IsOpening = input.ReadBool();
          continue;
        case 80 /*0x50*/:
          this.CurrentWeekIndex = input.ReadInt32();
          continue;
        case 88:
          this.Season = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

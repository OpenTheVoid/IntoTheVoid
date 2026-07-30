// Decompiled with JetBrains decompiler
// Type: Protos.BattlePassInfoResponse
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

public sealed class BattlePassInfoResponse : 
  IMessage<BattlePassInfoResponse>,
  IMessage,
  IEquatable<BattlePassInfoResponse>,
  IDeepCloneable<BattlePassInfoResponse>
{
  private static readonly MessageParser<BattlePassInfoResponse> _parser = new MessageParser<BattlePassInfoResponse>((Func<BattlePassInfoResponse>) (() => new BattlePassInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BattlePassInfoFieldNumber = 1;
  private BattlePassInfo battlePassInfo_;
  public const int RewardedRankFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_rewardedRank_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> rewardedRank_ = new RepeatedField<int>();
  public const int RewardedPremierRankFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_rewardedPremierRank_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> rewardedPremierRank_ = new RepeatedField<int>();
  public const int TagInfoFieldNumber = 4;
  private static readonly MapField<string, int>.Codec _map_tagInfo_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 34U);
  private readonly MapField<string, int> tagInfo_ = new MapField<string, int>();
  public const int WeeklyTagInfoFieldNumber = 5;
  private static readonly MapField<string, int>.Codec _map_weeklyTagInfo_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 42U);
  private readonly MapField<string, int> weeklyTagInfo_ = new MapField<string, int>();
  public const int TaskIDsFieldNumber = 6;
  private static readonly FieldCodec<int> _repeated_taskIDs_codec = FieldCodec.ForInt32(50U);
  private readonly RepeatedField<int> taskIDs_ = new RepeatedField<int>();
  public const int IsOpeningFieldNumber = 7;
  private bool isOpening_;

  [DebuggerNonUserCode]
  public static MessageParser<BattlePassInfoResponse> Parser => BattlePassInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattlePassInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattlePassInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public BattlePassInfoResponse(BattlePassInfoResponse other)
    : this()
  {
    this.battlePassInfo_ = other.battlePassInfo_ != null ? other.battlePassInfo_.Clone() : (BattlePassInfo) null;
    this.rewardedRank_ = other.rewardedRank_.Clone();
    this.rewardedPremierRank_ = other.rewardedPremierRank_.Clone();
    this.tagInfo_ = other.tagInfo_.Clone();
    this.weeklyTagInfo_ = other.weeklyTagInfo_.Clone();
    this.taskIDs_ = other.taskIDs_.Clone();
    this.isOpening_ = other.isOpening_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattlePassInfoResponse Clone() => new BattlePassInfoResponse(this);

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
  public MapField<string, int> TagInfo => this.tagInfo_;

  [DebuggerNonUserCode]
  public MapField<string, int> WeeklyTagInfo => this.weeklyTagInfo_;

  [DebuggerNonUserCode]
  public RepeatedField<int> TaskIDs => this.taskIDs_;

  [DebuggerNonUserCode]
  public bool IsOpening
  {
    get => this.isOpening_;
    set => this.isOpening_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattlePassInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(BattlePassInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.BattlePassInfo, (object) other.BattlePassInfo) && this.rewardedRank_.Equals(other.rewardedRank_) && this.rewardedPremierRank_.Equals(other.rewardedPremierRank_) && this.TagInfo.Equals(other.TagInfo) && this.WeeklyTagInfo.Equals(other.WeeklyTagInfo) && this.taskIDs_.Equals(other.taskIDs_) && this.IsOpening == other.IsOpening && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.battlePassInfo_ != null)
      num ^= this.BattlePassInfo.GetHashCode();
    int hashCode = num ^ this.rewardedRank_.GetHashCode() ^ this.rewardedPremierRank_.GetHashCode() ^ this.TagInfo.GetHashCode() ^ this.WeeklyTagInfo.GetHashCode() ^ this.taskIDs_.GetHashCode();
    if (this.IsOpening)
      hashCode ^= this.IsOpening.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    this.rewardedRank_.WriteTo(output, BattlePassInfoResponse._repeated_rewardedRank_codec);
    this.rewardedPremierRank_.WriteTo(output, BattlePassInfoResponse._repeated_rewardedPremierRank_codec);
    this.tagInfo_.WriteTo(output, BattlePassInfoResponse._map_tagInfo_codec);
    this.weeklyTagInfo_.WriteTo(output, BattlePassInfoResponse._map_weeklyTagInfo_codec);
    this.taskIDs_.WriteTo(output, BattlePassInfoResponse._repeated_taskIDs_codec);
    if (this.IsOpening)
    {
      output.WriteRawTag((byte) 56);
      output.WriteBool(this.IsOpening);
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
    int size = num + this.rewardedRank_.CalculateSize(BattlePassInfoResponse._repeated_rewardedRank_codec) + this.rewardedPremierRank_.CalculateSize(BattlePassInfoResponse._repeated_rewardedPremierRank_codec) + this.tagInfo_.CalculateSize(BattlePassInfoResponse._map_tagInfo_codec) + this.weeklyTagInfo_.CalculateSize(BattlePassInfoResponse._map_weeklyTagInfo_codec) + this.taskIDs_.CalculateSize(BattlePassInfoResponse._repeated_taskIDs_codec);
    if (this.IsOpening)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattlePassInfoResponse other)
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
    this.tagInfo_.Add((IDictionary<string, int>) other.tagInfo_);
    this.weeklyTagInfo_.Add((IDictionary<string, int>) other.weeklyTagInfo_);
    this.taskIDs_.Add((IEnumerable<int>) other.taskIDs_);
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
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
          this.rewardedRank_.AddEntriesFrom(input, BattlePassInfoResponse._repeated_rewardedRank_codec);
          continue;
        case 24:
        case 26:
          this.rewardedPremierRank_.AddEntriesFrom(input, BattlePassInfoResponse._repeated_rewardedPremierRank_codec);
          continue;
        case 34:
          this.tagInfo_.AddEntriesFrom(input, BattlePassInfoResponse._map_tagInfo_codec);
          continue;
        case 42:
          this.weeklyTagInfo_.AddEntriesFrom(input, BattlePassInfoResponse._map_weeklyTagInfo_codec);
          continue;
        case 48 /*0x30*/:
        case 50:
          this.taskIDs_.AddEntriesFrom(input, BattlePassInfoResponse._repeated_taskIDs_codec);
          continue;
        case 56:
          this.IsOpening = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

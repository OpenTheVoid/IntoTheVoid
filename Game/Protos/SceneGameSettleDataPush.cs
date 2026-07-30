// Decompiled with JetBrains decompiler
// Type: Protos.SceneGameSettleDataPush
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

public sealed class SceneGameSettleDataPush : 
  IMessage<SceneGameSettleDataPush>,
  IMessage,
  IEquatable<SceneGameSettleDataPush>,
  IDeepCloneable<SceneGameSettleDataPush>
{
  private static readonly MessageParser<SceneGameSettleDataPush> _parser = new MessageParser<SceneGameSettleDataPush>((Func<SceneGameSettleDataPush>) (() => new SceneGameSettleDataPush()));
  private UnknownFieldSet _unknownFields;
  public const int LevelClearFieldNumber = 1;
  private bool levelClear_;
  public const int ChestlingCountFieldNumber = 2;
  private int chestlingCount_;
  public const int NodeInfosFieldNumber = 3;
  private static readonly FieldCodec<NodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<NodeInfo>(26U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> nodeInfos_ = new RepeatedField<NodeInfo>();
  public const int BattleUpdateInfoFieldNumber = 5;
  private UpdateInfo battleUpdateInfo_;
  public const int QuestUpdateInfoFieldNumber = 6;
  private UpdateInfo questUpdateInfo_;
  public const int SettleUpdateInfoFieldNumber = 7;
  private UpdateInfo settleUpdateInfo_;
  public const int ChestlingUpdateInfoFieldNumber = 8;
  private UpdateInfo chestlingUpdateInfo_;
  public const int QuestDataFieldNumber = 9;
  private static readonly FieldCodec<ShowQuestData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestData>(74U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> questData_ = new RepeatedField<ShowQuestData>();
  public const int CharacterExpInfosFieldNumber = 10;
  private static readonly FieldCodec<CharacterExpInfo> _repeated_characterExpInfos_codec = FieldCodec.ForMessage<CharacterExpInfo>(82U, CharacterExpInfo.Parser);
  private readonly RepeatedField<CharacterExpInfo> characterExpInfos_ = new RepeatedField<CharacterExpInfo>();
  public const int AccompanyExpInfosFieldNumber = 11;
  private static readonly FieldCodec<AccompanyExpInfo> _repeated_accompanyExpInfos_codec = FieldCodec.ForMessage<AccompanyExpInfo>(90U, AccompanyExpInfo.Parser);
  private readonly RepeatedField<AccompanyExpInfo> accompanyExpInfos_ = new RepeatedField<AccompanyExpInfo>();
  public const int FinishedQuestIDsFieldNumber = 12;
  private static readonly FieldCodec<int> _repeated_finishedQuestIDs_codec = FieldCodec.ForInt32(98U);
  private readonly RepeatedField<int> finishedQuestIDs_ = new RepeatedField<int>();
  public const int FeatureStatusesFieldNumber = 13;
  private static readonly MapField<int, FeatureStatus>.Codec _map_featureStatuses_codec = new MapField<int, FeatureStatus>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForEnum<FeatureStatus>(16U /*0x10*/, (Func<FeatureStatus, int>) (x => (int) x), (Func<int, FeatureStatus>) (x => (FeatureStatus) x), FeatureStatus.Lock), 106U);
  private readonly MapField<int, FeatureStatus> featureStatuses_ = new MapField<int, FeatureStatus>();
  public const int NextStoryLevelIDFieldNumber = 14;
  private static readonly FieldCodec<int> _repeated_nextStoryLevelID_codec = FieldCodec.ForInt32(114U);
  private readonly RepeatedField<int> nextStoryLevelID_ = new RepeatedField<int>();
  public const int FinishedQuestPackIDsFieldNumber = 15;
  private static readonly FieldCodec<int> _repeated_finishedQuestPackIDs_codec = FieldCodec.ForInt32(122U);
  private readonly RepeatedField<int> finishedQuestPackIDs_ = new RepeatedField<int>();
  public const int TrackQuestDataFieldNumber = 16 /*0x10*/;
  private static readonly FieldCodec<Protos.TrackQuestData> _repeated_trackQuestData_codec = FieldCodec.ForMessage<Protos.TrackQuestData>(130U, Protos.TrackQuestData.Parser);
  private readonly RepeatedField<Protos.TrackQuestData> trackQuestData_ = new RepeatedField<Protos.TrackQuestData>();
  public const int LevelIDFieldNumber = 17;
  private int levelID_;
  public const int StatDataFieldNumber = 18;
  private static readonly FieldCodec<Protos.StatData> _repeated_statData_codec = FieldCodec.ForMessage<Protos.StatData>(146U, Protos.StatData.Parser);
  private readonly RepeatedField<Protos.StatData> statData_ = new RepeatedField<Protos.StatData>();
  public const int QuestRewardFieldNumber = 19;
  private static readonly MapField<int, int>.Codec _map_questReward_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 154U);
  private readonly MapField<int, int> questReward_ = new MapField<int, int>();
  public const int LevelSettleFieldNumber = 20;
  private bool levelSettle_;
  public const int ClearTimeFieldNumber = 21;
  private int clearTime_;
  public const int NextRoundFieldNumber = 22;
  private int nextRound_;
  public const int TmpBoostFieldNumber = 23;
  private static readonly FieldCodec<BoostType> _repeated_tmpBoost_codec = FieldCodec.ForMessage<BoostType>(186U, BoostType.Parser);
  private readonly RepeatedField<BoostType> tmpBoost_ = new RepeatedField<BoostType>();

  [DebuggerNonUserCode]
  public static MessageParser<SceneGameSettleDataPush> Parser => SceneGameSettleDataPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneGameSettleDataPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneGameSettleDataPush()
  {
  }

  [DebuggerNonUserCode]
  public SceneGameSettleDataPush(SceneGameSettleDataPush other)
    : this()
  {
    this.levelClear_ = other.levelClear_;
    this.chestlingCount_ = other.chestlingCount_;
    this.nodeInfos_ = other.nodeInfos_.Clone();
    this.battleUpdateInfo_ = other.battleUpdateInfo_ != null ? other.battleUpdateInfo_.Clone() : (UpdateInfo) null;
    this.questUpdateInfo_ = other.questUpdateInfo_ != null ? other.questUpdateInfo_.Clone() : (UpdateInfo) null;
    this.settleUpdateInfo_ = other.settleUpdateInfo_ != null ? other.settleUpdateInfo_.Clone() : (UpdateInfo) null;
    this.chestlingUpdateInfo_ = other.chestlingUpdateInfo_ != null ? other.chestlingUpdateInfo_.Clone() : (UpdateInfo) null;
    this.questData_ = other.questData_.Clone();
    this.characterExpInfos_ = other.characterExpInfos_.Clone();
    this.accompanyExpInfos_ = other.accompanyExpInfos_.Clone();
    this.finishedQuestIDs_ = other.finishedQuestIDs_.Clone();
    this.featureStatuses_ = other.featureStatuses_.Clone();
    this.nextStoryLevelID_ = other.nextStoryLevelID_.Clone();
    this.finishedQuestPackIDs_ = other.finishedQuestPackIDs_.Clone();
    this.trackQuestData_ = other.trackQuestData_.Clone();
    this.levelID_ = other.levelID_;
    this.statData_ = other.statData_.Clone();
    this.questReward_ = other.questReward_.Clone();
    this.levelSettle_ = other.levelSettle_;
    this.clearTime_ = other.clearTime_;
    this.nextRound_ = other.nextRound_;
    this.tmpBoost_ = other.tmpBoost_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneGameSettleDataPush Clone() => new SceneGameSettleDataPush(this);

  [DebuggerNonUserCode]
  public bool LevelClear
  {
    get => this.levelClear_;
    set => this.levelClear_ = value;
  }

  [DebuggerNonUserCode]
  public int ChestlingCount
  {
    get => this.chestlingCount_;
    set => this.chestlingCount_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> NodeInfos => this.nodeInfos_;

  [DebuggerNonUserCode]
  public UpdateInfo BattleUpdateInfo
  {
    get => this.battleUpdateInfo_;
    set => this.battleUpdateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo QuestUpdateInfo
  {
    get => this.questUpdateInfo_;
    set => this.questUpdateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo SettleUpdateInfo
  {
    get => this.settleUpdateInfo_;
    set => this.settleUpdateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo ChestlingUpdateInfo
  {
    get => this.chestlingUpdateInfo_;
    set => this.chestlingUpdateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public RepeatedField<CharacterExpInfo> CharacterExpInfos => this.characterExpInfos_;

  [DebuggerNonUserCode]
  public RepeatedField<AccompanyExpInfo> AccompanyExpInfos => this.accompanyExpInfos_;

  [DebuggerNonUserCode]
  public RepeatedField<int> FinishedQuestIDs => this.finishedQuestIDs_;

  [DebuggerNonUserCode]
  public MapField<int, FeatureStatus> FeatureStatuses => this.featureStatuses_;

  [DebuggerNonUserCode]
  public RepeatedField<int> NextStoryLevelID => this.nextStoryLevelID_;

  [DebuggerNonUserCode]
  public RepeatedField<int> FinishedQuestPackIDs => this.finishedQuestPackIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<Protos.TrackQuestData> TrackQuestData => this.trackQuestData_;

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<Protos.StatData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public MapField<int, int> QuestReward => this.questReward_;

  [DebuggerNonUserCode]
  public bool LevelSettle
  {
    get => this.levelSettle_;
    set => this.levelSettle_ = value;
  }

  [DebuggerNonUserCode]
  public int ClearTime
  {
    get => this.clearTime_;
    set => this.clearTime_ = value;
  }

  [DebuggerNonUserCode]
  public int NextRound
  {
    get => this.nextRound_;
    set => this.nextRound_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BoostType> TmpBoost => this.tmpBoost_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneGameSettleDataPush);

  [DebuggerNonUserCode]
  public bool Equals(SceneGameSettleDataPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelClear == other.LevelClear && this.ChestlingCount == other.ChestlingCount && this.nodeInfos_.Equals(other.nodeInfos_) && object.Equals((object) this.BattleUpdateInfo, (object) other.BattleUpdateInfo) && object.Equals((object) this.QuestUpdateInfo, (object) other.QuestUpdateInfo) && object.Equals((object) this.SettleUpdateInfo, (object) other.SettleUpdateInfo) && object.Equals((object) this.ChestlingUpdateInfo, (object) other.ChestlingUpdateInfo) && this.questData_.Equals(other.questData_) && this.characterExpInfos_.Equals(other.characterExpInfos_) && this.accompanyExpInfos_.Equals(other.accompanyExpInfos_) && this.finishedQuestIDs_.Equals(other.finishedQuestIDs_) && this.FeatureStatuses.Equals(other.FeatureStatuses) && this.nextStoryLevelID_.Equals(other.nextStoryLevelID_) && this.finishedQuestPackIDs_.Equals(other.finishedQuestPackIDs_) && this.trackQuestData_.Equals(other.trackQuestData_) && this.LevelID == other.LevelID && this.statData_.Equals(other.statData_) && this.QuestReward.Equals(other.QuestReward) && this.LevelSettle == other.LevelSettle && this.ClearTime == other.ClearTime && this.NextRound == other.NextRound && this.tmpBoost_.Equals(other.tmpBoost_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    bool flag;
    if (this.LevelClear)
    {
      int num2 = num1;
      flag = this.LevelClear;
      int hashCode = flag.GetHashCode();
      num1 = num2 ^ hashCode;
    }
    int num3;
    if (this.ChestlingCount != 0)
    {
      int num4 = num1;
      num3 = this.ChestlingCount;
      int hashCode = num3.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int num5 = num1 ^ this.nodeInfos_.GetHashCode();
    if (this.battleUpdateInfo_ != null)
      num5 ^= this.BattleUpdateInfo.GetHashCode();
    if (this.questUpdateInfo_ != null)
      num5 ^= this.QuestUpdateInfo.GetHashCode();
    if (this.settleUpdateInfo_ != null)
      num5 ^= this.SettleUpdateInfo.GetHashCode();
    if (this.chestlingUpdateInfo_ != null)
      num5 ^= this.ChestlingUpdateInfo.GetHashCode();
    int num6 = num5 ^ this.questData_.GetHashCode() ^ this.characterExpInfos_.GetHashCode() ^ this.accompanyExpInfos_.GetHashCode() ^ this.finishedQuestIDs_.GetHashCode() ^ this.FeatureStatuses.GetHashCode() ^ this.nextStoryLevelID_.GetHashCode() ^ this.finishedQuestPackIDs_.GetHashCode() ^ this.trackQuestData_.GetHashCode();
    if (this.LevelID != 0)
    {
      int num7 = num6;
      num3 = this.LevelID;
      int hashCode = num3.GetHashCode();
      num6 = num7 ^ hashCode;
    }
    int num8 = num6 ^ this.statData_.GetHashCode() ^ this.QuestReward.GetHashCode();
    if (this.LevelSettle)
    {
      int num9 = num8;
      flag = this.LevelSettle;
      int hashCode = flag.GetHashCode();
      num8 = num9 ^ hashCode;
    }
    if (this.ClearTime != 0)
    {
      int num10 = num8;
      num3 = this.ClearTime;
      int hashCode = num3.GetHashCode();
      num8 = num10 ^ hashCode;
    }
    if (this.NextRound != 0)
    {
      int num11 = num8;
      num3 = this.NextRound;
      int hashCode = num3.GetHashCode();
      num8 = num11 ^ hashCode;
    }
    int hashCode1 = num8 ^ this.tmpBoost_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LevelClear)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.LevelClear);
    }
    if (this.ChestlingCount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ChestlingCount);
    }
    this.nodeInfos_.WriteTo(output, SceneGameSettleDataPush._repeated_nodeInfos_codec);
    if (this.battleUpdateInfo_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.BattleUpdateInfo);
    }
    if (this.questUpdateInfo_ != null)
    {
      output.WriteRawTag((byte) 50);
      output.WriteMessage((IMessage) this.QuestUpdateInfo);
    }
    if (this.settleUpdateInfo_ != null)
    {
      output.WriteRawTag((byte) 58);
      output.WriteMessage((IMessage) this.SettleUpdateInfo);
    }
    if (this.chestlingUpdateInfo_ != null)
    {
      output.WriteRawTag((byte) 66);
      output.WriteMessage((IMessage) this.ChestlingUpdateInfo);
    }
    this.questData_.WriteTo(output, SceneGameSettleDataPush._repeated_questData_codec);
    this.characterExpInfos_.WriteTo(output, SceneGameSettleDataPush._repeated_characterExpInfos_codec);
    this.accompanyExpInfos_.WriteTo(output, SceneGameSettleDataPush._repeated_accompanyExpInfos_codec);
    this.finishedQuestIDs_.WriteTo(output, SceneGameSettleDataPush._repeated_finishedQuestIDs_codec);
    this.featureStatuses_.WriteTo(output, SceneGameSettleDataPush._map_featureStatuses_codec);
    this.nextStoryLevelID_.WriteTo(output, SceneGameSettleDataPush._repeated_nextStoryLevelID_codec);
    this.finishedQuestPackIDs_.WriteTo(output, SceneGameSettleDataPush._repeated_finishedQuestPackIDs_codec);
    this.trackQuestData_.WriteTo(output, SceneGameSettleDataPush._repeated_trackQuestData_codec);
    if (this.LevelID != 0)
    {
      output.WriteRawTag((byte) 136, (byte) 1);
      output.WriteInt32(this.LevelID);
    }
    this.statData_.WriteTo(output, SceneGameSettleDataPush._repeated_statData_codec);
    this.questReward_.WriteTo(output, SceneGameSettleDataPush._map_questReward_codec);
    if (this.LevelSettle)
    {
      output.WriteRawTag((byte) 160 /*0xA0*/, (byte) 1);
      output.WriteBool(this.LevelSettle);
    }
    if (this.ClearTime != 0)
    {
      output.WriteRawTag((byte) 168, (byte) 1);
      output.WriteInt32(this.ClearTime);
    }
    if (this.NextRound != 0)
    {
      output.WriteRawTag((byte) 176 /*0xB0*/, (byte) 1);
      output.WriteInt32(this.NextRound);
    }
    this.tmpBoost_.WriteTo(output, SceneGameSettleDataPush._repeated_tmpBoost_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num1 = 0;
    if (this.LevelClear)
      num1 += 2;
    if (this.ChestlingCount != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.ChestlingCount);
    int num2 = num1 + this.nodeInfos_.CalculateSize(SceneGameSettleDataPush._repeated_nodeInfos_codec);
    if (this.battleUpdateInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BattleUpdateInfo);
    if (this.questUpdateInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.QuestUpdateInfo);
    if (this.settleUpdateInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.SettleUpdateInfo);
    if (this.chestlingUpdateInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ChestlingUpdateInfo);
    int num3 = num2 + this.questData_.CalculateSize(SceneGameSettleDataPush._repeated_questData_codec) + this.characterExpInfos_.CalculateSize(SceneGameSettleDataPush._repeated_characterExpInfos_codec) + this.accompanyExpInfos_.CalculateSize(SceneGameSettleDataPush._repeated_accompanyExpInfos_codec) + this.finishedQuestIDs_.CalculateSize(SceneGameSettleDataPush._repeated_finishedQuestIDs_codec) + this.featureStatuses_.CalculateSize(SceneGameSettleDataPush._map_featureStatuses_codec) + this.nextStoryLevelID_.CalculateSize(SceneGameSettleDataPush._repeated_nextStoryLevelID_codec) + this.finishedQuestPackIDs_.CalculateSize(SceneGameSettleDataPush._repeated_finishedQuestPackIDs_codec) + this.trackQuestData_.CalculateSize(SceneGameSettleDataPush._repeated_trackQuestData_codec);
    if (this.LevelID != 0)
      num3 += 2 + CodedOutputStream.ComputeInt32Size(this.LevelID);
    int num4 = num3 + this.statData_.CalculateSize(SceneGameSettleDataPush._repeated_statData_codec) + this.questReward_.CalculateSize(SceneGameSettleDataPush._map_questReward_codec);
    if (this.LevelSettle)
      num4 += 3;
    if (this.ClearTime != 0)
      num4 += 2 + CodedOutputStream.ComputeInt32Size(this.ClearTime);
    if (this.NextRound != 0)
      num4 += 2 + CodedOutputStream.ComputeInt32Size(this.NextRound);
    int size = num4 + this.tmpBoost_.CalculateSize(SceneGameSettleDataPush._repeated_tmpBoost_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneGameSettleDataPush other)
  {
    if (other == null)
      return;
    if (other.LevelClear)
      this.LevelClear = other.LevelClear;
    if (other.ChestlingCount != 0)
      this.ChestlingCount = other.ChestlingCount;
    this.nodeInfos_.Add((IEnumerable<NodeInfo>) other.nodeInfos_);
    if (other.battleUpdateInfo_ != null)
    {
      if (this.battleUpdateInfo_ == null)
        this.BattleUpdateInfo = new UpdateInfo();
      this.BattleUpdateInfo.MergeFrom(other.BattleUpdateInfo);
    }
    if (other.questUpdateInfo_ != null)
    {
      if (this.questUpdateInfo_ == null)
        this.QuestUpdateInfo = new UpdateInfo();
      this.QuestUpdateInfo.MergeFrom(other.QuestUpdateInfo);
    }
    if (other.settleUpdateInfo_ != null)
    {
      if (this.settleUpdateInfo_ == null)
        this.SettleUpdateInfo = new UpdateInfo();
      this.SettleUpdateInfo.MergeFrom(other.SettleUpdateInfo);
    }
    if (other.chestlingUpdateInfo_ != null)
    {
      if (this.chestlingUpdateInfo_ == null)
        this.ChestlingUpdateInfo = new UpdateInfo();
      this.ChestlingUpdateInfo.MergeFrom(other.ChestlingUpdateInfo);
    }
    this.questData_.Add((IEnumerable<ShowQuestData>) other.questData_);
    this.characterExpInfos_.Add((IEnumerable<CharacterExpInfo>) other.characterExpInfos_);
    this.accompanyExpInfos_.Add((IEnumerable<AccompanyExpInfo>) other.accompanyExpInfos_);
    this.finishedQuestIDs_.Add((IEnumerable<int>) other.finishedQuestIDs_);
    this.featureStatuses_.Add((IDictionary<int, FeatureStatus>) other.featureStatuses_);
    this.nextStoryLevelID_.Add((IEnumerable<int>) other.nextStoryLevelID_);
    this.finishedQuestPackIDs_.Add((IEnumerable<int>) other.finishedQuestPackIDs_);
    this.trackQuestData_.Add((IEnumerable<Protos.TrackQuestData>) other.trackQuestData_);
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
    this.statData_.Add((IEnumerable<Protos.StatData>) other.statData_);
    this.questReward_.Add((IDictionary<int, int>) other.questReward_);
    if (other.LevelSettle)
      this.LevelSettle = other.LevelSettle;
    if (other.ClearTime != 0)
      this.ClearTime = other.ClearTime;
    if (other.NextRound != 0)
      this.NextRound = other.NextRound;
    this.tmpBoost_.Add((IEnumerable<BoostType>) other.tmpBoost_);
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
          this.LevelClear = input.ReadBool();
          continue;
        case 16 /*0x10*/:
          this.ChestlingCount = input.ReadInt32();
          continue;
        case 26:
          this.nodeInfos_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_nodeInfos_codec);
          continue;
        case 42:
          if (this.battleUpdateInfo_ == null)
            this.BattleUpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.BattleUpdateInfo);
          continue;
        case 50:
          if (this.questUpdateInfo_ == null)
            this.QuestUpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.QuestUpdateInfo);
          continue;
        case 58:
          if (this.settleUpdateInfo_ == null)
            this.SettleUpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.SettleUpdateInfo);
          continue;
        case 66:
          if (this.chestlingUpdateInfo_ == null)
            this.ChestlingUpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.ChestlingUpdateInfo);
          continue;
        case 74:
          this.questData_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_questData_codec);
          continue;
        case 82:
          this.characterExpInfos_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_characterExpInfos_codec);
          continue;
        case 90:
          this.accompanyExpInfos_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_accompanyExpInfos_codec);
          continue;
        case 96 /*0x60*/:
        case 98:
          this.finishedQuestIDs_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_finishedQuestIDs_codec);
          continue;
        case 106:
          this.featureStatuses_.AddEntriesFrom(input, SceneGameSettleDataPush._map_featureStatuses_codec);
          continue;
        case 112 /*0x70*/:
        case 114:
          this.nextStoryLevelID_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_nextStoryLevelID_codec);
          continue;
        case 120:
        case 122:
          this.finishedQuestPackIDs_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_finishedQuestPackIDs_codec);
          continue;
        case 130:
          this.trackQuestData_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_trackQuestData_codec);
          continue;
        case 136:
          this.LevelID = input.ReadInt32();
          continue;
        case 146:
          this.statData_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_statData_codec);
          continue;
        case 154:
          this.questReward_.AddEntriesFrom(input, SceneGameSettleDataPush._map_questReward_codec);
          continue;
        case 160 /*0xA0*/:
          this.LevelSettle = input.ReadBool();
          continue;
        case 168:
          this.ClearTime = input.ReadInt32();
          continue;
        case 176 /*0xB0*/:
          this.NextRound = input.ReadInt32();
          continue;
        case 186:
          this.tmpBoost_.AddEntriesFrom(input, SceneGameSettleDataPush._repeated_tmpBoost_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

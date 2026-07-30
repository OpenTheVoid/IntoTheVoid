// Decompiled with JetBrains decompiler
// Type: Protos.EventChangeInfoResponse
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

public sealed class EventChangeInfoResponse : 
  IMessage<EventChangeInfoResponse>,
  IMessage,
  IEquatable<EventChangeInfoResponse>,
  IDeepCloneable<EventChangeInfoResponse>
{
  private static readonly MessageParser<EventChangeInfoResponse> _parser = new MessageParser<EventChangeInfoResponse>((Func<EventChangeInfoResponse>) (() => new EventChangeInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int IsOpeningFieldNumber = 1;
  private bool isOpening_;
  public const int EventIDFieldNumber = 2;
  private int eventID_;
  public const int QuestDataFieldNumber = 3;
  private static readonly FieldCodec<ShowQuestData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestData>(26U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> questData_ = new RepeatedField<ShowQuestData>();
  public const int NodeInfosFieldNumber = 4;
  private static readonly FieldCodec<NodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<NodeInfo>(34U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> nodeInfos_ = new RepeatedField<NodeInfo>();
  public const int EventListFieldNumber = 5;
  private static readonly FieldCodec<EventItem> _repeated_eventList_codec = FieldCodec.ForMessage<EventItem>(42U, EventItem.Parser);
  private readonly RepeatedField<EventItem> eventList_ = new RepeatedField<EventItem>();
  public const int InteractionStateListFieldNumber = 6;
  private static readonly FieldCodec<InteractionState> _repeated_interactionStateList_codec = FieldCodec.ForMessage<InteractionState>(50U, InteractionState.Parser);
  private readonly RepeatedField<InteractionState> interactionStateList_ = new RepeatedField<InteractionState>();
  public const int StatDataFieldNumber = 7;
  private static readonly FieldCodec<Protos.StatData> _repeated_statData_codec = FieldCodec.ForMessage<Protos.StatData>(58U, Protos.StatData.Parser);
  private readonly RepeatedField<Protos.StatData> statData_ = new RepeatedField<Protos.StatData>();
  public const int SnakeInfoFieldNumber = 8;
  private SnakeNewYearInfo snakeInfo_;
  public const int AirEventInfoFieldNumber = 9;
  private AirEventInfo airEventInfo_;
  public const int StageEventInfoFieldNumber = 10;
  private MultiStageEventInfo stageEventInfo_;
  public const int RivenShopChangeInfoFieldNumber = 11;
  private RivenShopChangeInfo rivenShopChangeInfo_;
  public const int MilestoneInfosFieldNumber = 12;
  private static readonly FieldCodec<MileInfoByEvent> _repeated_milestoneInfos_codec = FieldCodec.ForMessage<MileInfoByEvent>(98U, MileInfoByEvent.Parser);
  private readonly RepeatedField<MileInfoByEvent> milestoneInfos_ = new RepeatedField<MileInfoByEvent>();
  public const int BountyInfosFieldNumber = 13;
  private static readonly FieldCodec<BountyInEvent> _repeated_bountyInfos_codec = FieldCodec.ForMessage<BountyInEvent>(106U, BountyInEvent.Parser);
  private readonly RepeatedField<BountyInEvent> bountyInfos_ = new RepeatedField<BountyInEvent>();
  public const int SystemBoostInfoFieldNumber = 14;
  private SystemBoostInfoResponse systemBoostInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<EventChangeInfoResponse> Parser => EventChangeInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[41];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventChangeInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventChangeInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public EventChangeInfoResponse(EventChangeInfoResponse other)
    : this()
  {
    this.isOpening_ = other.isOpening_;
    this.eventID_ = other.eventID_;
    this.questData_ = other.questData_.Clone();
    this.nodeInfos_ = other.nodeInfos_.Clone();
    this.eventList_ = other.eventList_.Clone();
    this.interactionStateList_ = other.interactionStateList_.Clone();
    this.statData_ = other.statData_.Clone();
    this.snakeInfo_ = other.snakeInfo_ != null ? other.snakeInfo_.Clone() : (SnakeNewYearInfo) null;
    this.airEventInfo_ = other.airEventInfo_ != null ? other.airEventInfo_.Clone() : (AirEventInfo) null;
    this.stageEventInfo_ = other.stageEventInfo_ != null ? other.stageEventInfo_.Clone() : (MultiStageEventInfo) null;
    this.rivenShopChangeInfo_ = other.rivenShopChangeInfo_ != null ? other.rivenShopChangeInfo_.Clone() : (RivenShopChangeInfo) null;
    this.milestoneInfos_ = other.milestoneInfos_.Clone();
    this.bountyInfos_ = other.bountyInfos_.Clone();
    this.systemBoostInfo_ = other.systemBoostInfo_ != null ? other.systemBoostInfo_.Clone() : (SystemBoostInfoResponse) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventChangeInfoResponse Clone() => new EventChangeInfoResponse(this);

  [DebuggerNonUserCode]
  public bool IsOpening
  {
    get => this.isOpening_;
    set => this.isOpening_ = value;
  }

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> NodeInfos => this.nodeInfos_;

  [DebuggerNonUserCode]
  public RepeatedField<EventItem> EventList => this.eventList_;

  [DebuggerNonUserCode]
  public RepeatedField<InteractionState> InteractionStateList => this.interactionStateList_;

  [DebuggerNonUserCode]
  public RepeatedField<Protos.StatData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public SnakeNewYearInfo SnakeInfo
  {
    get => this.snakeInfo_;
    set => this.snakeInfo_ = value;
  }

  [DebuggerNonUserCode]
  public AirEventInfo AirEventInfo
  {
    get => this.airEventInfo_;
    set => this.airEventInfo_ = value;
  }

  [DebuggerNonUserCode]
  public MultiStageEventInfo StageEventInfo
  {
    get => this.stageEventInfo_;
    set => this.stageEventInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RivenShopChangeInfo RivenShopChangeInfo
  {
    get => this.rivenShopChangeInfo_;
    set => this.rivenShopChangeInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<MileInfoByEvent> MilestoneInfos => this.milestoneInfos_;

  [DebuggerNonUserCode]
  public RepeatedField<BountyInEvent> BountyInfos => this.bountyInfos_;

  [DebuggerNonUserCode]
  public SystemBoostInfoResponse SystemBoostInfo
  {
    get => this.systemBoostInfo_;
    set => this.systemBoostInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventChangeInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(EventChangeInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.IsOpening == other.IsOpening && this.EventID == other.EventID && this.questData_.Equals(other.questData_) && this.nodeInfos_.Equals(other.nodeInfos_) && this.eventList_.Equals(other.eventList_) && this.interactionStateList_.Equals(other.interactionStateList_) && this.statData_.Equals(other.statData_) && object.Equals((object) this.SnakeInfo, (object) other.SnakeInfo) && object.Equals((object) this.AirEventInfo, (object) other.AirEventInfo) && object.Equals((object) this.StageEventInfo, (object) other.StageEventInfo) && object.Equals((object) this.RivenShopChangeInfo, (object) other.RivenShopChangeInfo) && this.milestoneInfos_.Equals(other.milestoneInfos_) && this.bountyInfos_.Equals(other.bountyInfos_) && object.Equals((object) this.SystemBoostInfo, (object) other.SystemBoostInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.IsOpening)
      num1 ^= this.IsOpening.GetHashCode();
    if (this.EventID != 0)
      num1 ^= this.EventID.GetHashCode();
    int num2 = num1 ^ this.questData_.GetHashCode() ^ this.nodeInfos_.GetHashCode() ^ this.eventList_.GetHashCode() ^ this.interactionStateList_.GetHashCode() ^ this.statData_.GetHashCode();
    if (this.snakeInfo_ != null)
      num2 ^= this.SnakeInfo.GetHashCode();
    if (this.airEventInfo_ != null)
      num2 ^= this.AirEventInfo.GetHashCode();
    if (this.stageEventInfo_ != null)
      num2 ^= this.StageEventInfo.GetHashCode();
    if (this.rivenShopChangeInfo_ != null)
      num2 ^= this.RivenShopChangeInfo.GetHashCode();
    int hashCode = num2 ^ this.milestoneInfos_.GetHashCode() ^ this.bountyInfos_.GetHashCode();
    if (this.systemBoostInfo_ != null)
      hashCode ^= this.SystemBoostInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.IsOpening)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.IsOpening);
    }
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.EventID);
    }
    this.questData_.WriteTo(output, EventChangeInfoResponse._repeated_questData_codec);
    this.nodeInfos_.WriteTo(output, EventChangeInfoResponse._repeated_nodeInfos_codec);
    this.eventList_.WriteTo(output, EventChangeInfoResponse._repeated_eventList_codec);
    this.interactionStateList_.WriteTo(output, EventChangeInfoResponse._repeated_interactionStateList_codec);
    this.statData_.WriteTo(output, EventChangeInfoResponse._repeated_statData_codec);
    if (this.snakeInfo_ != null)
    {
      output.WriteRawTag((byte) 66);
      output.WriteMessage((IMessage) this.SnakeInfo);
    }
    if (this.airEventInfo_ != null)
    {
      output.WriteRawTag((byte) 74);
      output.WriteMessage((IMessage) this.AirEventInfo);
    }
    if (this.stageEventInfo_ != null)
    {
      output.WriteRawTag((byte) 82);
      output.WriteMessage((IMessage) this.StageEventInfo);
    }
    if (this.rivenShopChangeInfo_ != null)
    {
      output.WriteRawTag((byte) 90);
      output.WriteMessage((IMessage) this.RivenShopChangeInfo);
    }
    this.milestoneInfos_.WriteTo(output, EventChangeInfoResponse._repeated_milestoneInfos_codec);
    this.bountyInfos_.WriteTo(output, EventChangeInfoResponse._repeated_bountyInfos_codec);
    if (this.systemBoostInfo_ != null)
    {
      output.WriteRawTag((byte) 114);
      output.WriteMessage((IMessage) this.SystemBoostInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num1 = 0;
    if (this.IsOpening)
      num1 += 2;
    if (this.EventID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    int num2 = num1 + this.questData_.CalculateSize(EventChangeInfoResponse._repeated_questData_codec) + this.nodeInfos_.CalculateSize(EventChangeInfoResponse._repeated_nodeInfos_codec) + this.eventList_.CalculateSize(EventChangeInfoResponse._repeated_eventList_codec) + this.interactionStateList_.CalculateSize(EventChangeInfoResponse._repeated_interactionStateList_codec) + this.statData_.CalculateSize(EventChangeInfoResponse._repeated_statData_codec);
    if (this.snakeInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.SnakeInfo);
    if (this.airEventInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.AirEventInfo);
    if (this.stageEventInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.StageEventInfo);
    if (this.rivenShopChangeInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.RivenShopChangeInfo);
    int size = num2 + this.milestoneInfos_.CalculateSize(EventChangeInfoResponse._repeated_milestoneInfos_codec) + this.bountyInfos_.CalculateSize(EventChangeInfoResponse._repeated_bountyInfos_codec);
    if (this.systemBoostInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.SystemBoostInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventChangeInfoResponse other)
  {
    if (other == null)
      return;
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    this.questData_.Add((IEnumerable<ShowQuestData>) other.questData_);
    this.nodeInfos_.Add((IEnumerable<NodeInfo>) other.nodeInfos_);
    this.eventList_.Add((IEnumerable<EventItem>) other.eventList_);
    this.interactionStateList_.Add((IEnumerable<InteractionState>) other.interactionStateList_);
    this.statData_.Add((IEnumerable<Protos.StatData>) other.statData_);
    if (other.snakeInfo_ != null)
    {
      if (this.snakeInfo_ == null)
        this.SnakeInfo = new SnakeNewYearInfo();
      this.SnakeInfo.MergeFrom(other.SnakeInfo);
    }
    if (other.airEventInfo_ != null)
    {
      if (this.airEventInfo_ == null)
        this.AirEventInfo = new AirEventInfo();
      this.AirEventInfo.MergeFrom(other.AirEventInfo);
    }
    if (other.stageEventInfo_ != null)
    {
      if (this.stageEventInfo_ == null)
        this.StageEventInfo = new MultiStageEventInfo();
      this.StageEventInfo.MergeFrom(other.StageEventInfo);
    }
    if (other.rivenShopChangeInfo_ != null)
    {
      if (this.rivenShopChangeInfo_ == null)
        this.RivenShopChangeInfo = new RivenShopChangeInfo();
      this.RivenShopChangeInfo.MergeFrom(other.RivenShopChangeInfo);
    }
    this.milestoneInfos_.Add((IEnumerable<MileInfoByEvent>) other.milestoneInfos_);
    this.bountyInfos_.Add((IEnumerable<BountyInEvent>) other.bountyInfos_);
    if (other.systemBoostInfo_ != null)
    {
      if (this.systemBoostInfo_ == null)
        this.SystemBoostInfo = new SystemBoostInfoResponse();
      this.SystemBoostInfo.MergeFrom(other.SystemBoostInfo);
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
          this.IsOpening = input.ReadBool();
          continue;
        case 16 /*0x10*/:
          this.EventID = input.ReadInt32();
          continue;
        case 26:
          this.questData_.AddEntriesFrom(input, EventChangeInfoResponse._repeated_questData_codec);
          continue;
        case 34:
          this.nodeInfos_.AddEntriesFrom(input, EventChangeInfoResponse._repeated_nodeInfos_codec);
          continue;
        case 42:
          this.eventList_.AddEntriesFrom(input, EventChangeInfoResponse._repeated_eventList_codec);
          continue;
        case 50:
          this.interactionStateList_.AddEntriesFrom(input, EventChangeInfoResponse._repeated_interactionStateList_codec);
          continue;
        case 58:
          this.statData_.AddEntriesFrom(input, EventChangeInfoResponse._repeated_statData_codec);
          continue;
        case 66:
          if (this.snakeInfo_ == null)
            this.SnakeInfo = new SnakeNewYearInfo();
          input.ReadMessage((IMessage) this.SnakeInfo);
          continue;
        case 74:
          if (this.airEventInfo_ == null)
            this.AirEventInfo = new AirEventInfo();
          input.ReadMessage((IMessage) this.AirEventInfo);
          continue;
        case 82:
          if (this.stageEventInfo_ == null)
            this.StageEventInfo = new MultiStageEventInfo();
          input.ReadMessage((IMessage) this.StageEventInfo);
          continue;
        case 90:
          if (this.rivenShopChangeInfo_ == null)
            this.RivenShopChangeInfo = new RivenShopChangeInfo();
          input.ReadMessage((IMessage) this.RivenShopChangeInfo);
          continue;
        case 98:
          this.milestoneInfos_.AddEntriesFrom(input, EventChangeInfoResponse._repeated_milestoneInfos_codec);
          continue;
        case 106:
          this.bountyInfos_.AddEntriesFrom(input, EventChangeInfoResponse._repeated_bountyInfos_codec);
          continue;
        case 114:
          if (this.systemBoostInfo_ == null)
            this.SystemBoostInfo = new SystemBoostInfoResponse();
          input.ReadMessage((IMessage) this.SystemBoostInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

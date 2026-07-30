// Decompiled with JetBrains decompiler
// Type: Protos.QuestRewardResponse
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

public sealed class QuestRewardResponse : 
  IMessage<QuestRewardResponse>,
  IMessage,
  IEquatable<QuestRewardResponse>,
  IDeepCloneable<QuestRewardResponse>
{
  private static readonly MessageParser<QuestRewardResponse> _parser = new MessageParser<QuestRewardResponse>((Func<QuestRewardResponse>) (() => new QuestRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int QuestDataFieldNumber = 1;
  private static readonly FieldCodec<ShowQuestData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestData>(10U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> questData_ = new RepeatedField<ShowQuestData>();
  public const int ItemsFieldNumber = 2;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;
  public const int NodeInfosFieldNumber = 4;
  private static readonly FieldCodec<NodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<NodeInfo>(34U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> nodeInfos_ = new RepeatedField<NodeInfo>();
  public const int FinishedQuestIDsFieldNumber = 5;
  private static readonly FieldCodec<int> _repeated_finishedQuestIDs_codec = FieldCodec.ForInt32(42U);
  private readonly RepeatedField<int> finishedQuestIDs_ = new RepeatedField<int>();
  public const int FinishedQuestPackIDsFieldNumber = 6;
  private static readonly FieldCodec<int> _repeated_finishedQuestPackIDs_codec = FieldCodec.ForInt32(50U);
  private readonly RepeatedField<int> finishedQuestPackIDs_ = new RepeatedField<int>();
  public const int TrackQuestDataFieldNumber = 7;
  private static readonly FieldCodec<Protos.TrackQuestData> _repeated_trackQuestData_codec = FieldCodec.ForMessage<Protos.TrackQuestData>(58U, Protos.TrackQuestData.Parser);
  private readonly RepeatedField<Protos.TrackQuestData> trackQuestData_ = new RepeatedField<Protos.TrackQuestData>();
  public const int FeatureStatusesFieldNumber = 8;
  private static readonly MapField<int, FeatureStatus>.Codec _map_featureStatuses_codec = new MapField<int, FeatureStatus>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForEnum<FeatureStatus>(16U /*0x10*/, (Func<FeatureStatus, int>) (x => (int) x), (Func<int, FeatureStatus>) (x => (FeatureStatus) x), FeatureStatus.Lock), 66U);
  private readonly MapField<int, FeatureStatus> featureStatuses_ = new MapField<int, FeatureStatus>();
  public const int SeqIDFieldNumber = 9;
  private int seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<QuestRewardResponse> Parser => QuestRewardResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[18];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public QuestRewardResponse(QuestRewardResponse other)
    : this()
  {
    this.questData_ = other.questData_.Clone();
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.nodeInfos_ = other.nodeInfos_.Clone();
    this.finishedQuestIDs_ = other.finishedQuestIDs_.Clone();
    this.finishedQuestPackIDs_ = other.finishedQuestPackIDs_.Clone();
    this.trackQuestData_ = other.trackQuestData_.Clone();
    this.featureStatuses_ = other.featureStatuses_.Clone();
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestRewardResponse Clone() => new QuestRewardResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> NodeInfos => this.nodeInfos_;

  [DebuggerNonUserCode]
  public RepeatedField<int> FinishedQuestIDs => this.finishedQuestIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<int> FinishedQuestPackIDs => this.finishedQuestPackIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<Protos.TrackQuestData> TrackQuestData => this.trackQuestData_;

  [DebuggerNonUserCode]
  public MapField<int, FeatureStatus> FeatureStatuses => this.featureStatuses_;

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(QuestRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questData_.Equals(other.questData_) && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.nodeInfos_.Equals(other.nodeInfos_) && this.finishedQuestIDs_.Equals(other.finishedQuestIDs_) && this.finishedQuestPackIDs_.Equals(other.finishedQuestPackIDs_) && this.trackQuestData_.Equals(other.trackQuestData_) && this.FeatureStatuses.Equals(other.FeatureStatuses) && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1 ^ this.questData_.GetHashCode();
    if (this.items_ != null)
      num ^= this.Items.GetHashCode();
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.nodeInfos_.GetHashCode() ^ this.finishedQuestIDs_.GetHashCode() ^ this.finishedQuestPackIDs_.GetHashCode() ^ this.trackQuestData_.GetHashCode() ^ this.FeatureStatuses.GetHashCode();
    if (this.SeqID != 0)
      hashCode ^= this.SeqID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questData_.WriteTo(output, QuestRewardResponse._repeated_questData_codec);
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.nodeInfos_.WriteTo(output, QuestRewardResponse._repeated_nodeInfos_codec);
    this.finishedQuestIDs_.WriteTo(output, QuestRewardResponse._repeated_finishedQuestIDs_codec);
    this.finishedQuestPackIDs_.WriteTo(output, QuestRewardResponse._repeated_finishedQuestPackIDs_codec);
    this.trackQuestData_.WriteTo(output, QuestRewardResponse._repeated_trackQuestData_codec);
    this.featureStatuses_.WriteTo(output, QuestRewardResponse._map_featureStatuses_codec);
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 72);
      output.WriteInt32(this.SeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0 + this.questData_.CalculateSize(QuestRewardResponse._repeated_questData_codec);
    if (this.items_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.nodeInfos_.CalculateSize(QuestRewardResponse._repeated_nodeInfos_codec) + this.finishedQuestIDs_.CalculateSize(QuestRewardResponse._repeated_finishedQuestIDs_codec) + this.finishedQuestPackIDs_.CalculateSize(QuestRewardResponse._repeated_finishedQuestPackIDs_codec) + this.trackQuestData_.CalculateSize(QuestRewardResponse._repeated_trackQuestData_codec) + this.featureStatuses_.CalculateSize(QuestRewardResponse._map_featureStatuses_codec);
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestRewardResponse other)
  {
    if (other == null)
      return;
    this.questData_.Add((IEnumerable<ShowQuestData>) other.questData_);
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this.nodeInfos_.Add((IEnumerable<NodeInfo>) other.nodeInfos_);
    this.finishedQuestIDs_.Add((IEnumerable<int>) other.finishedQuestIDs_);
    this.finishedQuestPackIDs_.Add((IEnumerable<int>) other.finishedQuestPackIDs_);
    this.trackQuestData_.Add((IEnumerable<Protos.TrackQuestData>) other.trackQuestData_);
    this.featureStatuses_.Add((IDictionary<int, FeatureStatus>) other.featureStatuses_);
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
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
          this.questData_.AddEntriesFrom(input, QuestRewardResponse._repeated_questData_codec);
          continue;
        case 18:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 34:
          this.nodeInfos_.AddEntriesFrom(input, QuestRewardResponse._repeated_nodeInfos_codec);
          continue;
        case 40:
        case 42:
          this.finishedQuestIDs_.AddEntriesFrom(input, QuestRewardResponse._repeated_finishedQuestIDs_codec);
          continue;
        case 48 /*0x30*/:
        case 50:
          this.finishedQuestPackIDs_.AddEntriesFrom(input, QuestRewardResponse._repeated_finishedQuestPackIDs_codec);
          continue;
        case 58:
          this.trackQuestData_.AddEntriesFrom(input, QuestRewardResponse._repeated_trackQuestData_codec);
          continue;
        case 66:
          this.featureStatuses_.AddEntriesFrom(input, QuestRewardResponse._map_featureStatuses_codec);
          continue;
        case 72:
          this.SeqID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

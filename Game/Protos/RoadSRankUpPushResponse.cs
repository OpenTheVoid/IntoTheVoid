// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankUpPushResponse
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

public sealed class RoadSRankUpPushResponse : 
  IMessage<RoadSRankUpPushResponse>,
  IMessage,
  IEquatable<RoadSRankUpPushResponse>,
  IDeepCloneable<RoadSRankUpPushResponse>
{
  private static readonly MessageParser<RoadSRankUpPushResponse> _parser = new MessageParser<RoadSRankUpPushResponse>((Func<RoadSRankUpPushResponse>) (() => new RoadSRankUpPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int NodeInfosFieldNumber = 1;
  private static readonly FieldCodec<NodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<NodeInfo>(10U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> nodeInfos_ = new RepeatedField<NodeInfo>();
  public const int QuestDataFieldNumber = 2;
  private static readonly FieldCodec<ShowQuestData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestData>(18U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> questData_ = new RepeatedField<ShowQuestData>();
  public const int FeatureStatusesFieldNumber = 3;
  private static readonly MapField<int, FeatureStatus>.Codec _map_featureStatuses_codec = new MapField<int, FeatureStatus>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForEnum<FeatureStatus>(16U /*0x10*/, (Func<FeatureStatus, int>) (x => (int) x), (Func<int, FeatureStatus>) (x => (FeatureStatus) x), FeatureStatus.Lock), 26U);
  private readonly MapField<int, FeatureStatus> featureStatuses_ = new MapField<int, FeatureStatus>();

  [DebuggerNonUserCode]
  public static MessageParser<RoadSRankUpPushResponse> Parser => RoadSRankUpPushResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RoadSRankReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoadSRankUpPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoadSRankUpPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public RoadSRankUpPushResponse(RoadSRankUpPushResponse other)
    : this()
  {
    this.nodeInfos_ = other.nodeInfos_.Clone();
    this.questData_ = other.questData_.Clone();
    this.featureStatuses_ = other.featureStatuses_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoadSRankUpPushResponse Clone() => new RoadSRankUpPushResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> NodeInfos => this.nodeInfos_;

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public MapField<int, FeatureStatus> FeatureStatuses => this.featureStatuses_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoadSRankUpPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(RoadSRankUpPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.nodeInfos_.Equals(other.nodeInfos_) && this.questData_.Equals(other.questData_) && this.FeatureStatuses.Equals(other.FeatureStatuses) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.nodeInfos_.GetHashCode() ^ this.questData_.GetHashCode() ^ this.FeatureStatuses.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.nodeInfos_.WriteTo(output, RoadSRankUpPushResponse._repeated_nodeInfos_codec);
    this.questData_.WriteTo(output, RoadSRankUpPushResponse._repeated_questData_codec);
    this.featureStatuses_.WriteTo(output, RoadSRankUpPushResponse._map_featureStatuses_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.nodeInfos_.CalculateSize(RoadSRankUpPushResponse._repeated_nodeInfos_codec) + this.questData_.CalculateSize(RoadSRankUpPushResponse._repeated_questData_codec) + this.featureStatuses_.CalculateSize(RoadSRankUpPushResponse._map_featureStatuses_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoadSRankUpPushResponse other)
  {
    if (other == null)
      return;
    this.nodeInfos_.Add((IEnumerable<NodeInfo>) other.nodeInfos_);
    this.questData_.Add((IEnumerable<ShowQuestData>) other.questData_);
    this.featureStatuses_.Add((IDictionary<int, FeatureStatus>) other.featureStatuses_);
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
          this.nodeInfos_.AddEntriesFrom(input, RoadSRankUpPushResponse._repeated_nodeInfos_codec);
          continue;
        case 18:
          this.questData_.AddEntriesFrom(input, RoadSRankUpPushResponse._repeated_questData_codec);
          continue;
        case 26:
          this.featureStatuses_.AddEntriesFrom(input, RoadSRankUpPushResponse._map_featureStatuses_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

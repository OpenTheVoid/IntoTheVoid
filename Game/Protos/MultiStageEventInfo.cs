// Decompiled with JetBrains decompiler
// Type: Protos.MultiStageEventInfo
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

public sealed class MultiStageEventInfo : 
  IMessage<MultiStageEventInfo>,
  IMessage,
  IEquatable<MultiStageEventInfo>,
  IDeepCloneable<MultiStageEventInfo>
{
  private static readonly MessageParser<MultiStageEventInfo> _parser = new MessageParser<MultiStageEventInfo>((Func<MultiStageEventInfo>) (() => new MultiStageEventInfo()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int StagesFieldNumber = 2;
  private static readonly FieldCodec<SingleStageEventInfo> _repeated_stages_codec = FieldCodec.ForMessage<SingleStageEventInfo>(18U, SingleStageEventInfo.Parser);
  private readonly RepeatedField<SingleStageEventInfo> stages_ = new RepeatedField<SingleStageEventInfo>();
  public const int MissionIDsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_missionIDs_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> missionIDs_ = new RepeatedField<int>();
  public const int TagInfoFieldNumber = 4;
  private static readonly MapField<string, int>.Codec _map_tagInfo_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 34U);
  private readonly MapField<string, int> tagInfo_ = new MapField<string, int>();
  public const int CompleteQuestsFieldNumber = 5;
  private static readonly FieldCodec<int> _repeated_completeQuests_codec = FieldCodec.ForInt32(42U);
  private readonly RepeatedField<int> completeQuests_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<MultiStageEventInfo> Parser => MultiStageEventInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[53];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MultiStageEventInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public MultiStageEventInfo()
  {
  }

  [DebuggerNonUserCode]
  public MultiStageEventInfo(MultiStageEventInfo other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.stages_ = other.stages_.Clone();
    this.missionIDs_ = other.missionIDs_.Clone();
    this.tagInfo_ = other.tagInfo_.Clone();
    this.completeQuests_ = other.completeQuests_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MultiStageEventInfo Clone() => new MultiStageEventInfo(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<SingleStageEventInfo> Stages => this.stages_;

  [DebuggerNonUserCode]
  public RepeatedField<int> MissionIDs => this.missionIDs_;

  [DebuggerNonUserCode]
  public MapField<string, int> TagInfo => this.tagInfo_;

  [DebuggerNonUserCode]
  public RepeatedField<int> CompleteQuests => this.completeQuests_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MultiStageEventInfo);

  [DebuggerNonUserCode]
  public bool Equals(MultiStageEventInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.stages_.Equals(other.stages_) && this.missionIDs_.Equals(other.missionIDs_) && this.TagInfo.Equals(other.TagInfo) && this.completeQuests_.Equals(other.completeQuests_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.EventID != 0)
      num ^= this.EventID.GetHashCode();
    int hashCode = num ^ this.stages_.GetHashCode() ^ this.missionIDs_.GetHashCode() ^ this.TagInfo.GetHashCode() ^ this.completeQuests_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    this.stages_.WriteTo(output, MultiStageEventInfo._repeated_stages_codec);
    this.missionIDs_.WriteTo(output, MultiStageEventInfo._repeated_missionIDs_codec);
    this.tagInfo_.WriteTo(output, MultiStageEventInfo._map_tagInfo_codec);
    this.completeQuests_.WriteTo(output, MultiStageEventInfo._repeated_completeQuests_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.EventID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    int size = num + this.stages_.CalculateSize(MultiStageEventInfo._repeated_stages_codec) + this.missionIDs_.CalculateSize(MultiStageEventInfo._repeated_missionIDs_codec) + this.tagInfo_.CalculateSize(MultiStageEventInfo._map_tagInfo_codec) + this.completeQuests_.CalculateSize(MultiStageEventInfo._repeated_completeQuests_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MultiStageEventInfo other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    this.stages_.Add((IEnumerable<SingleStageEventInfo>) other.stages_);
    this.missionIDs_.Add((IEnumerable<int>) other.missionIDs_);
    this.tagInfo_.Add((IDictionary<string, int>) other.tagInfo_);
    this.completeQuests_.Add((IEnumerable<int>) other.completeQuests_);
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
          this.EventID = input.ReadInt32();
          continue;
        case 18:
          this.stages_.AddEntriesFrom(input, MultiStageEventInfo._repeated_stages_codec);
          continue;
        case 24:
        case 26:
          this.missionIDs_.AddEntriesFrom(input, MultiStageEventInfo._repeated_missionIDs_codec);
          continue;
        case 34:
          this.tagInfo_.AddEntriesFrom(input, MultiStageEventInfo._map_tagInfo_codec);
          continue;
        case 40:
        case 42:
          this.completeQuests_.AddEntriesFrom(input, MultiStageEventInfo._repeated_completeQuests_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

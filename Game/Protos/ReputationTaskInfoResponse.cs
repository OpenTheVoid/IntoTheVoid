// Decompiled with JetBrains decompiler
// Type: Protos.ReputationTaskInfoResponse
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

public sealed class ReputationTaskInfoResponse : 
  IMessage<ReputationTaskInfoResponse>,
  IMessage,
  IEquatable<ReputationTaskInfoResponse>,
  IDeepCloneable<ReputationTaskInfoResponse>
{
  private static readonly MessageParser<ReputationTaskInfoResponse> _parser = new MessageParser<ReputationTaskInfoResponse>((Func<ReputationTaskInfoResponse>) (() => new ReputationTaskInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RefreshTimestampFieldNumber = 1;
  private long refreshTimestamp_;
  public const int TagInfoFieldNumber = 2;
  private static readonly MapField<string, int>.Codec _map_tagInfo_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<string, int> tagInfo_ = new MapField<string, int>();
  public const int FinishedTaskIDsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_finishedTaskIDs_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> finishedTaskIDs_ = new RepeatedField<int>();
  public const int TaskIDsFieldNumber = 4;
  private static readonly FieldCodec<int> _repeated_taskIDs_codec = FieldCodec.ForInt32(34U);
  private readonly RepeatedField<int> taskIDs_ = new RepeatedField<int>();
  public const int BindReputationTypeFieldNumber = 5;
  private int bindReputationType_;
  public const int TaskReputationGainFieldNumber = 6;
  private int taskReputationGain_;
  public const int MRReputationGainFieldNumber = 7;
  private int mRReputationGain_;
  public const int ReputationInfosFieldNumber = 8;
  private static readonly FieldCodec<ReputationInfo> _repeated_reputationInfos_codec = FieldCodec.ForMessage<ReputationInfo>(66U, ReputationInfo.Parser);
  private readonly RepeatedField<ReputationInfo> reputationInfos_ = new RepeatedField<ReputationInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<ReputationTaskInfoResponse> Parser
  {
    get => ReputationTaskInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReputationTaskInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReputationTaskInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReputationTaskInfoResponse(ReputationTaskInfoResponse other)
    : this()
  {
    this.refreshTimestamp_ = other.refreshTimestamp_;
    this.tagInfo_ = other.tagInfo_.Clone();
    this.finishedTaskIDs_ = other.finishedTaskIDs_.Clone();
    this.taskIDs_ = other.taskIDs_.Clone();
    this.bindReputationType_ = other.bindReputationType_;
    this.taskReputationGain_ = other.taskReputationGain_;
    this.mRReputationGain_ = other.mRReputationGain_;
    this.reputationInfos_ = other.reputationInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReputationTaskInfoResponse Clone() => new ReputationTaskInfoResponse(this);

  [DebuggerNonUserCode]
  public long RefreshTimestamp
  {
    get => this.refreshTimestamp_;
    set => this.refreshTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<string, int> TagInfo => this.tagInfo_;

  [DebuggerNonUserCode]
  public RepeatedField<int> FinishedTaskIDs => this.finishedTaskIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<int> TaskIDs => this.taskIDs_;

  [DebuggerNonUserCode]
  public int BindReputationType
  {
    get => this.bindReputationType_;
    set => this.bindReputationType_ = value;
  }

  [DebuggerNonUserCode]
  public int TaskReputationGain
  {
    get => this.taskReputationGain_;
    set => this.taskReputationGain_ = value;
  }

  [DebuggerNonUserCode]
  public int MRReputationGain
  {
    get => this.mRReputationGain_;
    set => this.mRReputationGain_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ReputationInfo> ReputationInfos => this.reputationInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReputationTaskInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReputationTaskInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RefreshTimestamp == other.RefreshTimestamp && this.TagInfo.Equals(other.TagInfo) && this.finishedTaskIDs_.Equals(other.finishedTaskIDs_) && this.taskIDs_.Equals(other.taskIDs_) && this.BindReputationType == other.BindReputationType && this.TaskReputationGain == other.TaskReputationGain && this.MRReputationGain == other.MRReputationGain && this.reputationInfos_.Equals(other.reputationInfos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.RefreshTimestamp != 0L)
      num1 ^= this.RefreshTimestamp.GetHashCode();
    int num2 = num1 ^ this.TagInfo.GetHashCode() ^ this.finishedTaskIDs_.GetHashCode() ^ this.taskIDs_.GetHashCode();
    int num3;
    if (this.BindReputationType != 0)
    {
      int num4 = num2;
      num3 = this.BindReputationType;
      int hashCode = num3.GetHashCode();
      num2 = num4 ^ hashCode;
    }
    if (this.TaskReputationGain != 0)
    {
      int num5 = num2;
      num3 = this.TaskReputationGain;
      int hashCode = num3.GetHashCode();
      num2 = num5 ^ hashCode;
    }
    if (this.MRReputationGain != 0)
    {
      int num6 = num2;
      num3 = this.MRReputationGain;
      int hashCode = num3.GetHashCode();
      num2 = num6 ^ hashCode;
    }
    int hashCode1 = num2 ^ this.reputationInfos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RefreshTimestamp != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.RefreshTimestamp);
    }
    this.tagInfo_.WriteTo(output, ReputationTaskInfoResponse._map_tagInfo_codec);
    this.finishedTaskIDs_.WriteTo(output, ReputationTaskInfoResponse._repeated_finishedTaskIDs_codec);
    this.taskIDs_.WriteTo(output, ReputationTaskInfoResponse._repeated_taskIDs_codec);
    if (this.BindReputationType != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.BindReputationType);
    }
    if (this.TaskReputationGain != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.TaskReputationGain);
    }
    if (this.MRReputationGain != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.MRReputationGain);
    }
    this.reputationInfos_.WriteTo(output, ReputationTaskInfoResponse._repeated_reputationInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num1 = 0;
    if (this.RefreshTimestamp != 0L)
      num1 += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTimestamp);
    int num2 = num1 + this.tagInfo_.CalculateSize(ReputationTaskInfoResponse._map_tagInfo_codec) + this.finishedTaskIDs_.CalculateSize(ReputationTaskInfoResponse._repeated_finishedTaskIDs_codec) + this.taskIDs_.CalculateSize(ReputationTaskInfoResponse._repeated_taskIDs_codec);
    if (this.BindReputationType != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.BindReputationType);
    if (this.TaskReputationGain != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.TaskReputationGain);
    if (this.MRReputationGain != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.MRReputationGain);
    int size = num2 + this.reputationInfos_.CalculateSize(ReputationTaskInfoResponse._repeated_reputationInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReputationTaskInfoResponse other)
  {
    if (other == null)
      return;
    if (other.RefreshTimestamp != 0L)
      this.RefreshTimestamp = other.RefreshTimestamp;
    this.tagInfo_.Add((IDictionary<string, int>) other.tagInfo_);
    this.finishedTaskIDs_.Add((IEnumerable<int>) other.finishedTaskIDs_);
    this.taskIDs_.Add((IEnumerable<int>) other.taskIDs_);
    if (other.BindReputationType != 0)
      this.BindReputationType = other.BindReputationType;
    if (other.TaskReputationGain != 0)
      this.TaskReputationGain = other.TaskReputationGain;
    if (other.MRReputationGain != 0)
      this.MRReputationGain = other.MRReputationGain;
    this.reputationInfos_.Add((IEnumerable<ReputationInfo>) other.reputationInfos_);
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
          this.RefreshTimestamp = input.ReadInt64();
          continue;
        case 18:
          this.tagInfo_.AddEntriesFrom(input, ReputationTaskInfoResponse._map_tagInfo_codec);
          continue;
        case 24:
        case 26:
          this.finishedTaskIDs_.AddEntriesFrom(input, ReputationTaskInfoResponse._repeated_finishedTaskIDs_codec);
          continue;
        case 32 /*0x20*/:
        case 34:
          this.taskIDs_.AddEntriesFrom(input, ReputationTaskInfoResponse._repeated_taskIDs_codec);
          continue;
        case 40:
          this.BindReputationType = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.TaskReputationGain = input.ReadInt32();
          continue;
        case 56:
          this.MRReputationGain = input.ReadInt32();
          continue;
        case 66:
          this.reputationInfos_.AddEntriesFrom(input, ReputationTaskInfoResponse._repeated_reputationInfos_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

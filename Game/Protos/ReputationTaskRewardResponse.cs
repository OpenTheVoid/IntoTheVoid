// Decompiled with JetBrains decompiler
// Type: Protos.ReputationTaskRewardResponse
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

public sealed class ReputationTaskRewardResponse : 
  IMessage<ReputationTaskRewardResponse>,
  IMessage,
  IEquatable<ReputationTaskRewardResponse>,
  IDeepCloneable<ReputationTaskRewardResponse>
{
  private static readonly MessageParser<ReputationTaskRewardResponse> _parser = new MessageParser<ReputationTaskRewardResponse>((Func<ReputationTaskRewardResponse>) (() => new ReputationTaskRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TaskIDFieldNumber = 1;
  private int taskID_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int ReputationInfosFieldNumber = 3;
  private static readonly FieldCodec<ReputationInfo> _repeated_reputationInfos_codec = FieldCodec.ForMessage<ReputationInfo>(26U, ReputationInfo.Parser);
  private readonly RepeatedField<ReputationInfo> reputationInfos_ = new RepeatedField<ReputationInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<ReputationTaskRewardResponse> Parser
  {
    get => ReputationTaskRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReputationTaskRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReputationTaskRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReputationTaskRewardResponse(ReputationTaskRewardResponse other)
    : this()
  {
    this.taskID_ = other.taskID_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.reputationInfos_ = other.reputationInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReputationTaskRewardResponse Clone() => new ReputationTaskRewardResponse(this);

  [DebuggerNonUserCode]
  public int TaskID
  {
    get => this.taskID_;
    set => this.taskID_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ReputationInfo> ReputationInfos => this.reputationInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReputationTaskRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReputationTaskRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TaskID == other.TaskID && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.reputationInfos_.Equals(other.reputationInfos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.TaskID != 0)
      num ^= this.TaskID.GetHashCode();
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.reputationInfos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TaskID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.TaskID);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.reputationInfos_.WriteTo(output, ReputationTaskRewardResponse._repeated_reputationInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.TaskID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.TaskID);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.reputationInfos_.CalculateSize(ReputationTaskRewardResponse._repeated_reputationInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReputationTaskRewardResponse other)
  {
    if (other == null)
      return;
    if (other.TaskID != 0)
      this.TaskID = other.TaskID;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          this.TaskID = input.ReadInt32();
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 26:
          this.reputationInfos_.AddEntriesFrom(input, ReputationTaskRewardResponse._repeated_reputationInfos_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

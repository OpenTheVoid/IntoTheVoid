// Decompiled with JetBrains decompiler
// Type: Protos.ReputationTaskRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReputationTaskRewardRequest : 
  IMessage<ReputationTaskRewardRequest>,
  IMessage,
  IEquatable<ReputationTaskRewardRequest>,
  IDeepCloneable<ReputationTaskRewardRequest>
{
  private static readonly MessageParser<ReputationTaskRewardRequest> _parser = new MessageParser<ReputationTaskRewardRequest>((Func<ReputationTaskRewardRequest>) (() => new ReputationTaskRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TaskIDFieldNumber = 1;
  private int taskID_;

  [DebuggerNonUserCode]
  public static MessageParser<ReputationTaskRewardRequest> Parser
  {
    get => ReputationTaskRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReputationTaskRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReputationTaskRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public ReputationTaskRewardRequest(ReputationTaskRewardRequest other)
    : this()
  {
    this.taskID_ = other.taskID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReputationTaskRewardRequest Clone() => new ReputationTaskRewardRequest(this);

  [DebuggerNonUserCode]
  public int TaskID
  {
    get => this.taskID_;
    set => this.taskID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReputationTaskRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(ReputationTaskRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TaskID == other.TaskID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.TaskID != 0)
      hashCode ^= this.TaskID.GetHashCode();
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
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TaskID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TaskID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReputationTaskRewardRequest other)
  {
    if (other == null)
      return;
    if (other.TaskID != 0)
      this.TaskID = other.TaskID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.TaskID = input.ReadInt32();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.RechargeRewardPickRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RechargeRewardPickRequest : 
  IMessage<RechargeRewardPickRequest>,
  IMessage,
  IEquatable<RechargeRewardPickRequest>,
  IDeepCloneable<RechargeRewardPickRequest>
{
  private static readonly MessageParser<RechargeRewardPickRequest> _parser = new MessageParser<RechargeRewardPickRequest>((Func<RechargeRewardPickRequest>) (() => new RechargeRewardPickRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RewardIDFieldNumber = 1;
  private int rewardID_;

  [DebuggerNonUserCode]
  public static MessageParser<RechargeRewardPickRequest> Parser
  {
    get => RechargeRewardPickRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[19];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RechargeRewardPickRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RechargeRewardPickRequest()
  {
  }

  [DebuggerNonUserCode]
  public RechargeRewardPickRequest(RechargeRewardPickRequest other)
    : this()
  {
    this.rewardID_ = other.rewardID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RechargeRewardPickRequest Clone() => new RechargeRewardPickRequest(this);

  [DebuggerNonUserCode]
  public int RewardID
  {
    get => this.rewardID_;
    set => this.rewardID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RechargeRewardPickRequest);

  [DebuggerNonUserCode]
  public bool Equals(RechargeRewardPickRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardID == other.RewardID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RewardID != 0)
      hashCode ^= this.RewardID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RewardID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RewardID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RewardID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RechargeRewardPickRequest other)
  {
    if (other == null)
      return;
    if (other.RewardID != 0)
      this.RewardID = other.RewardID;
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
        this.RewardID = input.ReadInt32();
    }
  }
}

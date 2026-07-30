// Decompiled with JetBrains decompiler
// Type: Protos.BackRechargeRewardPickRequest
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

public sealed class BackRechargeRewardPickRequest : 
  IMessage<BackRechargeRewardPickRequest>,
  IMessage,
  IEquatable<BackRechargeRewardPickRequest>,
  IDeepCloneable<BackRechargeRewardPickRequest>
{
  private static readonly MessageParser<BackRechargeRewardPickRequest> _parser = new MessageParser<BackRechargeRewardPickRequest>((Func<BackRechargeRewardPickRequest>) (() => new BackRechargeRewardPickRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RewardIDFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_rewardID_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> rewardID_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<BackRechargeRewardPickRequest> Parser
  {
    get => BackRechargeRewardPickRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[14];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackRechargeRewardPickRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackRechargeRewardPickRequest()
  {
  }

  [DebuggerNonUserCode]
  public BackRechargeRewardPickRequest(BackRechargeRewardPickRequest other)
    : this()
  {
    this.rewardID_ = other.rewardID_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackRechargeRewardPickRequest Clone() => new BackRechargeRewardPickRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardID => this.rewardID_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackRechargeRewardPickRequest);

  [DebuggerNonUserCode]
  public bool Equals(BackRechargeRewardPickRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.rewardID_.Equals(other.rewardID_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.rewardID_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.rewardID_.WriteTo(output, BackRechargeRewardPickRequest._repeated_rewardID_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.rewardID_.CalculateSize(BackRechargeRewardPickRequest._repeated_rewardID_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackRechargeRewardPickRequest other)
  {
    if (other == null)
      return;
    this.rewardID_.Add((IEnumerable<int>) other.rewardID_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.rewardID_.AddEntriesFrom(input, BackRechargeRewardPickRequest._repeated_rewardID_codec);
    }
  }
}

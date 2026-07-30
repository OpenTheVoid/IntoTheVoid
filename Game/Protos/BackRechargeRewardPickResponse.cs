// Decompiled with JetBrains decompiler
// Type: Protos.BackRechargeRewardPickResponse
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

public sealed class BackRechargeRewardPickResponse : 
  IMessage<BackRechargeRewardPickResponse>,
  IMessage,
  IEquatable<BackRechargeRewardPickResponse>,
  IDeepCloneable<BackRechargeRewardPickResponse>
{
  private static readonly MessageParser<BackRechargeRewardPickResponse> _parser = new MessageParser<BackRechargeRewardPickResponse>((Func<BackRechargeRewardPickResponse>) (() => new BackRechargeRewardPickResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardIDFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_rewardID_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> rewardID_ = new RepeatedField<int>();
  public const int RechargeInfoFieldNumber = 2;
  private BackRechargeInfo rechargeInfo_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<BackRechargeRewardPickResponse> Parser
  {
    get => BackRechargeRewardPickResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[15];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackRechargeRewardPickResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackRechargeRewardPickResponse()
  {
  }

  [DebuggerNonUserCode]
  public BackRechargeRewardPickResponse(BackRechargeRewardPickResponse other)
    : this()
  {
    this.rewardID_ = other.rewardID_.Clone();
    this.rechargeInfo_ = other.rechargeInfo_ != null ? other.rechargeInfo_.Clone() : (BackRechargeInfo) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackRechargeRewardPickResponse Clone() => new BackRechargeRewardPickResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardID => this.rewardID_;

  [DebuggerNonUserCode]
  public BackRechargeInfo RechargeInfo
  {
    get => this.rechargeInfo_;
    set => this.rechargeInfo_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackRechargeRewardPickResponse);

  [DebuggerNonUserCode]
  public bool Equals(BackRechargeRewardPickResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.rewardID_.Equals(other.rewardID_) && object.Equals((object) this.RechargeInfo, (object) other.RechargeInfo) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.rewardID_.GetHashCode();
    if (this.rechargeInfo_ != null)
      hashCode ^= this.RechargeInfo.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.rewardID_.WriteTo(output, BackRechargeRewardPickResponse._repeated_rewardID_codec);
    if (this.rechargeInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.RechargeInfo);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.rewardID_.CalculateSize(BackRechargeRewardPickResponse._repeated_rewardID_codec);
    if (this.rechargeInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.RechargeInfo);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackRechargeRewardPickResponse other)
  {
    if (other == null)
      return;
    this.rewardID_.Add((IEnumerable<int>) other.rewardID_);
    if (other.rechargeInfo_ != null)
    {
      if (this.rechargeInfo_ == null)
        this.RechargeInfo = new BackRechargeInfo();
      this.RechargeInfo.MergeFrom(other.RechargeInfo);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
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
        case 10:
          this.rewardID_.AddEntriesFrom(input, BackRechargeRewardPickResponse._repeated_rewardID_codec);
          continue;
        case 18:
          if (this.rechargeInfo_ == null)
            this.RechargeInfo = new BackRechargeInfo();
          input.ReadMessage((IMessage) this.RechargeInfo);
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

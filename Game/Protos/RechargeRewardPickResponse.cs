// Decompiled with JetBrains decompiler
// Type: Protos.RechargeRewardPickResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RechargeRewardPickResponse : 
  IMessage<RechargeRewardPickResponse>,
  IMessage,
  IEquatable<RechargeRewardPickResponse>,
  IDeepCloneable<RechargeRewardPickResponse>
{
  private static readonly MessageParser<RechargeRewardPickResponse> _parser = new MessageParser<RechargeRewardPickResponse>((Func<RechargeRewardPickResponse>) (() => new RechargeRewardPickResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardIDFieldNumber = 1;
  private int rewardID_;
  public const int RechargeInfoFieldNumber = 2;
  private RechargeInfo rechargeInfo_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<RechargeRewardPickResponse> Parser
  {
    get => RechargeRewardPickResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[20];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RechargeRewardPickResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RechargeRewardPickResponse()
  {
  }

  [DebuggerNonUserCode]
  public RechargeRewardPickResponse(RechargeRewardPickResponse other)
    : this()
  {
    this.rewardID_ = other.rewardID_;
    this.rechargeInfo_ = other.rechargeInfo_ != null ? other.rechargeInfo_.Clone() : (RechargeInfo) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RechargeRewardPickResponse Clone() => new RechargeRewardPickResponse(this);

  [DebuggerNonUserCode]
  public int RewardID
  {
    get => this.rewardID_;
    set => this.rewardID_ = value;
  }

  [DebuggerNonUserCode]
  public RechargeInfo RechargeInfo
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
  public override bool Equals(object other) => this.Equals(other as RechargeRewardPickResponse);

  [DebuggerNonUserCode]
  public bool Equals(RechargeRewardPickResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardID == other.RewardID && object.Equals((object) this.RechargeInfo, (object) other.RechargeInfo) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RewardID != 0)
      hashCode ^= this.RewardID.GetHashCode();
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
    if (this.RewardID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RewardID);
    }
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
    int size = 0;
    if (this.RewardID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardID);
    if (this.rechargeInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.RechargeInfo);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RechargeRewardPickResponse other)
  {
    if (other == null)
      return;
    if (other.RewardID != 0)
      this.RewardID = other.RewardID;
    if (other.rechargeInfo_ != null)
    {
      if (this.rechargeInfo_ == null)
        this.RechargeInfo = new RechargeInfo();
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
          this.RewardID = input.ReadInt32();
          continue;
        case 18:
          if (this.rechargeInfo_ == null)
            this.RechargeInfo = new RechargeInfo();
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

// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildPointRewardResponse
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

public sealed class GetGuildPointRewardResponse : 
  IMessage<GetGuildPointRewardResponse>,
  IMessage,
  IEquatable<GetGuildPointRewardResponse>,
  IDeepCloneable<GetGuildPointRewardResponse>
{
  private static readonly MessageParser<GetGuildPointRewardResponse> _parser = new MessageParser<GetGuildPointRewardResponse>((Func<GetGuildPointRewardResponse>) (() => new GetGuildPointRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardIdFieldNumber = 1;
  private int rewardId_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int RewardedArrFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_rewardedArr_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> rewardedArr_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildPointRewardResponse> Parser
  {
    get => GetGuildPointRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[41];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildPointRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildPointRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildPointRewardResponse(GetGuildPointRewardResponse other)
    : this()
  {
    this.rewardId_ = other.rewardId_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.rewardedArr_ = other.rewardedArr_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildPointRewardResponse Clone() => new GetGuildPointRewardResponse(this);

  [DebuggerNonUserCode]
  public int RewardId
  {
    get => this.rewardId_;
    set => this.rewardId_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedArr => this.rewardedArr_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildPointRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildPointRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardId == other.RewardId && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.rewardedArr_.Equals(other.rewardedArr_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.RewardId != 0)
      num ^= this.RewardId.GetHashCode();
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.rewardedArr_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RewardId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RewardId);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.rewardedArr_.WriteTo(output, GetGuildPointRewardResponse._repeated_rewardedArr_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.RewardId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.RewardId);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.rewardedArr_.CalculateSize(GetGuildPointRewardResponse._repeated_rewardedArr_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildPointRewardResponse other)
  {
    if (other == null)
      return;
    if (other.RewardId != 0)
      this.RewardId = other.RewardId;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this.rewardedArr_.Add((IEnumerable<int>) other.rewardedArr_);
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
          this.RewardId = input.ReadInt32();
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 24:
        case 26:
          this.rewardedArr_.AddEntriesFrom(input, GetGuildPointRewardResponse._repeated_rewardedArr_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

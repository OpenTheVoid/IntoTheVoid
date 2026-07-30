// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildPointRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetGuildPointRewardRequest : 
  IMessage<GetGuildPointRewardRequest>,
  IMessage,
  IEquatable<GetGuildPointRewardRequest>,
  IDeepCloneable<GetGuildPointRewardRequest>
{
  private static readonly MessageParser<GetGuildPointRewardRequest> _parser = new MessageParser<GetGuildPointRewardRequest>((Func<GetGuildPointRewardRequest>) (() => new GetGuildPointRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RewardIdFieldNumber = 1;
  private int rewardId_;

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildPointRewardRequest> Parser
  {
    get => GetGuildPointRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[40];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildPointRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildPointRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildPointRewardRequest(GetGuildPointRewardRequest other)
    : this()
  {
    this.rewardId_ = other.rewardId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildPointRewardRequest Clone() => new GetGuildPointRewardRequest(this);

  [DebuggerNonUserCode]
  public int RewardId
  {
    get => this.rewardId_;
    set => this.rewardId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildPointRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildPointRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardId == other.RewardId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RewardId != 0)
      hashCode ^= this.RewardId.GetHashCode();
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
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RewardId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildPointRewardRequest other)
  {
    if (other == null)
      return;
    if (other.RewardId != 0)
      this.RewardId = other.RewardId;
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
        this.RewardId = input.ReadInt32();
    }
  }
}

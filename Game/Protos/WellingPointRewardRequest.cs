// Decompiled with JetBrains decompiler
// Type: Protos.WellingPointRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class WellingPointRewardRequest : 
  IMessage<WellingPointRewardRequest>,
  IMessage,
  IEquatable<WellingPointRewardRequest>,
  IDeepCloneable<WellingPointRewardRequest>
{
  private static readonly MessageParser<WellingPointRewardRequest> _parser = new MessageParser<WellingPointRewardRequest>((Func<WellingPointRewardRequest>) (() => new WellingPointRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RewardRankFieldNumber = 1;
  private int rewardRank_;

  [DebuggerNonUserCode]
  public static MessageParser<WellingPointRewardRequest> Parser
  {
    get => WellingPointRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[141];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WellingPointRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public WellingPointRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public WellingPointRewardRequest(WellingPointRewardRequest other)
    : this()
  {
    this.rewardRank_ = other.rewardRank_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WellingPointRewardRequest Clone() => new WellingPointRewardRequest(this);

  [DebuggerNonUserCode]
  public int RewardRank
  {
    get => this.rewardRank_;
    set => this.rewardRank_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WellingPointRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(WellingPointRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardRank == other.RewardRank && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RewardRank != 0)
      hashCode ^= this.RewardRank.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RewardRank != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RewardRank);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RewardRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardRank);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WellingPointRewardRequest other)
  {
    if (other == null)
      return;
    if (other.RewardRank != 0)
      this.RewardRank = other.RewardRank;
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
        this.RewardRank = input.ReadInt32();
    }
  }
}

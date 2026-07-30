// Decompiled with JetBrains decompiler
// Type: Protos.SevenDaysCheckRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SevenDaysCheckRewardRequest : 
  IMessage<SevenDaysCheckRewardRequest>,
  IMessage,
  IEquatable<SevenDaysCheckRewardRequest>,
  IDeepCloneable<SevenDaysCheckRewardRequest>
{
  private static readonly MessageParser<SevenDaysCheckRewardRequest> _parser = new MessageParser<SevenDaysCheckRewardRequest>((Func<SevenDaysCheckRewardRequest>) (() => new SevenDaysCheckRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RewardDayFieldNumber = 1;
  private int rewardDay_;

  [DebuggerNonUserCode]
  public static MessageParser<SevenDaysCheckRewardRequest> Parser
  {
    get => SevenDaysCheckRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SevenDaysCheckRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SevenDaysCheckRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public SevenDaysCheckRewardRequest(SevenDaysCheckRewardRequest other)
    : this()
  {
    this.rewardDay_ = other.rewardDay_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SevenDaysCheckRewardRequest Clone() => new SevenDaysCheckRewardRequest(this);

  [DebuggerNonUserCode]
  public int RewardDay
  {
    get => this.rewardDay_;
    set => this.rewardDay_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SevenDaysCheckRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(SevenDaysCheckRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardDay == other.RewardDay && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RewardDay != 0)
      hashCode ^= this.RewardDay.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RewardDay != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RewardDay);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RewardDay != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardDay);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SevenDaysCheckRewardRequest other)
  {
    if (other == null)
      return;
    if (other.RewardDay != 0)
      this.RewardDay = other.RewardDay;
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
        this.RewardDay = input.ReadInt32();
    }
  }
}

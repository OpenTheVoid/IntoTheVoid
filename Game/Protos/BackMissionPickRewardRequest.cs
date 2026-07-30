// Decompiled with JetBrains decompiler
// Type: Protos.BackMissionPickRewardRequest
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

public sealed class BackMissionPickRewardRequest : 
  IMessage<BackMissionPickRewardRequest>,
  IMessage,
  IEquatable<BackMissionPickRewardRequest>,
  IDeepCloneable<BackMissionPickRewardRequest>
{
  private static readonly MessageParser<BackMissionPickRewardRequest> _parser = new MessageParser<BackMissionPickRewardRequest>((Func<BackMissionPickRewardRequest>) (() => new BackMissionPickRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RewardIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_rewardIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> rewardIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<BackMissionPickRewardRequest> Parser
  {
    get => BackMissionPickRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackMissionPickRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackMissionPickRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public BackMissionPickRewardRequest(BackMissionPickRewardRequest other)
    : this()
  {
    this.rewardIDs_ = other.rewardIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackMissionPickRewardRequest Clone() => new BackMissionPickRewardRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardIDs => this.rewardIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackMissionPickRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(BackMissionPickRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.rewardIDs_.Equals(other.rewardIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.rewardIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.rewardIDs_.WriteTo(output, BackMissionPickRewardRequest._repeated_rewardIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.rewardIDs_.CalculateSize(BackMissionPickRewardRequest._repeated_rewardIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackMissionPickRewardRequest other)
  {
    if (other == null)
      return;
    this.rewardIDs_.Add((IEnumerable<int>) other.rewardIDs_);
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
        this.rewardIDs_.AddEntriesFrom(input, BackMissionPickRewardRequest._repeated_rewardIDs_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.BackMissionPickRewardResponse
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

public sealed class BackMissionPickRewardResponse : 
  IMessage<BackMissionPickRewardResponse>,
  IMessage,
  IEquatable<BackMissionPickRewardResponse>,
  IDeepCloneable<BackMissionPickRewardResponse>
{
  private static readonly MessageParser<BackMissionPickRewardResponse> _parser = new MessageParser<BackMissionPickRewardResponse>((Func<BackMissionPickRewardResponse>) (() => new BackMissionPickRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_rewardIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> rewardIDs_ = new RepeatedField<int>();
  public const int ItemsFieldNumber = 2;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<BackMissionPickRewardResponse> Parser
  {
    get => BackMissionPickRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackMissionPickRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackMissionPickRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public BackMissionPickRewardResponse(BackMissionPickRewardResponse other)
    : this()
  {
    this.rewardIDs_ = other.rewardIDs_.Clone();
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackMissionPickRewardResponse Clone() => new BackMissionPickRewardResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardIDs => this.rewardIDs_;

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackMissionPickRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(BackMissionPickRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.rewardIDs_.Equals(other.rewardIDs_) && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.rewardIDs_.GetHashCode();
    if (this.items_ != null)
      hashCode ^= this.Items.GetHashCode();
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
    this.rewardIDs_.WriteTo(output, BackMissionPickRewardResponse._repeated_rewardIDs_codec);
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Items);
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
    int size = 0 + this.rewardIDs_.CalculateSize(BackMissionPickRewardResponse._repeated_rewardIDs_codec);
    if (this.items_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackMissionPickRewardResponse other)
  {
    if (other == null)
      return;
    this.rewardIDs_.Add((IEnumerable<int>) other.rewardIDs_);
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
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
          this.rewardIDs_.AddEntriesFrom(input, BackMissionPickRewardResponse._repeated_rewardIDs_codec);
          continue;
        case 18:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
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

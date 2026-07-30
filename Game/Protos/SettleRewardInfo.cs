// Decompiled with JetBrains decompiler
// Type: Protos.SettleRewardInfo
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

public sealed class SettleRewardInfo : 
  IMessage<SettleRewardInfo>,
  IMessage,
  IEquatable<SettleRewardInfo>,
  IDeepCloneable<SettleRewardInfo>
{
  private static readonly MessageParser<SettleRewardInfo> _parser = new MessageParser<SettleRewardInfo>((Func<SettleRewardInfo>) (() => new SettleRewardInfo()));
  private UnknownFieldSet _unknownFields;
  public const int RewardTypeFieldNumber = 1;
  private int rewardType_;
  public const int BackPackItemsFieldNumber = 2;
  private static readonly FieldCodec<BackPackItem> _repeated_backPackItems_codec = FieldCodec.ForMessage<BackPackItem>(18U, BackPackItem.Parser);
  private readonly RepeatedField<BackPackItem> backPackItems_ = new RepeatedField<BackPackItem>();

  [DebuggerNonUserCode]
  public static MessageParser<SettleRewardInfo> Parser => SettleRewardInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[52];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SettleRewardInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SettleRewardInfo()
  {
  }

  [DebuggerNonUserCode]
  public SettleRewardInfo(SettleRewardInfo other)
    : this()
  {
    this.rewardType_ = other.rewardType_;
    this.backPackItems_ = other.backPackItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SettleRewardInfo Clone() => new SettleRewardInfo(this);

  [DebuggerNonUserCode]
  public int RewardType
  {
    get => this.rewardType_;
    set => this.rewardType_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BackPackItem> BackPackItems => this.backPackItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SettleRewardInfo);

  [DebuggerNonUserCode]
  public bool Equals(SettleRewardInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardType == other.RewardType && this.backPackItems_.Equals(other.backPackItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.RewardType != 0)
      num ^= this.RewardType.GetHashCode();
    int hashCode = num ^ this.backPackItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RewardType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RewardType);
    }
    this.backPackItems_.WriteTo(output, SettleRewardInfo._repeated_backPackItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.RewardType != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.RewardType);
    int size = num + this.backPackItems_.CalculateSize(SettleRewardInfo._repeated_backPackItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SettleRewardInfo other)
  {
    if (other == null)
      return;
    if (other.RewardType != 0)
      this.RewardType = other.RewardType;
    this.backPackItems_.Add((IEnumerable<BackPackItem>) other.backPackItems_);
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
          this.RewardType = input.ReadInt32();
          continue;
        case 18:
          this.backPackItems_.AddEntriesFrom(input, SettleRewardInfo._repeated_backPackItems_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

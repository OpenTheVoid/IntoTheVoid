// Decompiled with JetBrains decompiler
// Type: Protos.GrowthRebateInfo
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

public sealed class GrowthRebateInfo : 
  IMessage<GrowthRebateInfo>,
  IMessage,
  IEquatable<GrowthRebateInfo>,
  IDeepCloneable<GrowthRebateInfo>
{
  private static readonly MessageParser<GrowthRebateInfo> _parser = new MessageParser<GrowthRebateInfo>((Func<GrowthRebateInfo>) (() => new GrowthRebateInfo()));
  private UnknownFieldSet _unknownFields;
  public const int IsActiveFieldNumber = 1;
  private bool isActive_;
  public const int ClaimedLevelRewardFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_claimedLevelReward_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> claimedLevelReward_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<GrowthRebateInfo> Parser => GrowthRebateInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GrowthRebateInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public GrowthRebateInfo()
  {
  }

  [DebuggerNonUserCode]
  public GrowthRebateInfo(GrowthRebateInfo other)
    : this()
  {
    this.isActive_ = other.isActive_;
    this.claimedLevelReward_ = other.claimedLevelReward_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GrowthRebateInfo Clone() => new GrowthRebateInfo(this);

  [DebuggerNonUserCode]
  public bool IsActive
  {
    get => this.isActive_;
    set => this.isActive_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> ClaimedLevelReward => this.claimedLevelReward_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GrowthRebateInfo);

  [DebuggerNonUserCode]
  public bool Equals(GrowthRebateInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.IsActive == other.IsActive && this.claimedLevelReward_.Equals(other.claimedLevelReward_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.IsActive)
      num ^= this.IsActive.GetHashCode();
    int hashCode = num ^ this.claimedLevelReward_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.IsActive)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.IsActive);
    }
    this.claimedLevelReward_.WriteTo(output, GrowthRebateInfo._repeated_claimedLevelReward_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.IsActive)
      num += 2;
    int size = num + this.claimedLevelReward_.CalculateSize(GrowthRebateInfo._repeated_claimedLevelReward_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GrowthRebateInfo other)
  {
    if (other == null)
      return;
    if (other.IsActive)
      this.IsActive = other.IsActive;
    this.claimedLevelReward_.Add((IEnumerable<int>) other.claimedLevelReward_);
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
          this.IsActive = input.ReadBool();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.claimedLevelReward_.AddEntriesFrom(input, GrowthRebateInfo._repeated_claimedLevelReward_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

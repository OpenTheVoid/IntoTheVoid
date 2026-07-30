// Decompiled with JetBrains decompiler
// Type: Protos.PlayerRechargeInfo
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

public sealed class PlayerRechargeInfo : 
  IMessage<PlayerRechargeInfo>,
  IMessage,
  IEquatable<PlayerRechargeInfo>,
  IDeepCloneable<PlayerRechargeInfo>
{
  private static readonly MessageParser<PlayerRechargeInfo> _parser = new MessageParser<PlayerRechargeInfo>((Func<PlayerRechargeInfo>) (() => new PlayerRechargeInfo()));
  private UnknownFieldSet _unknownFields;
  public const int LevelFieldNumber = 1;
  private int level_;
  public const int ExpFieldNumber = 2;
  private int exp_;
  public const int ClaimedLevelRewardFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_claimedLevelReward_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> claimedLevelReward_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<PlayerRechargeInfo> Parser => PlayerRechargeInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlayerRechargeInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlayerRechargeInfo()
  {
  }

  [DebuggerNonUserCode]
  public PlayerRechargeInfo(PlayerRechargeInfo other)
    : this()
  {
    this.level_ = other.level_;
    this.exp_ = other.exp_;
    this.claimedLevelReward_ = other.claimedLevelReward_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlayerRechargeInfo Clone() => new PlayerRechargeInfo(this);

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public int Exp
  {
    get => this.exp_;
    set => this.exp_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> ClaimedLevelReward => this.claimedLevelReward_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlayerRechargeInfo);

  [DebuggerNonUserCode]
  public bool Equals(PlayerRechargeInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Level == other.Level && this.Exp == other.Exp && this.claimedLevelReward_.Equals(other.claimedLevelReward_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.Level != 0)
    {
      int num3 = num1;
      num2 = this.Level;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.Exp != 0)
    {
      int num4 = num1;
      num2 = this.Exp;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.claimedLevelReward_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Level);
    }
    if (this.Exp != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Exp);
    }
    this.claimedLevelReward_.WriteTo(output, PlayerRechargeInfo._repeated_claimedLevelReward_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Level != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.Exp != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Exp);
    int size = num + this.claimedLevelReward_.CalculateSize(PlayerRechargeInfo._repeated_claimedLevelReward_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlayerRechargeInfo other)
  {
    if (other == null)
      return;
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.Exp != 0)
      this.Exp = other.Exp;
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
          this.Level = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Exp = input.ReadInt32();
          continue;
        case 24:
        case 26:
          this.claimedLevelReward_.AddEntriesFrom(input, PlayerRechargeInfo._repeated_claimedLevelReward_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

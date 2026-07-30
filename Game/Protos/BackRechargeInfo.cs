// Decompiled with JetBrains decompiler
// Type: Protos.BackRechargeInfo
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

public sealed class BackRechargeInfo : 
  IMessage<BackRechargeInfo>,
  IMessage,
  IEquatable<BackRechargeInfo>,
  IDeepCloneable<BackRechargeInfo>
{
  private static readonly MessageParser<BackRechargeInfo> _parser = new MessageParser<BackRechargeInfo>((Func<BackRechargeInfo>) (() => new BackRechargeInfo()));
  private UnknownFieldSet _unknownFields;
  public const int RealProgressFieldNumber = 1;
  private int realProgress_;
  public const int MaxProgressFieldNumber = 2;
  private int maxProgress_;
  public const int PickedRewardFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_pickedReward_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> pickedReward_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<BackRechargeInfo> Parser => BackRechargeInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackRechargeInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackRechargeInfo()
  {
  }

  [DebuggerNonUserCode]
  public BackRechargeInfo(BackRechargeInfo other)
    : this()
  {
    this.realProgress_ = other.realProgress_;
    this.maxProgress_ = other.maxProgress_;
    this.pickedReward_ = other.pickedReward_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackRechargeInfo Clone() => new BackRechargeInfo(this);

  [DebuggerNonUserCode]
  public int RealProgress
  {
    get => this.realProgress_;
    set => this.realProgress_ = value;
  }

  [DebuggerNonUserCode]
  public int MaxProgress
  {
    get => this.maxProgress_;
    set => this.maxProgress_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> PickedReward => this.pickedReward_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackRechargeInfo);

  [DebuggerNonUserCode]
  public bool Equals(BackRechargeInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RealProgress == other.RealProgress && this.MaxProgress == other.MaxProgress && this.pickedReward_.Equals(other.pickedReward_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.RealProgress != 0)
    {
      int num3 = num1;
      num2 = this.RealProgress;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.MaxProgress != 0)
    {
      int num4 = num1;
      num2 = this.MaxProgress;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.pickedReward_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RealProgress != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RealProgress);
    }
    if (this.MaxProgress != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.MaxProgress);
    }
    this.pickedReward_.WriteTo(output, BackRechargeInfo._repeated_pickedReward_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.RealProgress != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.RealProgress);
    if (this.MaxProgress != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.MaxProgress);
    int size = num + this.pickedReward_.CalculateSize(BackRechargeInfo._repeated_pickedReward_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackRechargeInfo other)
  {
    if (other == null)
      return;
    if (other.RealProgress != 0)
      this.RealProgress = other.RealProgress;
    if (other.MaxProgress != 0)
      this.MaxProgress = other.MaxProgress;
    this.pickedReward_.Add((IEnumerable<int>) other.pickedReward_);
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
          this.RealProgress = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.MaxProgress = input.ReadInt32();
          continue;
        case 24:
        case 26:
          this.pickedReward_.AddEntriesFrom(input, BackRechargeInfo._repeated_pickedReward_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

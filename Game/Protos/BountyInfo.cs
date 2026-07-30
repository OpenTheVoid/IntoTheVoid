// Decompiled with JetBrains decompiler
// Type: Protos.BountyInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BountyInfo : 
  IMessage<BountyInfo>,
  IMessage,
  IEquatable<BountyInfo>,
  IDeepCloneable<BountyInfo>
{
  private static readonly MessageParser<BountyInfo> _parser = new MessageParser<BountyInfo>((Func<BountyInfo>) (() => new BountyInfo()));
  private UnknownFieldSet _unknownFields;
  public const int BountyIDFieldNumber = 1;
  private int bountyID_;
  public const int ProgressFieldNumber = 2;
  private int progress_;
  public const int PickRewardFieldNumber = 3;
  private bool pickReward_;

  [DebuggerNonUserCode]
  public static MessageParser<BountyInfo> Parser => BountyInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[68];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BountyInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public BountyInfo()
  {
  }

  [DebuggerNonUserCode]
  public BountyInfo(BountyInfo other)
    : this()
  {
    this.bountyID_ = other.bountyID_;
    this.progress_ = other.progress_;
    this.pickReward_ = other.pickReward_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BountyInfo Clone() => new BountyInfo(this);

  [DebuggerNonUserCode]
  public int BountyID
  {
    get => this.bountyID_;
    set => this.bountyID_ = value;
  }

  [DebuggerNonUserCode]
  public int Progress
  {
    get => this.progress_;
    set => this.progress_ = value;
  }

  [DebuggerNonUserCode]
  public bool PickReward
  {
    get => this.pickReward_;
    set => this.pickReward_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BountyInfo);

  [DebuggerNonUserCode]
  public bool Equals(BountyInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.BountyID == other.BountyID && this.Progress == other.Progress && this.PickReward == other.PickReward && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.BountyID != 0)
    {
      int num2 = hashCode1;
      num1 = this.BountyID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Progress != 0)
    {
      int num3 = hashCode1;
      num1 = this.Progress;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.PickReward)
      hashCode1 ^= this.PickReward.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.BountyID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.BountyID);
    }
    if (this.Progress != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Progress);
    }
    if (this.PickReward)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.PickReward);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.BountyID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BountyID);
    if (this.Progress != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Progress);
    if (this.PickReward)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BountyInfo other)
  {
    if (other == null)
      return;
    if (other.BountyID != 0)
      this.BountyID = other.BountyID;
    if (other.Progress != 0)
      this.Progress = other.Progress;
    if (other.PickReward)
      this.PickReward = other.PickReward;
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
          this.BountyID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Progress = input.ReadInt32();
          continue;
        case 24:
          this.PickReward = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

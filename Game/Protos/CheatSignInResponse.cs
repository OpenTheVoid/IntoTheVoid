// Decompiled with JetBrains decompiler
// Type: Protos.CheatSignInResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatSignInResponse : 
  IMessage<CheatSignInResponse>,
  IMessage,
  IEquatable<CheatSignInResponse>,
  IDeepCloneable<CheatSignInResponse>
{
  private static readonly MessageParser<CheatSignInResponse> _parser = new MessageParser<CheatSignInResponse>((Func<CheatSignInResponse>) (() => new CheatSignInResponse()));
  private UnknownFieldSet _unknownFields;
  public const int NormalSumFieldNumber = 1;
  private int normalSum_;
  public const int RareSumFieldNumber = 2;
  private int rareSum_;
  public const int RewardItemsFieldNumber = 3;
  private ItemList rewardItems_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;
  public const int OptionalBoxPoolIDFieldNumber = 5;
  private int optionalBoxPoolID_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatSignInResponse> Parser => CheatSignInResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[19];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatSignInResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatSignInResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatSignInResponse(CheatSignInResponse other)
    : this()
  {
    this.normalSum_ = other.normalSum_;
    this.rareSum_ = other.rareSum_;
    this.rewardItems_ = other.rewardItems_ != null ? other.rewardItems_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.optionalBoxPoolID_ = other.optionalBoxPoolID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatSignInResponse Clone() => new CheatSignInResponse(this);

  [DebuggerNonUserCode]
  public int NormalSum
  {
    get => this.normalSum_;
    set => this.normalSum_ = value;
  }

  [DebuggerNonUserCode]
  public int RareSum
  {
    get => this.rareSum_;
    set => this.rareSum_ = value;
  }

  [DebuggerNonUserCode]
  public ItemList RewardItems
  {
    get => this.rewardItems_;
    set => this.rewardItems_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int OptionalBoxPoolID
  {
    get => this.optionalBoxPoolID_;
    set => this.optionalBoxPoolID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatSignInResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatSignInResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NormalSum == other.NormalSum && this.RareSum == other.RareSum && object.Equals((object) this.RewardItems, (object) other.RewardItems) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.OptionalBoxPoolID == other.OptionalBoxPoolID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NormalSum != 0)
    {
      int num2 = hashCode1;
      num1 = this.NormalSum;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.RareSum != 0)
    {
      int num3 = hashCode1;
      num1 = this.RareSum;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.rewardItems_ != null)
      hashCode1 ^= this.RewardItems.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this.OptionalBoxPoolID != 0)
    {
      int num4 = hashCode1;
      num1 = this.OptionalBoxPoolID;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NormalSum != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NormalSum);
    }
    if (this.RareSum != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RareSum);
    }
    if (this.rewardItems_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.RewardItems);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.OptionalBoxPoolID != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.OptionalBoxPoolID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NormalSum != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NormalSum);
    if (this.RareSum != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RareSum);
    if (this.rewardItems_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.RewardItems);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.OptionalBoxPoolID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.OptionalBoxPoolID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatSignInResponse other)
  {
    if (other == null)
      return;
    if (other.NormalSum != 0)
      this.NormalSum = other.NormalSum;
    if (other.RareSum != 0)
      this.RareSum = other.RareSum;
    if (other.rewardItems_ != null)
    {
      if (this.rewardItems_ == null)
        this.RewardItems = new ItemList();
      this.RewardItems.MergeFrom(other.RewardItems);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.OptionalBoxPoolID != 0)
      this.OptionalBoxPoolID = other.OptionalBoxPoolID;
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
          this.NormalSum = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RareSum = input.ReadInt32();
          continue;
        case 26:
          if (this.rewardItems_ == null)
            this.RewardItems = new ItemList();
          input.ReadMessage((IMessage) this.RewardItems);
          continue;
        case 34:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 40:
          this.OptionalBoxPoolID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

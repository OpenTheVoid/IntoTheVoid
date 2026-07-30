// Decompiled with JetBrains decompiler
// Type: Protos.NpcExchangeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class NpcExchangeResponse : 
  IMessage<NpcExchangeResponse>,
  IMessage,
  IEquatable<NpcExchangeResponse>,
  IDeepCloneable<NpcExchangeResponse>
{
  private static readonly MessageParser<NpcExchangeResponse> _parser = new MessageParser<NpcExchangeResponse>((Func<NpcExchangeResponse>) (() => new NpcExchangeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int NpcExchangeIDFieldNumber = 1;
  private int npcExchangeID_;
  public const int RewardedRankFieldNumber = 2;
  private int rewardedRank_;
  public const int SubmittedNumberFieldNumber = 3;
  private int submittedNumber_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<NpcExchangeResponse> Parser => NpcExchangeResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[156];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NpcExchangeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public NpcExchangeResponse()
  {
  }

  [DebuggerNonUserCode]
  public NpcExchangeResponse(NpcExchangeResponse other)
    : this()
  {
    this.npcExchangeID_ = other.npcExchangeID_;
    this.rewardedRank_ = other.rewardedRank_;
    this.submittedNumber_ = other.submittedNumber_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NpcExchangeResponse Clone() => new NpcExchangeResponse(this);

  [DebuggerNonUserCode]
  public int NpcExchangeID
  {
    get => this.npcExchangeID_;
    set => this.npcExchangeID_ = value;
  }

  [DebuggerNonUserCode]
  public int RewardedRank
  {
    get => this.rewardedRank_;
    set => this.rewardedRank_ = value;
  }

  [DebuggerNonUserCode]
  public int SubmittedNumber
  {
    get => this.submittedNumber_;
    set => this.submittedNumber_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NpcExchangeResponse);

  [DebuggerNonUserCode]
  public bool Equals(NpcExchangeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NpcExchangeID == other.NpcExchangeID && this.RewardedRank == other.RewardedRank && this.SubmittedNumber == other.SubmittedNumber && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NpcExchangeID != 0)
    {
      int num2 = hashCode1;
      num1 = this.NpcExchangeID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.RewardedRank != 0)
    {
      int num3 = hashCode1;
      num1 = this.RewardedRank;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.SubmittedNumber != 0)
    {
      int num4 = hashCode1;
      num1 = this.SubmittedNumber;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NpcExchangeID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NpcExchangeID);
    }
    if (this.RewardedRank != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RewardedRank);
    }
    if (this.SubmittedNumber != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.SubmittedNumber);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NpcExchangeID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NpcExchangeID);
    if (this.RewardedRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardedRank);
    if (this.SubmittedNumber != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SubmittedNumber);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NpcExchangeResponse other)
  {
    if (other == null)
      return;
    if (other.NpcExchangeID != 0)
      this.NpcExchangeID = other.NpcExchangeID;
    if (other.RewardedRank != 0)
      this.RewardedRank = other.RewardedRank;
    if (other.SubmittedNumber != 0)
      this.SubmittedNumber = other.SubmittedNumber;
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
          this.NpcExchangeID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RewardedRank = input.ReadInt32();
          continue;
        case 24:
          this.SubmittedNumber = input.ReadInt32();
          continue;
        case 34:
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

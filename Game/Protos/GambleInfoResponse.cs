// Decompiled with JetBrains decompiler
// Type: Protos.GambleInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GambleInfoResponse : 
  IMessage<GambleInfoResponse>,
  IMessage,
  IEquatable<GambleInfoResponse>,
  IDeepCloneable<GambleInfoResponse>
{
  private static readonly MessageParser<GambleInfoResponse> _parser = new MessageParser<GambleInfoResponse>((Func<GambleInfoResponse>) (() => new GambleInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardPoolIDFieldNumber = 1;
  private int rewardPoolID_;
  public const int RefreshTimestampFieldNumber = 2;
  private long refreshTimestamp_;
  public const int LastRefreshTimestampFieldNumber = 3;
  private long lastRefreshTimestamp_;
  public const int PlayedTimesFieldNumber = 4;
  private int playedTimes_;

  [DebuggerNonUserCode]
  public static MessageParser<GambleInfoResponse> Parser => GambleInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GambleReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GambleInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GambleInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public GambleInfoResponse(GambleInfoResponse other)
    : this()
  {
    this.rewardPoolID_ = other.rewardPoolID_;
    this.refreshTimestamp_ = other.refreshTimestamp_;
    this.lastRefreshTimestamp_ = other.lastRefreshTimestamp_;
    this.playedTimes_ = other.playedTimes_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GambleInfoResponse Clone() => new GambleInfoResponse(this);

  [DebuggerNonUserCode]
  public int RewardPoolID
  {
    get => this.rewardPoolID_;
    set => this.rewardPoolID_ = value;
  }

  [DebuggerNonUserCode]
  public long RefreshTimestamp
  {
    get => this.refreshTimestamp_;
    set => this.refreshTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public long LastRefreshTimestamp
  {
    get => this.lastRefreshTimestamp_;
    set => this.lastRefreshTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public int PlayedTimes
  {
    get => this.playedTimes_;
    set => this.playedTimes_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GambleInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(GambleInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardPoolID == other.RewardPoolID && this.RefreshTimestamp == other.RefreshTimestamp && this.LastRefreshTimestamp == other.LastRefreshTimestamp && this.PlayedTimes == other.PlayedTimes && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.RewardPoolID != 0)
    {
      int num2 = hashCode1;
      num1 = this.RewardPoolID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    long refreshTimestamp;
    if (this.RefreshTimestamp != 0L)
    {
      int num3 = hashCode1;
      refreshTimestamp = this.RefreshTimestamp;
      int hashCode3 = refreshTimestamp.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.LastRefreshTimestamp != 0L)
    {
      int num4 = hashCode1;
      refreshTimestamp = this.LastRefreshTimestamp;
      int hashCode4 = refreshTimestamp.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.PlayedTimes != 0)
    {
      int num5 = hashCode1;
      num1 = this.PlayedTimes;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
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
    if (this.RewardPoolID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RewardPoolID);
    }
    if (this.RefreshTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.RefreshTimestamp);
    }
    if (this.LastRefreshTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.LastRefreshTimestamp);
    }
    if (this.PlayedTimes != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.PlayedTimes);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RewardPoolID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardPoolID);
    if (this.RefreshTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTimestamp);
    if (this.LastRefreshTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.LastRefreshTimestamp);
    if (this.PlayedTimes != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PlayedTimes);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GambleInfoResponse other)
  {
    if (other == null)
      return;
    if (other.RewardPoolID != 0)
      this.RewardPoolID = other.RewardPoolID;
    if (other.RefreshTimestamp != 0L)
      this.RefreshTimestamp = other.RefreshTimestamp;
    if (other.LastRefreshTimestamp != 0L)
      this.LastRefreshTimestamp = other.LastRefreshTimestamp;
    if (other.PlayedTimes != 0)
      this.PlayedTimes = other.PlayedTimes;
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
          this.RewardPoolID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RefreshTimestamp = input.ReadInt64();
          continue;
        case 24:
          this.LastRefreshTimestamp = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
          this.PlayedTimes = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

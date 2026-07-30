// Decompiled with JetBrains decompiler
// Type: Protos.WellingInfoResponse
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

public sealed class WellingInfoResponse : 
  IMessage<WellingInfoResponse>,
  IMessage,
  IEquatable<WellingInfoResponse>,
  IDeepCloneable<WellingInfoResponse>
{
  private static readonly MessageParser<WellingInfoResponse> _parser = new MessageParser<WellingInfoResponse>((Func<WellingInfoResponse>) (() => new WellingInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PointsFieldNumber = 1;
  private int points_;
  public const int RewardedRanksFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_rewardedRanks_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> rewardedRanks_ = new RepeatedField<int>();
  public const int RefreshTimestampFieldNumber = 3;
  private long refreshTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<WellingInfoResponse> Parser => WellingInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[140];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WellingInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public WellingInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public WellingInfoResponse(WellingInfoResponse other)
    : this()
  {
    this.points_ = other.points_;
    this.rewardedRanks_ = other.rewardedRanks_.Clone();
    this.refreshTimestamp_ = other.refreshTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WellingInfoResponse Clone() => new WellingInfoResponse(this);

  [DebuggerNonUserCode]
  public int Points
  {
    get => this.points_;
    set => this.points_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedRanks => this.rewardedRanks_;

  [DebuggerNonUserCode]
  public long RefreshTimestamp
  {
    get => this.refreshTimestamp_;
    set => this.refreshTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WellingInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(WellingInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Points == other.Points && this.rewardedRanks_.Equals(other.rewardedRanks_) && this.RefreshTimestamp == other.RefreshTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Points != 0)
      num ^= this.Points.GetHashCode();
    int hashCode = num ^ this.rewardedRanks_.GetHashCode();
    if (this.RefreshTimestamp != 0L)
      hashCode ^= this.RefreshTimestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Points != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Points);
    }
    this.rewardedRanks_.WriteTo(output, WellingInfoResponse._repeated_rewardedRanks_codec);
    if (this.RefreshTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.RefreshTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Points != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Points);
    int size = num + this.rewardedRanks_.CalculateSize(WellingInfoResponse._repeated_rewardedRanks_codec);
    if (this.RefreshTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WellingInfoResponse other)
  {
    if (other == null)
      return;
    if (other.Points != 0)
      this.Points = other.Points;
    this.rewardedRanks_.Add((IEnumerable<int>) other.rewardedRanks_);
    if (other.RefreshTimestamp != 0L)
      this.RefreshTimestamp = other.RefreshTimestamp;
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
          this.Points = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.rewardedRanks_.AddEntriesFrom(input, WellingInfoResponse._repeated_rewardedRanks_codec);
          continue;
        case 24:
          this.RefreshTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

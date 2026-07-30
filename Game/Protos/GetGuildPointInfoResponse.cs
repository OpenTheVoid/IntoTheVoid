// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildPointInfoResponse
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

public sealed class GetGuildPointInfoResponse : 
  IMessage<GetGuildPointInfoResponse>,
  IMessage,
  IEquatable<GetGuildPointInfoResponse>,
  IDeepCloneable<GetGuildPointInfoResponse>
{
  private static readonly MessageParser<GetGuildPointInfoResponse> _parser = new MessageParser<GetGuildPointInfoResponse>((Func<GetGuildPointInfoResponse>) (() => new GetGuildPointInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int GuildPointFieldNumber = 1;
  private int guildPoint_;
  public const int SelfPointFieldNumber = 2;
  private int selfPoint_;
  public const int RefreshPointTimeFieldNumber = 3;
  private long refreshPointTime_;
  public const int RefreshQuestTimeFieldNumber = 4;
  private long refreshQuestTime_;
  public const int RewardedArrFieldNumber = 5;
  private static readonly FieldCodec<int> _repeated_rewardedArr_codec = FieldCodec.ForInt32(42U);
  private readonly RepeatedField<int> rewardedArr_ = new RepeatedField<int>();
  public const int QuestArrFieldNumber = 6;
  private static readonly FieldCodec<GuildQuestData> _repeated_questArr_codec = FieldCodec.ForMessage<GuildQuestData>(50U, GuildQuestData.Parser);
  private readonly RepeatedField<GuildQuestData> questArr_ = new RepeatedField<GuildQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildPointInfoResponse> Parser
  {
    get => GetGuildPointInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[39];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildPointInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildPointInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildPointInfoResponse(GetGuildPointInfoResponse other)
    : this()
  {
    this.guildPoint_ = other.guildPoint_;
    this.selfPoint_ = other.selfPoint_;
    this.refreshPointTime_ = other.refreshPointTime_;
    this.refreshQuestTime_ = other.refreshQuestTime_;
    this.rewardedArr_ = other.rewardedArr_.Clone();
    this.questArr_ = other.questArr_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildPointInfoResponse Clone() => new GetGuildPointInfoResponse(this);

  [DebuggerNonUserCode]
  public int GuildPoint
  {
    get => this.guildPoint_;
    set => this.guildPoint_ = value;
  }

  [DebuggerNonUserCode]
  public int SelfPoint
  {
    get => this.selfPoint_;
    set => this.selfPoint_ = value;
  }

  [DebuggerNonUserCode]
  public long RefreshPointTime
  {
    get => this.refreshPointTime_;
    set => this.refreshPointTime_ = value;
  }

  [DebuggerNonUserCode]
  public long RefreshQuestTime
  {
    get => this.refreshQuestTime_;
    set => this.refreshQuestTime_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedArr => this.rewardedArr_;

  [DebuggerNonUserCode]
  public RepeatedField<GuildQuestData> QuestArr => this.questArr_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildPointInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildPointInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.GuildPoint == other.GuildPoint && this.SelfPoint == other.SelfPoint && this.RefreshPointTime == other.RefreshPointTime && this.RefreshQuestTime == other.RefreshQuestTime && this.rewardedArr_.Equals(other.rewardedArr_) && this.questArr_.Equals(other.questArr_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.GuildPoint != 0)
    {
      int num3 = num1;
      num2 = this.GuildPoint;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.SelfPoint != 0)
    {
      int num4 = num1;
      num2 = this.SelfPoint;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    long num5;
    if (this.RefreshPointTime != 0L)
    {
      int num6 = num1;
      num5 = this.RefreshPointTime;
      int hashCode = num5.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    if (this.RefreshQuestTime != 0L)
    {
      int num7 = num1;
      num5 = this.RefreshQuestTime;
      int hashCode = num5.GetHashCode();
      num1 = num7 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.rewardedArr_.GetHashCode() ^ this.questArr_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.GuildPoint != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.GuildPoint);
    }
    if (this.SelfPoint != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SelfPoint);
    }
    if (this.RefreshPointTime != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.RefreshPointTime);
    }
    if (this.RefreshQuestTime != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.RefreshQuestTime);
    }
    this.rewardedArr_.WriteTo(output, GetGuildPointInfoResponse._repeated_rewardedArr_codec);
    this.questArr_.WriteTo(output, GetGuildPointInfoResponse._repeated_questArr_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.GuildPoint != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.GuildPoint);
    if (this.SelfPoint != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SelfPoint);
    if (this.RefreshPointTime != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshPointTime);
    if (this.RefreshQuestTime != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshQuestTime);
    int size = num + this.rewardedArr_.CalculateSize(GetGuildPointInfoResponse._repeated_rewardedArr_codec) + this.questArr_.CalculateSize(GetGuildPointInfoResponse._repeated_questArr_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildPointInfoResponse other)
  {
    if (other == null)
      return;
    if (other.GuildPoint != 0)
      this.GuildPoint = other.GuildPoint;
    if (other.SelfPoint != 0)
      this.SelfPoint = other.SelfPoint;
    if (other.RefreshPointTime != 0L)
      this.RefreshPointTime = other.RefreshPointTime;
    if (other.RefreshQuestTime != 0L)
      this.RefreshQuestTime = other.RefreshQuestTime;
    this.rewardedArr_.Add((IEnumerable<int>) other.rewardedArr_);
    this.questArr_.Add((IEnumerable<GuildQuestData>) other.questArr_);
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
          this.GuildPoint = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SelfPoint = input.ReadInt32();
          continue;
        case 24:
          this.RefreshPointTime = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
          this.RefreshQuestTime = input.ReadInt64();
          continue;
        case 40:
        case 42:
          this.rewardedArr_.AddEntriesFrom(input, GetGuildPointInfoResponse._repeated_rewardedArr_codec);
          continue;
        case 50:
          this.questArr_.AddEntriesFrom(input, GetGuildPointInfoResponse._repeated_questArr_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

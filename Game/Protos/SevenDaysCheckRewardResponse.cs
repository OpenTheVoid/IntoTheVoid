// Decompiled with JetBrains decompiler
// Type: Protos.SevenDaysCheckRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SevenDaysCheckRewardResponse : 
  IMessage<SevenDaysCheckRewardResponse>,
  IMessage,
  IEquatable<SevenDaysCheckRewardResponse>,
  IDeepCloneable<SevenDaysCheckRewardResponse>
{
  private static readonly MessageParser<SevenDaysCheckRewardResponse> _parser = new MessageParser<SevenDaysCheckRewardResponse>((Func<SevenDaysCheckRewardResponse>) (() => new SevenDaysCheckRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardDayFieldNumber = 1;
  private int rewardDay_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<SevenDaysCheckRewardResponse> Parser
  {
    get => SevenDaysCheckRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SevenDaysCheckRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SevenDaysCheckRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public SevenDaysCheckRewardResponse(SevenDaysCheckRewardResponse other)
    : this()
  {
    this.rewardDay_ = other.rewardDay_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SevenDaysCheckRewardResponse Clone() => new SevenDaysCheckRewardResponse(this);

  [DebuggerNonUserCode]
  public int RewardDay
  {
    get => this.rewardDay_;
    set => this.rewardDay_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SevenDaysCheckRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(SevenDaysCheckRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RewardDay == other.RewardDay && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RewardDay != 0)
      hashCode ^= this.RewardDay.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RewardDay != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RewardDay);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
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
    if (this.RewardDay != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardDay);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SevenDaysCheckRewardResponse other)
  {
    if (other == null)
      return;
    if (other.RewardDay != 0)
      this.RewardDay = other.RewardDay;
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
          this.RewardDay = input.ReadInt32();
          continue;
        case 18:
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

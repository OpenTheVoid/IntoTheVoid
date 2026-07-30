// Decompiled with JetBrains decompiler
// Type: Protos.ExplorationCityRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ExplorationCityRewardResponse : 
  IMessage<ExplorationCityRewardResponse>,
  IMessage,
  IEquatable<ExplorationCityRewardResponse>,
  IDeepCloneable<ExplorationCityRewardResponse>
{
  private static readonly MessageParser<ExplorationCityRewardResponse> _parser = new MessageParser<ExplorationCityRewardResponse>((Func<ExplorationCityRewardResponse>) (() => new ExplorationCityRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CityIDFieldNumber = 1;
  private int cityID_;
  public const int RewardedRankFieldNumber = 2;
  private int rewardedRank_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ExplorationCityRewardResponse> Parser
  {
    get => ExplorationCityRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ExplorationReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ExplorationCityRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ExplorationCityRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public ExplorationCityRewardResponse(ExplorationCityRewardResponse other)
    : this()
  {
    this.cityID_ = other.cityID_;
    this.rewardedRank_ = other.rewardedRank_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ExplorationCityRewardResponse Clone() => new ExplorationCityRewardResponse(this);

  [DebuggerNonUserCode]
  public int CityID
  {
    get => this.cityID_;
    set => this.cityID_ = value;
  }

  [DebuggerNonUserCode]
  public int RewardedRank
  {
    get => this.rewardedRank_;
    set => this.rewardedRank_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ExplorationCityRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(ExplorationCityRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CityID == other.CityID && this.RewardedRank == other.RewardedRank && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CityID != 0)
    {
      int num2 = hashCode1;
      num1 = this.CityID;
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
    if (this.CityID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CityID);
    }
    if (this.RewardedRank != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RewardedRank);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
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
    if (this.CityID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CityID);
    if (this.RewardedRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardedRank);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ExplorationCityRewardResponse other)
  {
    if (other == null)
      return;
    if (other.CityID != 0)
      this.CityID = other.CityID;
    if (other.RewardedRank != 0)
      this.RewardedRank = other.RewardedRank;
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
          this.CityID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RewardedRank = input.ReadInt32();
          continue;
        case 26:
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

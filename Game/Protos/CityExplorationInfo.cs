// Decompiled with JetBrains decompiler
// Type: Protos.CityExplorationInfo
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

public sealed class CityExplorationInfo : 
  IMessage<CityExplorationInfo>,
  IMessage,
  IEquatable<CityExplorationInfo>,
  IDeepCloneable<CityExplorationInfo>
{
  private static readonly MessageParser<CityExplorationInfo> _parser = new MessageParser<CityExplorationInfo>((Func<CityExplorationInfo>) (() => new CityExplorationInfo()));
  private UnknownFieldSet _unknownFields;
  public const int CityIDFieldNumber = 1;
  private int cityID_;
  public const int RewardedRankFieldNumber = 2;
  private int rewardedRank_;
  public const int AreaExplorationInfoFieldNumber = 3;
  private static readonly FieldCodec<Protos.AreaExplorationInfo> _repeated_areaExplorationInfo_codec = FieldCodec.ForMessage<Protos.AreaExplorationInfo>(26U, Protos.AreaExplorationInfo.Parser);
  private readonly RepeatedField<Protos.AreaExplorationInfo> areaExplorationInfo_ = new RepeatedField<Protos.AreaExplorationInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<CityExplorationInfo> Parser => CityExplorationInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ExplorationReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CityExplorationInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public CityExplorationInfo()
  {
  }

  [DebuggerNonUserCode]
  public CityExplorationInfo(CityExplorationInfo other)
    : this()
  {
    this.cityID_ = other.cityID_;
    this.rewardedRank_ = other.rewardedRank_;
    this.areaExplorationInfo_ = other.areaExplorationInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CityExplorationInfo Clone() => new CityExplorationInfo(this);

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
  public RepeatedField<Protos.AreaExplorationInfo> AreaExplorationInfo => this.areaExplorationInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CityExplorationInfo);

  [DebuggerNonUserCode]
  public bool Equals(CityExplorationInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CityID == other.CityID && this.RewardedRank == other.RewardedRank && this.areaExplorationInfo_.Equals(other.areaExplorationInfo_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.CityID != 0)
    {
      int num3 = num1;
      num2 = this.CityID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.RewardedRank != 0)
    {
      int num4 = num1;
      num2 = this.RewardedRank;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.areaExplorationInfo_.GetHashCode();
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
    this.areaExplorationInfo_.WriteTo(output, CityExplorationInfo._repeated_areaExplorationInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CityID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CityID);
    if (this.RewardedRank != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.RewardedRank);
    int size = num + this.areaExplorationInfo_.CalculateSize(CityExplorationInfo._repeated_areaExplorationInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CityExplorationInfo other)
  {
    if (other == null)
      return;
    if (other.CityID != 0)
      this.CityID = other.CityID;
    if (other.RewardedRank != 0)
      this.RewardedRank = other.RewardedRank;
    this.areaExplorationInfo_.Add((IEnumerable<Protos.AreaExplorationInfo>) other.areaExplorationInfo_);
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
          this.areaExplorationInfo_.AddEntriesFrom(input, CityExplorationInfo._repeated_areaExplorationInfo_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

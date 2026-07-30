// Decompiled with JetBrains decompiler
// Type: Protos.UpdateInfo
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

public sealed class UpdateInfo : 
  IMessage<UpdateInfo>,
  IMessage,
  IEquatable<UpdateInfo>,
  IDeepCloneable<UpdateInfo>
{
  private static readonly MessageParser<UpdateInfo> _parser = new MessageParser<UpdateInfo>((Func<UpdateInfo>) (() => new UpdateInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ItemsFieldNumber = 1;
  private ItemList items_;
  public const int PlayerDataFieldNumber = 2;
  private PlayerData playerData_;
  public const int BattlePassInfoFieldNumber = 3;
  private BattlePassInfo battlePassInfo_;
  public const int CurrencyDataFieldNumber = 4;
  private static readonly FieldCodec<CurrencyEntity> _repeated_currencyData_codec = FieldCodec.ForMessage<CurrencyEntity>(34U, CurrencyEntity.Parser);
  private readonly RepeatedField<CurrencyEntity> currencyData_ = new RepeatedField<CurrencyEntity>();
  public const int BoostDataFieldNumber = 5;
  private static readonly FieldCodec<BoostType> _repeated_boostData_codec = FieldCodec.ForMessage<BoostType>(42U, BoostType.Parser);
  private readonly RepeatedField<BoostType> boostData_ = new RepeatedField<BoostType>();
  public const int AccessoryIDsFieldNumber = 6;
  private static readonly FieldCodec<int> _repeated_accessoryIDs_codec = FieldCodec.ForInt32(50U);
  private readonly RepeatedField<int> accessoryIDs_ = new RepeatedField<int>();
  public const int RoadSRankInfoFieldNumber = 7;
  private RoadSRankInfo roadSRankInfo_;
  public const int PersonalizationInfoFieldNumber = 8;
  private PersonalizationInfo personalizationInfo_;
  public const int MonthPassInfosFieldNumber = 9;
  private static readonly FieldCodec<MonthPassInfo> _repeated_monthPassInfos_codec = FieldCodec.ForMessage<MonthPassInfo>(74U, MonthPassInfo.Parser);
  private readonly RepeatedField<MonthPassInfo> monthPassInfos_ = new RepeatedField<MonthPassInfo>();
  public const int SciencePointFieldNumber = 10;
  private SciencePoint sciencePoint_;

  [DebuggerNonUserCode]
  public static MessageParser<UpdateInfo> Parser => UpdateInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => UpdateInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public UpdateInfo()
  {
  }

  [DebuggerNonUserCode]
  public UpdateInfo(UpdateInfo other)
    : this()
  {
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.playerData_ = other.playerData_ != null ? other.playerData_.Clone() : (PlayerData) null;
    this.battlePassInfo_ = other.battlePassInfo_ != null ? other.battlePassInfo_.Clone() : (BattlePassInfo) null;
    this.currencyData_ = other.currencyData_.Clone();
    this.boostData_ = other.boostData_.Clone();
    this.accessoryIDs_ = other.accessoryIDs_.Clone();
    this.roadSRankInfo_ = other.roadSRankInfo_ != null ? other.roadSRankInfo_.Clone() : (RoadSRankInfo) null;
    this.personalizationInfo_ = other.personalizationInfo_ != null ? other.personalizationInfo_.Clone() : (PersonalizationInfo) null;
    this.monthPassInfos_ = other.monthPassInfos_.Clone();
    this.sciencePoint_ = other.sciencePoint_ != null ? other.sciencePoint_.Clone() : (SciencePoint) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public UpdateInfo Clone() => new UpdateInfo(this);

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public PlayerData PlayerData
  {
    get => this.playerData_;
    set => this.playerData_ = value;
  }

  [DebuggerNonUserCode]
  public BattlePassInfo BattlePassInfo
  {
    get => this.battlePassInfo_;
    set => this.battlePassInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<CurrencyEntity> CurrencyData => this.currencyData_;

  [DebuggerNonUserCode]
  public RepeatedField<BoostType> BoostData => this.boostData_;

  [DebuggerNonUserCode]
  public RepeatedField<int> AccessoryIDs => this.accessoryIDs_;

  [DebuggerNonUserCode]
  public RoadSRankInfo RoadSRankInfo
  {
    get => this.roadSRankInfo_;
    set => this.roadSRankInfo_ = value;
  }

  [DebuggerNonUserCode]
  public PersonalizationInfo PersonalizationInfo
  {
    get => this.personalizationInfo_;
    set => this.personalizationInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<MonthPassInfo> MonthPassInfos => this.monthPassInfos_;

  [DebuggerNonUserCode]
  public SciencePoint SciencePoint
  {
    get => this.sciencePoint_;
    set => this.sciencePoint_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as UpdateInfo);

  [DebuggerNonUserCode]
  public bool Equals(UpdateInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.PlayerData, (object) other.PlayerData) && object.Equals((object) this.BattlePassInfo, (object) other.BattlePassInfo) && this.currencyData_.Equals(other.currencyData_) && this.boostData_.Equals(other.boostData_) && this.accessoryIDs_.Equals(other.accessoryIDs_) && object.Equals((object) this.RoadSRankInfo, (object) other.RoadSRankInfo) && object.Equals((object) this.PersonalizationInfo, (object) other.PersonalizationInfo) && this.monthPassInfos_.Equals(other.monthPassInfos_) && object.Equals((object) this.SciencePoint, (object) other.SciencePoint) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.items_ != null)
      num1 ^= this.Items.GetHashCode();
    if (this.playerData_ != null)
      num1 ^= this.PlayerData.GetHashCode();
    if (this.battlePassInfo_ != null)
      num1 ^= this.BattlePassInfo.GetHashCode();
    int num2 = num1 ^ this.currencyData_.GetHashCode() ^ this.boostData_.GetHashCode() ^ this.accessoryIDs_.GetHashCode();
    if (this.roadSRankInfo_ != null)
      num2 ^= this.RoadSRankInfo.GetHashCode();
    if (this.personalizationInfo_ != null)
      num2 ^= this.PersonalizationInfo.GetHashCode();
    int hashCode = num2 ^ this.monthPassInfos_.GetHashCode();
    if (this.sciencePoint_ != null)
      hashCode ^= this.SciencePoint.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.playerData_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.PlayerData);
    }
    if (this.battlePassInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.BattlePassInfo);
    }
    this.currencyData_.WriteTo(output, UpdateInfo._repeated_currencyData_codec);
    this.boostData_.WriteTo(output, UpdateInfo._repeated_boostData_codec);
    this.accessoryIDs_.WriteTo(output, UpdateInfo._repeated_accessoryIDs_codec);
    if (this.roadSRankInfo_ != null)
    {
      output.WriteRawTag((byte) 58);
      output.WriteMessage((IMessage) this.RoadSRankInfo);
    }
    if (this.personalizationInfo_ != null)
    {
      output.WriteRawTag((byte) 66);
      output.WriteMessage((IMessage) this.PersonalizationInfo);
    }
    this.monthPassInfos_.WriteTo(output, UpdateInfo._repeated_monthPassInfos_codec);
    if (this.sciencePoint_ != null)
    {
      output.WriteRawTag((byte) 82);
      output.WriteMessage((IMessage) this.SciencePoint);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num1 = 0;
    if (this.items_ != null)
      num1 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.playerData_ != null)
      num1 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PlayerData);
    if (this.battlePassInfo_ != null)
      num1 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BattlePassInfo);
    int num2 = num1 + this.currencyData_.CalculateSize(UpdateInfo._repeated_currencyData_codec) + this.boostData_.CalculateSize(UpdateInfo._repeated_boostData_codec) + this.accessoryIDs_.CalculateSize(UpdateInfo._repeated_accessoryIDs_codec);
    if (this.roadSRankInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.RoadSRankInfo);
    if (this.personalizationInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PersonalizationInfo);
    int size = num2 + this.monthPassInfos_.CalculateSize(UpdateInfo._repeated_monthPassInfos_codec);
    if (this.sciencePoint_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.SciencePoint);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(UpdateInfo other)
  {
    if (other == null)
      return;
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    if (other.playerData_ != null)
    {
      if (this.playerData_ == null)
        this.PlayerData = new PlayerData();
      this.PlayerData.MergeFrom(other.PlayerData);
    }
    if (other.battlePassInfo_ != null)
    {
      if (this.battlePassInfo_ == null)
        this.BattlePassInfo = new BattlePassInfo();
      this.BattlePassInfo.MergeFrom(other.BattlePassInfo);
    }
    this.currencyData_.Add((IEnumerable<CurrencyEntity>) other.currencyData_);
    this.boostData_.Add((IEnumerable<BoostType>) other.boostData_);
    this.accessoryIDs_.Add((IEnumerable<int>) other.accessoryIDs_);
    if (other.roadSRankInfo_ != null)
    {
      if (this.roadSRankInfo_ == null)
        this.RoadSRankInfo = new RoadSRankInfo();
      this.RoadSRankInfo.MergeFrom(other.RoadSRankInfo);
    }
    if (other.personalizationInfo_ != null)
    {
      if (this.personalizationInfo_ == null)
        this.PersonalizationInfo = new PersonalizationInfo();
      this.PersonalizationInfo.MergeFrom(other.PersonalizationInfo);
    }
    this.monthPassInfos_.Add((IEnumerable<MonthPassInfo>) other.monthPassInfos_);
    if (other.sciencePoint_ != null)
    {
      if (this.sciencePoint_ == null)
        this.SciencePoint = new SciencePoint();
      this.SciencePoint.MergeFrom(other.SciencePoint);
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
        case 10:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 18:
          if (this.playerData_ == null)
            this.PlayerData = new PlayerData();
          input.ReadMessage((IMessage) this.PlayerData);
          continue;
        case 26:
          if (this.battlePassInfo_ == null)
            this.BattlePassInfo = new BattlePassInfo();
          input.ReadMessage((IMessage) this.BattlePassInfo);
          continue;
        case 34:
          this.currencyData_.AddEntriesFrom(input, UpdateInfo._repeated_currencyData_codec);
          continue;
        case 42:
          this.boostData_.AddEntriesFrom(input, UpdateInfo._repeated_boostData_codec);
          continue;
        case 48 /*0x30*/:
        case 50:
          this.accessoryIDs_.AddEntriesFrom(input, UpdateInfo._repeated_accessoryIDs_codec);
          continue;
        case 58:
          if (this.roadSRankInfo_ == null)
            this.RoadSRankInfo = new RoadSRankInfo();
          input.ReadMessage((IMessage) this.RoadSRankInfo);
          continue;
        case 66:
          if (this.personalizationInfo_ == null)
            this.PersonalizationInfo = new PersonalizationInfo();
          input.ReadMessage((IMessage) this.PersonalizationInfo);
          continue;
        case 74:
          this.monthPassInfos_.AddEntriesFrom(input, UpdateInfo._repeated_monthPassInfos_codec);
          continue;
        case 82:
          if (this.sciencePoint_ == null)
            this.SciencePoint = new SciencePoint();
          input.ReadMessage((IMessage) this.SciencePoint);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

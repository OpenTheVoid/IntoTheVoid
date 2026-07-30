// Decompiled with JetBrains decompiler
// Type: Protos.SettleDataRequest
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

public sealed class SettleDataRequest : 
  IMessage<SettleDataRequest>,
  IMessage,
  IEquatable<SettleDataRequest>,
  IDeepCloneable<SettleDataRequest>
{
  private static readonly MessageParser<SettleDataRequest> _parser = new MessageParser<SettleDataRequest>((Func<SettleDataRequest>) (() => new SettleDataRequest()));
  private UnknownFieldSet _unknownFields;
  public const int LevelClearFieldNumber = 1;
  private bool levelClear_;
  public const int CityIDFieldNumber = 2;
  private int cityID_;
  public const int LevelIDFieldNumber = 3;
  private int levelID_;
  public const int ChestlingPoolIDFieldNumber = 4;
  private int chestlingPoolID_;
  public const int StatDataFieldNumber = 5;
  private static readonly FieldCodec<StatActionData> _repeated_statData_codec = FieldCodec.ForMessage<StatActionData>(42U, StatActionData.Parser);
  private readonly RepeatedField<StatActionData> statData_ = new RepeatedField<StatActionData>();
  public const int CharacterExpInfosFieldNumber = 6;
  private static readonly FieldCodec<CharacterExpInfo> _repeated_characterExpInfos_codec = FieldCodec.ForMessage<CharacterExpInfo>(50U, CharacterExpInfo.Parser);
  private readonly RepeatedField<CharacterExpInfo> characterExpInfos_ = new RepeatedField<CharacterExpInfo>();
  public const int AccompanyExpInfosFieldNumber = 7;
  private static readonly FieldCodec<AccompanyExpInfo> _repeated_accompanyExpInfos_codec = FieldCodec.ForMessage<AccompanyExpInfo>(58U, AccompanyExpInfo.Parser);
  private readonly RepeatedField<AccompanyExpInfo> accompanyExpInfos_ = new RepeatedField<AccompanyExpInfo>();
  public const int EnemyDataFieldNumber = 8;
  private static readonly FieldCodec<EnemyCount> _repeated_enemyData_codec = FieldCodec.ForMessage<EnemyCount>(66U, EnemyCount.Parser);
  private readonly RepeatedField<EnemyCount> enemyData_ = new RepeatedField<EnemyCount>();
  public const int LootFieldNumber = 9;
  private static readonly MapField<int, int>.Codec _map_loot_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 74U);
  private readonly MapField<int, int> loot_ = new MapField<int, int>();
  public const int BattlePointsFieldNumber = 10;
  private int battlePoints_;
  public const int FinalMonsterExpFieldNumber = 11;
  private int finalMonsterExp_;
  public const int CalculateResultFieldNumber = 12;
  private bool calculateResult_;
  public const int StalkerWeightFieldNumber = 13;
  private float stalkerWeight_;

  [DebuggerNonUserCode]
  public static MessageParser<SettleDataRequest> Parser => SettleDataRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SettleDataRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SettleDataRequest()
  {
  }

  [DebuggerNonUserCode]
  public SettleDataRequest(SettleDataRequest other)
    : this()
  {
    this.levelClear_ = other.levelClear_;
    this.cityID_ = other.cityID_;
    this.levelID_ = other.levelID_;
    this.chestlingPoolID_ = other.chestlingPoolID_;
    this.statData_ = other.statData_.Clone();
    this.characterExpInfos_ = other.characterExpInfos_.Clone();
    this.accompanyExpInfos_ = other.accompanyExpInfos_.Clone();
    this.enemyData_ = other.enemyData_.Clone();
    this.loot_ = other.loot_.Clone();
    this.battlePoints_ = other.battlePoints_;
    this.finalMonsterExp_ = other.finalMonsterExp_;
    this.calculateResult_ = other.calculateResult_;
    this.stalkerWeight_ = other.stalkerWeight_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SettleDataRequest Clone() => new SettleDataRequest(this);

  [DebuggerNonUserCode]
  public bool LevelClear
  {
    get => this.levelClear_;
    set => this.levelClear_ = value;
  }

  [DebuggerNonUserCode]
  public int CityID
  {
    get => this.cityID_;
    set => this.cityID_ = value;
  }

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public int ChestlingPoolID
  {
    get => this.chestlingPoolID_;
    set => this.chestlingPoolID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<StatActionData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public RepeatedField<CharacterExpInfo> CharacterExpInfos => this.characterExpInfos_;

  [DebuggerNonUserCode]
  public RepeatedField<AccompanyExpInfo> AccompanyExpInfos => this.accompanyExpInfos_;

  [DebuggerNonUserCode]
  public RepeatedField<EnemyCount> EnemyData => this.enemyData_;

  [DebuggerNonUserCode]
  public MapField<int, int> Loot => this.loot_;

  [DebuggerNonUserCode]
  public int BattlePoints
  {
    get => this.battlePoints_;
    set => this.battlePoints_ = value;
  }

  [DebuggerNonUserCode]
  public int FinalMonsterExp
  {
    get => this.finalMonsterExp_;
    set => this.finalMonsterExp_ = value;
  }

  [DebuggerNonUserCode]
  public bool CalculateResult
  {
    get => this.calculateResult_;
    set => this.calculateResult_ = value;
  }

  [DebuggerNonUserCode]
  public float StalkerWeight
  {
    get => this.stalkerWeight_;
    set => this.stalkerWeight_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SettleDataRequest);

  [DebuggerNonUserCode]
  public bool Equals(SettleDataRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelClear == other.LevelClear && this.CityID == other.CityID && this.LevelID == other.LevelID && this.ChestlingPoolID == other.ChestlingPoolID && this.statData_.Equals(other.statData_) && this.characterExpInfos_.Equals(other.characterExpInfos_) && this.accompanyExpInfos_.Equals(other.accompanyExpInfos_) && this.enemyData_.Equals(other.enemyData_) && this.Loot.Equals(other.Loot) && this.BattlePoints == other.BattlePoints && this.FinalMonsterExp == other.FinalMonsterExp && this.CalculateResult == other.CalculateResult && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.StalkerWeight, other.StalkerWeight) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    bool flag;
    if (this.LevelClear)
    {
      int num2 = num1;
      flag = this.LevelClear;
      int hashCode = flag.GetHashCode();
      num1 = num2 ^ hashCode;
    }
    int num3;
    if (this.CityID != 0)
    {
      int num4 = num1;
      num3 = this.CityID;
      int hashCode = num3.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.LevelID != 0)
    {
      int num5 = num1;
      num3 = this.LevelID;
      int hashCode = num3.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    if (this.ChestlingPoolID != 0)
    {
      int num6 = num1;
      num3 = this.ChestlingPoolID;
      int hashCode = num3.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.statData_.GetHashCode() ^ this.characterExpInfos_.GetHashCode() ^ this.accompanyExpInfos_.GetHashCode() ^ this.enemyData_.GetHashCode() ^ this.Loot.GetHashCode();
    if (this.BattlePoints != 0)
    {
      int num7 = hashCode1;
      num3 = this.BattlePoints;
      int hashCode2 = num3.GetHashCode();
      hashCode1 = num7 ^ hashCode2;
    }
    if (this.FinalMonsterExp != 0)
    {
      int num8 = hashCode1;
      num3 = this.FinalMonsterExp;
      int hashCode3 = num3.GetHashCode();
      hashCode1 = num8 ^ hashCode3;
    }
    if (this.CalculateResult)
    {
      int num9 = hashCode1;
      flag = this.CalculateResult;
      int hashCode4 = flag.GetHashCode();
      hashCode1 = num9 ^ hashCode4;
    }
    if ((double) this.StalkerWeight != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.StalkerWeight);
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LevelClear)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.LevelClear);
    }
    if (this.CityID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CityID);
    }
    if (this.LevelID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.LevelID);
    }
    if (this.ChestlingPoolID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ChestlingPoolID);
    }
    this.statData_.WriteTo(output, SettleDataRequest._repeated_statData_codec);
    this.characterExpInfos_.WriteTo(output, SettleDataRequest._repeated_characterExpInfos_codec);
    this.accompanyExpInfos_.WriteTo(output, SettleDataRequest._repeated_accompanyExpInfos_codec);
    this.enemyData_.WriteTo(output, SettleDataRequest._repeated_enemyData_codec);
    this.loot_.WriteTo(output, SettleDataRequest._map_loot_codec);
    if (this.BattlePoints != 0)
    {
      output.WriteRawTag((byte) 80 /*0x50*/);
      output.WriteInt32(this.BattlePoints);
    }
    if (this.FinalMonsterExp != 0)
    {
      output.WriteRawTag((byte) 88);
      output.WriteInt32(this.FinalMonsterExp);
    }
    if (this.CalculateResult)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteBool(this.CalculateResult);
    }
    if ((double) this.StalkerWeight != 0.0)
    {
      output.WriteRawTag((byte) 109);
      output.WriteFloat(this.StalkerWeight);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.LevelClear)
      num += 2;
    if (this.CityID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CityID);
    if (this.LevelID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.LevelID);
    if (this.ChestlingPoolID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ChestlingPoolID);
    int size = num + this.statData_.CalculateSize(SettleDataRequest._repeated_statData_codec) + this.characterExpInfos_.CalculateSize(SettleDataRequest._repeated_characterExpInfos_codec) + this.accompanyExpInfos_.CalculateSize(SettleDataRequest._repeated_accompanyExpInfos_codec) + this.enemyData_.CalculateSize(SettleDataRequest._repeated_enemyData_codec) + this.loot_.CalculateSize(SettleDataRequest._map_loot_codec);
    if (this.BattlePoints != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BattlePoints);
    if (this.FinalMonsterExp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FinalMonsterExp);
    if (this.CalculateResult)
      size += 2;
    if ((double) this.StalkerWeight != 0.0)
      size += 5;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SettleDataRequest other)
  {
    if (other == null)
      return;
    if (other.LevelClear)
      this.LevelClear = other.LevelClear;
    if (other.CityID != 0)
      this.CityID = other.CityID;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
    if (other.ChestlingPoolID != 0)
      this.ChestlingPoolID = other.ChestlingPoolID;
    this.statData_.Add((IEnumerable<StatActionData>) other.statData_);
    this.characterExpInfos_.Add((IEnumerable<CharacterExpInfo>) other.characterExpInfos_);
    this.accompanyExpInfos_.Add((IEnumerable<AccompanyExpInfo>) other.accompanyExpInfos_);
    this.enemyData_.Add((IEnumerable<EnemyCount>) other.enemyData_);
    this.loot_.Add((IDictionary<int, int>) other.loot_);
    if (other.BattlePoints != 0)
      this.BattlePoints = other.BattlePoints;
    if (other.FinalMonsterExp != 0)
      this.FinalMonsterExp = other.FinalMonsterExp;
    if (other.CalculateResult)
      this.CalculateResult = other.CalculateResult;
    if ((double) other.StalkerWeight != 0.0)
      this.StalkerWeight = other.StalkerWeight;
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
          this.LevelClear = input.ReadBool();
          continue;
        case 16 /*0x10*/:
          this.CityID = input.ReadInt32();
          continue;
        case 24:
          this.LevelID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.ChestlingPoolID = input.ReadInt32();
          continue;
        case 42:
          this.statData_.AddEntriesFrom(input, SettleDataRequest._repeated_statData_codec);
          continue;
        case 50:
          this.characterExpInfos_.AddEntriesFrom(input, SettleDataRequest._repeated_characterExpInfos_codec);
          continue;
        case 58:
          this.accompanyExpInfos_.AddEntriesFrom(input, SettleDataRequest._repeated_accompanyExpInfos_codec);
          continue;
        case 66:
          this.enemyData_.AddEntriesFrom(input, SettleDataRequest._repeated_enemyData_codec);
          continue;
        case 74:
          this.loot_.AddEntriesFrom(input, SettleDataRequest._map_loot_codec);
          continue;
        case 80 /*0x50*/:
          this.BattlePoints = input.ReadInt32();
          continue;
        case 88:
          this.FinalMonsterExp = input.ReadInt32();
          continue;
        case 96 /*0x60*/:
          this.CalculateResult = input.ReadBool();
          continue;
        case 109:
          this.StalkerWeight = input.ReadFloat();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

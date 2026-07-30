// Decompiled with JetBrains decompiler
// Type: Protos.LevelEnemyDropResponse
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

public sealed class LevelEnemyDropResponse : 
  IMessage<LevelEnemyDropResponse>,
  IMessage,
  IEquatable<LevelEnemyDropResponse>,
  IDeepCloneable<LevelEnemyDropResponse>
{
  private static readonly MessageParser<LevelEnemyDropResponse> _parser = new MessageParser<LevelEnemyDropResponse>((Func<LevelEnemyDropResponse>) (() => new LevelEnemyDropResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int TurnNumFieldNumber = 2;
  private int turnNum_;
  public const int EnemyLootIDFieldNumber = 3;
  private int enemyLootID_;
  public const int TypeDropListFieldNumber = 4;
  private static readonly MapField<int, EnemyDropInfo>.Codec _map_typeDropList_codec = new MapField<int, EnemyDropInfo>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<EnemyDropInfo>(18U, EnemyDropInfo.Parser), 34U);
  private readonly MapField<int, EnemyDropInfo> typeDropList_ = new MapField<int, EnemyDropInfo>();
  public const int BossDropFieldNumber = 5;
  private EnemyDropInfo bossDrop_;

  [DebuggerNonUserCode]
  public static MessageParser<LevelEnemyDropResponse> Parser => LevelEnemyDropResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[14];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LevelEnemyDropResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public LevelEnemyDropResponse()
  {
  }

  [DebuggerNonUserCode]
  public LevelEnemyDropResponse(LevelEnemyDropResponse other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.turnNum_ = other.turnNum_;
    this.enemyLootID_ = other.enemyLootID_;
    this.typeDropList_ = other.typeDropList_.Clone();
    this.bossDrop_ = other.bossDrop_ != null ? other.bossDrop_.Clone() : (EnemyDropInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LevelEnemyDropResponse Clone() => new LevelEnemyDropResponse(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int TurnNum
  {
    get => this.turnNum_;
    set => this.turnNum_ = value;
  }

  [DebuggerNonUserCode]
  public int EnemyLootID
  {
    get => this.enemyLootID_;
    set => this.enemyLootID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, EnemyDropInfo> TypeDropList => this.typeDropList_;

  [DebuggerNonUserCode]
  public EnemyDropInfo BossDrop
  {
    get => this.bossDrop_;
    set => this.bossDrop_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LevelEnemyDropResponse);

  [DebuggerNonUserCode]
  public bool Equals(LevelEnemyDropResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.TurnNum == other.TurnNum && this.EnemyLootID == other.EnemyLootID && this.TypeDropList.Equals(other.TypeDropList) && object.Equals((object) this.BossDrop, (object) other.BossDrop) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.SeqID != 0)
    {
      int num3 = num1;
      num2 = this.SeqID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.TurnNum != 0)
    {
      int num4 = num1;
      num2 = this.TurnNum;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.EnemyLootID != 0)
    {
      int num5 = num1;
      num2 = this.EnemyLootID;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.TypeDropList.GetHashCode();
    if (this.bossDrop_ != null)
      hashCode1 ^= this.BossDrop.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.TurnNum != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.TurnNum);
    }
    if (this.EnemyLootID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.EnemyLootID);
    }
    this.typeDropList_.WriteTo(output, LevelEnemyDropResponse._map_typeDropList_codec);
    if (this.bossDrop_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.BossDrop);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.TurnNum != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.TurnNum);
    if (this.EnemyLootID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EnemyLootID);
    int size = num + this.typeDropList_.CalculateSize(LevelEnemyDropResponse._map_typeDropList_codec);
    if (this.bossDrop_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BossDrop);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LevelEnemyDropResponse other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.TurnNum != 0)
      this.TurnNum = other.TurnNum;
    if (other.EnemyLootID != 0)
      this.EnemyLootID = other.EnemyLootID;
    this.typeDropList_.Add((IDictionary<int, EnemyDropInfo>) other.typeDropList_);
    if (other.bossDrop_ != null)
    {
      if (this.bossDrop_ == null)
        this.BossDrop = new EnemyDropInfo();
      this.BossDrop.MergeFrom(other.BossDrop);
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
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.TurnNum = input.ReadInt32();
          continue;
        case 24:
          this.EnemyLootID = input.ReadInt32();
          continue;
        case 34:
          this.typeDropList_.AddEntriesFrom(input, LevelEnemyDropResponse._map_typeDropList_codec);
          continue;
        case 42:
          if (this.bossDrop_ == null)
            this.BossDrop = new EnemyDropInfo();
          input.ReadMessage((IMessage) this.BossDrop);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

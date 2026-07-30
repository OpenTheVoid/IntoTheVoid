// Decompiled with JetBrains decompiler
// Type: Protos.LevelEnemyDropRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class LevelEnemyDropRequest : 
  IMessage<LevelEnemyDropRequest>,
  IMessage,
  IEquatable<LevelEnemyDropRequest>,
  IDeepCloneable<LevelEnemyDropRequest>
{
  private static readonly MessageParser<LevelEnemyDropRequest> _parser = new MessageParser<LevelEnemyDropRequest>((Func<LevelEnemyDropRequest>) (() => new LevelEnemyDropRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int EnemyLootIDFieldNumber = 2;
  private int enemyLootID_;
  public const int LevelIDFieldNumber = 3;
  private int levelID_;

  [DebuggerNonUserCode]
  public static MessageParser<LevelEnemyDropRequest> Parser => LevelEnemyDropRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[13];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LevelEnemyDropRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public LevelEnemyDropRequest()
  {
  }

  [DebuggerNonUserCode]
  public LevelEnemyDropRequest(LevelEnemyDropRequest other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.enemyLootID_ = other.enemyLootID_;
    this.levelID_ = other.levelID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LevelEnemyDropRequest Clone() => new LevelEnemyDropRequest(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int EnemyLootID
  {
    get => this.enemyLootID_;
    set => this.enemyLootID_ = value;
  }

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LevelEnemyDropRequest);

  [DebuggerNonUserCode]
  public bool Equals(LevelEnemyDropRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.EnemyLootID == other.EnemyLootID && this.LevelID == other.LevelID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.SeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.SeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.EnemyLootID != 0)
    {
      int num3 = hashCode1;
      num1 = this.EnemyLootID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.LevelID != 0)
    {
      int num4 = hashCode1;
      num1 = this.LevelID;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.EnemyLootID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.EnemyLootID);
    }
    if (this.LevelID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.LevelID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.EnemyLootID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EnemyLootID);
    if (this.LevelID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LevelID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LevelEnemyDropRequest other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.EnemyLootID != 0)
      this.EnemyLootID = other.EnemyLootID;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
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
          this.EnemyLootID = input.ReadInt32();
          continue;
        case 24:
          this.LevelID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.CS_CreateEnemyByEnemy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_CreateEnemyByEnemy : 
  IMessage<CS_CreateEnemyByEnemy>,
  IMessage,
  IEquatable<CS_CreateEnemyByEnemy>,
  IDeepCloneable<CS_CreateEnemyByEnemy>
{
  private static readonly MessageParser<CS_CreateEnemyByEnemy> _parser = new MessageParser<CS_CreateEnemyByEnemy>((Func<CS_CreateEnemyByEnemy>) (() => new CS_CreateEnemyByEnemy()));
  private UnknownFieldSet _unknownFields;
  public const int CreatorNetIdFieldNumber = 1;
  private int creatorNetId_;
  public const int EnemyLevelIdFieldNumber = 2;
  private int enemyLevelId_;
  public const int PosFieldNumber = 3;
  private v3 pos_;
  public const int RotFieldNumber = 4;
  private v3 rot_;
  public const int LvFieldNumber = 5;
  private int lv_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_CreateEnemyByEnemy> Parser => CS_CreateEnemyByEnemy._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[53];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_CreateEnemyByEnemy.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_CreateEnemyByEnemy()
  {
  }

  [DebuggerNonUserCode]
  public CS_CreateEnemyByEnemy(CS_CreateEnemyByEnemy other)
    : this()
  {
    this.creatorNetId_ = other.creatorNetId_;
    this.enemyLevelId_ = other.enemyLevelId_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (v3) null;
    this.rot_ = other.rot_ != null ? other.rot_.Clone() : (v3) null;
    this.lv_ = other.lv_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_CreateEnemyByEnemy Clone() => new CS_CreateEnemyByEnemy(this);

  [DebuggerNonUserCode]
  public int CreatorNetId
  {
    get => this.creatorNetId_;
    set => this.creatorNetId_ = value;
  }

  [DebuggerNonUserCode]
  public int EnemyLevelId
  {
    get => this.enemyLevelId_;
    set => this.enemyLevelId_ = value;
  }

  [DebuggerNonUserCode]
  public v3 Pos
  {
    get => this.pos_;
    set => this.pos_ = value;
  }

  [DebuggerNonUserCode]
  public v3 Rot
  {
    get => this.rot_;
    set => this.rot_ = value;
  }

  [DebuggerNonUserCode]
  public int Lv
  {
    get => this.lv_;
    set => this.lv_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_CreateEnemyByEnemy);

  [DebuggerNonUserCode]
  public bool Equals(CS_CreateEnemyByEnemy other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CreatorNetId == other.CreatorNetId && this.EnemyLevelId == other.EnemyLevelId && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this.Rot, (object) other.Rot) && this.Lv == other.Lv && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CreatorNetId != 0)
    {
      int num2 = hashCode1;
      num1 = this.CreatorNetId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.EnemyLevelId != 0)
    {
      int num3 = hashCode1;
      num1 = this.EnemyLevelId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.pos_ != null)
      hashCode1 ^= this.Pos.GetHashCode();
    if (this.rot_ != null)
      hashCode1 ^= this.Rot.GetHashCode();
    if (this.Lv != 0)
    {
      int num4 = hashCode1;
      num1 = this.Lv;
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
    if (this.CreatorNetId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CreatorNetId);
    }
    if (this.EnemyLevelId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.EnemyLevelId);
    }
    if (this.pos_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Pos);
    }
    if (this.rot_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.Rot);
    }
    if (this.Lv != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.Lv);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CreatorNetId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CreatorNetId);
    if (this.EnemyLevelId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EnemyLevelId);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.rot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Rot);
    if (this.Lv != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Lv);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_CreateEnemyByEnemy other)
  {
    if (other == null)
      return;
    if (other.CreatorNetId != 0)
      this.CreatorNetId = other.CreatorNetId;
    if (other.EnemyLevelId != 0)
      this.EnemyLevelId = other.EnemyLevelId;
    if (other.pos_ != null)
    {
      if (this.pos_ == null)
        this.Pos = new v3();
      this.Pos.MergeFrom(other.Pos);
    }
    if (other.rot_ != null)
    {
      if (this.rot_ == null)
        this.Rot = new v3();
      this.Rot.MergeFrom(other.Rot);
    }
    if (other.Lv != 0)
      this.Lv = other.Lv;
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
          this.CreatorNetId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.EnemyLevelId = input.ReadInt32();
          continue;
        case 26:
          if (this.pos_ == null)
            this.Pos = new v3();
          input.ReadMessage((IMessage) this.Pos);
          continue;
        case 34:
          if (this.rot_ == null)
            this.Rot = new v3();
          input.ReadMessage((IMessage) this.Rot);
          continue;
        case 40:
          this.Lv = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

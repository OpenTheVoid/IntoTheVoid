// Decompiled with JetBrains decompiler
// Type: Protos.C_CreateWoodenMonster
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class C_CreateWoodenMonster : 
  IMessage<C_CreateWoodenMonster>,
  IMessage,
  IEquatable<C_CreateWoodenMonster>,
  IDeepCloneable<C_CreateWoodenMonster>
{
  private static readonly MessageParser<C_CreateWoodenMonster> _parser = new MessageParser<C_CreateWoodenMonster>((Func<C_CreateWoodenMonster>) (() => new C_CreateWoodenMonster()));
  private UnknownFieldSet _unknownFields;
  public const int HpFieldNumber = 1;
  private int hp_;
  public const int PosFieldNumber = 2;
  private v3 pos_;
  public const int RotFieldNumber = 3;
  private v3 rot_;
  public const int EnemyIdFieldNumber = 4;
  private int enemyId_;

  [DebuggerNonUserCode]
  public static MessageParser<C_CreateWoodenMonster> Parser => C_CreateWoodenMonster._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[27];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => C_CreateWoodenMonster.Descriptor;
  }

  [DebuggerNonUserCode]
  public C_CreateWoodenMonster()
  {
  }

  [DebuggerNonUserCode]
  public C_CreateWoodenMonster(C_CreateWoodenMonster other)
    : this()
  {
    this.hp_ = other.hp_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (v3) null;
    this.rot_ = other.rot_ != null ? other.rot_.Clone() : (v3) null;
    this.enemyId_ = other.enemyId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public C_CreateWoodenMonster Clone() => new C_CreateWoodenMonster(this);

  [DebuggerNonUserCode]
  public int Hp
  {
    get => this.hp_;
    set => this.hp_ = value;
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
  public int EnemyId
  {
    get => this.enemyId_;
    set => this.enemyId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as C_CreateWoodenMonster);

  [DebuggerNonUserCode]
  public bool Equals(C_CreateWoodenMonster other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Hp == other.Hp && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this.Rot, (object) other.Rot) && this.EnemyId == other.EnemyId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.Hp != 0)
    {
      int num2 = hashCode1;
      num1 = this.Hp;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.pos_ != null)
      hashCode1 ^= this.Pos.GetHashCode();
    if (this.rot_ != null)
      hashCode1 ^= this.Rot.GetHashCode();
    if (this.EnemyId != 0)
    {
      int num3 = hashCode1;
      num1 = this.EnemyId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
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
    if (this.Hp != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Hp);
    }
    if (this.pos_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Pos);
    }
    if (this.rot_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Rot);
    }
    if (this.EnemyId != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.EnemyId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Hp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Hp);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.rot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Rot);
    if (this.EnemyId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EnemyId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(C_CreateWoodenMonster other)
  {
    if (other == null)
      return;
    if (other.Hp != 0)
      this.Hp = other.Hp;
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
    if (other.EnemyId != 0)
      this.EnemyId = other.EnemyId;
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
          this.Hp = input.ReadInt32();
          continue;
        case 18:
          if (this.pos_ == null)
            this.Pos = new v3();
          input.ReadMessage((IMessage) this.Pos);
          continue;
        case 26:
          if (this.rot_ == null)
            this.Rot = new v3();
          input.ReadMessage((IMessage) this.Rot);
          continue;
        case 32 /*0x20*/:
          this.EnemyId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

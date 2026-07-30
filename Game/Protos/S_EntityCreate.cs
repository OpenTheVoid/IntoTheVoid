// Decompiled with JetBrains decompiler
// Type: Protos.S_EntityCreate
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

public sealed class S_EntityCreate : 
  IMessage<S_EntityCreate>,
  IMessage,
  IEquatable<S_EntityCreate>,
  IDeepCloneable<S_EntityCreate>
{
  private static readonly MessageParser<S_EntityCreate> _parser = new MessageParser<S_EntityCreate>((Func<S_EntityCreate>) (() => new S_EntityCreate()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int HpFieldNumber = 2;
  private int hp_;
  public const int PosFieldNumber = 3;
  private v3 pos_;
  public const int RotFieldNumber = 4;
  private v3 rot_;
  public const int EnemyIdFieldNumber = 5;
  private int enemyId_;
  public const int EntityTypeFieldNumber = 6;
  private SCreateEntityType entityType_;
  public const int AiHostFieldNumber = 7;
  private string aiHost_ = "";
  public const int LevelFieldNumber = 8;
  private int level_;
  public const int TdFieldNumber = 9;
  private int td_;
  public const int ExtraInfoFieldNumber = 10;
  private static readonly FieldCodec<int> _repeated_extraInfo_codec = FieldCodec.ForInt32(82U);
  private readonly RepeatedField<int> extraInfo_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<S_EntityCreate> Parser => S_EntityCreate._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[11];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_EntityCreate.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_EntityCreate()
  {
  }

  [DebuggerNonUserCode]
  public S_EntityCreate(S_EntityCreate other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.hp_ = other.hp_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (v3) null;
    this.rot_ = other.rot_ != null ? other.rot_.Clone() : (v3) null;
    this.enemyId_ = other.enemyId_;
    this.entityType_ = other.entityType_;
    this.aiHost_ = other.aiHost_;
    this.level_ = other.level_;
    this.td_ = other.td_;
    this.extraInfo_ = other.extraInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_EntityCreate Clone() => new S_EntityCreate(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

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
  public SCreateEntityType EntityType
  {
    get => this.entityType_;
    set => this.entityType_ = value;
  }

  [DebuggerNonUserCode]
  public string AiHost
  {
    get => this.aiHost_;
    set => this.aiHost_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public int Td
  {
    get => this.td_;
    set => this.td_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> ExtraInfo => this.extraInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_EntityCreate);

  [DebuggerNonUserCode]
  public bool Equals(S_EntityCreate other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.Hp == other.Hp && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this.Rot, (object) other.Rot) && this.EnemyId == other.EnemyId && this.EntityType == other.EntityType && !(this.AiHost != other.AiHost) && this.Level == other.Level && this.Td == other.Td && this.extraInfo_.Equals(other.extraInfo_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.NetworkedId != 0)
    {
      int num3 = num1;
      num2 = this.NetworkedId;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.Hp != 0)
    {
      int num4 = num1;
      num2 = this.Hp;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.pos_ != null)
      num1 ^= this.Pos.GetHashCode();
    if (this.rot_ != null)
      num1 ^= this.Rot.GetHashCode();
    if (this.EnemyId != 0)
    {
      int num5 = num1;
      num2 = this.EnemyId;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    if (this.EntityType != SCreateEntityType.Enemy)
      num1 ^= this.EntityType.GetHashCode();
    if (this.AiHost.Length != 0)
      num1 ^= this.AiHost.GetHashCode();
    if (this.Level != 0)
    {
      int num6 = num1;
      num2 = this.Level;
      int hashCode = num2.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    if (this.Td != 0)
    {
      int num7 = num1;
      num2 = this.Td;
      int hashCode = num2.GetHashCode();
      num1 = num7 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.extraInfo_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this.Hp != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Hp);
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
    if (this.EnemyId != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.EnemyId);
    }
    if (this.EntityType != SCreateEntityType.Enemy)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteEnum((int) this.EntityType);
    }
    if (this.AiHost.Length != 0)
    {
      output.WriteRawTag((byte) 58);
      output.WriteString(this.AiHost);
    }
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt32(this.Level);
    }
    if (this.Td != 0)
    {
      output.WriteRawTag((byte) 72);
      output.WriteInt32(this.Td);
    }
    this.extraInfo_.WriteTo(output, S_EntityCreate._repeated_extraInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.NetworkedId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.Hp != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Hp);
    if (this.pos_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.rot_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Rot);
    if (this.EnemyId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EnemyId);
    if (this.EntityType != SCreateEntityType.Enemy)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.EntityType);
    if (this.AiHost.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.AiHost);
    if (this.Level != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.Td != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Td);
    int size = num + this.extraInfo_.CalculateSize(S_EntityCreate._repeated_extraInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_EntityCreate other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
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
    if (other.EntityType != SCreateEntityType.Enemy)
      this.EntityType = other.EntityType;
    if (other.AiHost.Length != 0)
      this.AiHost = other.AiHost;
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.Td != 0)
      this.Td = other.Td;
    this.extraInfo_.Add((IEnumerable<int>) other.extraInfo_);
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
          this.NetworkedId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Hp = input.ReadInt32();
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
          this.EnemyId = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.EntityType = (SCreateEntityType) input.ReadEnum();
          continue;
        case 58:
          this.AiHost = input.ReadString();
          continue;
        case 64 /*0x40*/:
          this.Level = input.ReadInt32();
          continue;
        case 72:
          this.Td = input.ReadInt32();
          continue;
        case 80 /*0x50*/:
        case 82:
          this.extraInfo_.AddEntriesFrom(input, S_EntityCreate._repeated_extraInfo_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

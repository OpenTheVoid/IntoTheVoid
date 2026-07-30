// Decompiled with JetBrains decompiler
// Type: Protos.S_InteractiveUnitBind
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_InteractiveUnitBind : 
  IMessage<S_InteractiveUnitBind>,
  IMessage,
  IEquatable<S_InteractiveUnitBind>,
  IDeepCloneable<S_InteractiveUnitBind>
{
  private static readonly MessageParser<S_InteractiveUnitBind> _parser = new MessageParser<S_InteractiveUnitBind>((Func<S_InteractiveUnitBind>) (() => new S_InteractiveUnitBind()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int HpFieldNumber = 2;
  private int hp_;
  public const int PosFieldNumber = 3;
  private v3 pos_;
  public const int RotFieldNumber = 4;
  private v3 rot_;
  public const int InteractiveIdFieldNumber = 5;
  private int interactiveId_;
  public const int Id4BindNetworkedUnitFieldNumber = 6;
  private int id4BindNetworkedUnit_;
  public const int EntityTypeFieldNumber = 7;
  private SCreateEntityType entityType_;

  [DebuggerNonUserCode]
  public static MessageParser<S_InteractiveUnitBind> Parser => S_InteractiveUnitBind._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[17];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_InteractiveUnitBind.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_InteractiveUnitBind()
  {
  }

  [DebuggerNonUserCode]
  public S_InteractiveUnitBind(S_InteractiveUnitBind other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.hp_ = other.hp_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (v3) null;
    this.rot_ = other.rot_ != null ? other.rot_.Clone() : (v3) null;
    this.interactiveId_ = other.interactiveId_;
    this.id4BindNetworkedUnit_ = other.id4BindNetworkedUnit_;
    this.entityType_ = other.entityType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_InteractiveUnitBind Clone() => new S_InteractiveUnitBind(this);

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
  public int InteractiveId
  {
    get => this.interactiveId_;
    set => this.interactiveId_ = value;
  }

  [DebuggerNonUserCode]
  public int Id4BindNetworkedUnit
  {
    get => this.id4BindNetworkedUnit_;
    set => this.id4BindNetworkedUnit_ = value;
  }

  [DebuggerNonUserCode]
  public SCreateEntityType EntityType
  {
    get => this.entityType_;
    set => this.entityType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_InteractiveUnitBind);

  [DebuggerNonUserCode]
  public bool Equals(S_InteractiveUnitBind other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.Hp == other.Hp && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this.Rot, (object) other.Rot) && this.InteractiveId == other.InteractiveId && this.Id4BindNetworkedUnit == other.Id4BindNetworkedUnit && this.EntityType == other.EntityType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NetworkedId != 0)
    {
      int num2 = hashCode1;
      num1 = this.NetworkedId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Hp != 0)
    {
      int num3 = hashCode1;
      num1 = this.Hp;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.pos_ != null)
      hashCode1 ^= this.Pos.GetHashCode();
    if (this.rot_ != null)
      hashCode1 ^= this.Rot.GetHashCode();
    if (this.InteractiveId != 0)
    {
      int num4 = hashCode1;
      num1 = this.InteractiveId;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.Id4BindNetworkedUnit != 0)
    {
      int num5 = hashCode1;
      num1 = this.Id4BindNetworkedUnit;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.EntityType != SCreateEntityType.Enemy)
      hashCode1 ^= this.EntityType.GetHashCode();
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
    if (this.InteractiveId != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.InteractiveId);
    }
    if (this.Id4BindNetworkedUnit != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.Id4BindNetworkedUnit);
    }
    if (this.EntityType != SCreateEntityType.Enemy)
    {
      output.WriteRawTag((byte) 56);
      output.WriteEnum((int) this.EntityType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.Hp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Hp);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.rot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Rot);
    if (this.InteractiveId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.InteractiveId);
    if (this.Id4BindNetworkedUnit != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Id4BindNetworkedUnit);
    if (this.EntityType != SCreateEntityType.Enemy)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.EntityType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_InteractiveUnitBind other)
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
    if (other.InteractiveId != 0)
      this.InteractiveId = other.InteractiveId;
    if (other.Id4BindNetworkedUnit != 0)
      this.Id4BindNetworkedUnit = other.Id4BindNetworkedUnit;
    if (other.EntityType != SCreateEntityType.Enemy)
      this.EntityType = other.EntityType;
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
          this.InteractiveId = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.Id4BindNetworkedUnit = input.ReadInt32();
          continue;
        case 56:
          this.EntityType = (SCreateEntityType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

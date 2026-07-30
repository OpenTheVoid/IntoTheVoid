// Decompiled with JetBrains decompiler
// Type: Protos.CS_ShieldDataSync
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_ShieldDataSync : 
  IMessage<CS_ShieldDataSync>,
  IMessage,
  IEquatable<CS_ShieldDataSync>,
  IDeepCloneable<CS_ShieldDataSync>
{
  private static readonly MessageParser<CS_ShieldDataSync> _parser = new MessageParser<CS_ShieldDataSync>((Func<CS_ShieldDataSync>) (() => new CS_ShieldDataSync()));
  private UnknownFieldSet _unknownFields;
  public const int ShieldTypeFieldNumber = 1;
  private CS_ShieldDataSync.Types.ShieldType shieldType_;
  public const int OwnerNidFieldNumber = 2;
  private int ownerNid_;
  public const int MaterialTypeFieldNumber = 3;
  private int materialType_;
  public const int CurShieldFieldNumber = 4;
  private float curShield_;
  public const int MaxShieldFieldNumber = 5;
  private float maxShield_;
  public const int RegFieldNumber = 6;
  private float reg_;
  public const int DelayTimeFieldNumber = 7;
  private float delayTime_;
  public const int CanStackFieldNumber = 8;
  private bool canStack_;
  public const int NotStackMaxFieldNumber = 9;
  private bool notStackMax_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_ShieldDataSync> Parser => CS_ShieldDataSync._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[52];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_ShieldDataSync.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_ShieldDataSync()
  {
  }

  [DebuggerNonUserCode]
  public CS_ShieldDataSync(CS_ShieldDataSync other)
    : this()
  {
    this.shieldType_ = other.shieldType_;
    this.ownerNid_ = other.ownerNid_;
    this.materialType_ = other.materialType_;
    this.curShield_ = other.curShield_;
    this.maxShield_ = other.maxShield_;
    this.reg_ = other.reg_;
    this.delayTime_ = other.delayTime_;
    this.canStack_ = other.canStack_;
    this.notStackMax_ = other.notStackMax_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_ShieldDataSync Clone() => new CS_ShieldDataSync(this);

  [DebuggerNonUserCode]
  public CS_ShieldDataSync.Types.ShieldType ShieldType
  {
    get => this.shieldType_;
    set => this.shieldType_ = value;
  }

  [DebuggerNonUserCode]
  public int OwnerNid
  {
    get => this.ownerNid_;
    set => this.ownerNid_ = value;
  }

  [DebuggerNonUserCode]
  public int MaterialType
  {
    get => this.materialType_;
    set => this.materialType_ = value;
  }

  [DebuggerNonUserCode]
  public float CurShield
  {
    get => this.curShield_;
    set => this.curShield_ = value;
  }

  [DebuggerNonUserCode]
  public float MaxShield
  {
    get => this.maxShield_;
    set => this.maxShield_ = value;
  }

  [DebuggerNonUserCode]
  public float Reg
  {
    get => this.reg_;
    set => this.reg_ = value;
  }

  [DebuggerNonUserCode]
  public float DelayTime
  {
    get => this.delayTime_;
    set => this.delayTime_ = value;
  }

  [DebuggerNonUserCode]
  public bool CanStack
  {
    get => this.canStack_;
    set => this.canStack_ = value;
  }

  [DebuggerNonUserCode]
  public bool NotStackMax
  {
    get => this.notStackMax_;
    set => this.notStackMax_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_ShieldDataSync);

  [DebuggerNonUserCode]
  public bool Equals(CS_ShieldDataSync other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ShieldType == other.ShieldType && this.OwnerNid == other.OwnerNid && this.MaterialType == other.MaterialType && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.CurShield, other.CurShield) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.MaxShield, other.MaxShield) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Reg, other.Reg) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.DelayTime, other.DelayTime) && this.CanStack == other.CanStack && this.NotStackMax == other.NotStackMax && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.ShieldType != CS_ShieldDataSync.Types.ShieldType.Normal)
      hashCode1 ^= this.ShieldType.GetHashCode();
    int num1;
    if (this.OwnerNid != 0)
    {
      int num2 = hashCode1;
      num1 = this.OwnerNid;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.MaterialType != 0)
    {
      int num3 = hashCode1;
      num1 = this.MaterialType;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if ((double) this.CurShield != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.CurShield);
    if ((double) this.MaxShield != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.MaxShield);
    if ((double) this.Reg != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Reg);
    if ((double) this.DelayTime != 0.0)
      hashCode1 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.DelayTime);
    bool flag;
    if (this.CanStack)
    {
      int num4 = hashCode1;
      flag = this.CanStack;
      int hashCode4 = flag.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.NotStackMax)
    {
      int num5 = hashCode1;
      flag = this.NotStackMax;
      int hashCode5 = flag.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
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
    if (this.ShieldType != CS_ShieldDataSync.Types.ShieldType.Normal)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.ShieldType);
    }
    if (this.OwnerNid != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.OwnerNid);
    }
    if (this.MaterialType != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.MaterialType);
    }
    if ((double) this.CurShield != 0.0)
    {
      output.WriteRawTag((byte) 37);
      output.WriteFloat(this.CurShield);
    }
    if ((double) this.MaxShield != 0.0)
    {
      output.WriteRawTag((byte) 45);
      output.WriteFloat(this.MaxShield);
    }
    if ((double) this.Reg != 0.0)
    {
      output.WriteRawTag((byte) 53);
      output.WriteFloat(this.Reg);
    }
    if ((double) this.DelayTime != 0.0)
    {
      output.WriteRawTag((byte) 61);
      output.WriteFloat(this.DelayTime);
    }
    if (this.CanStack)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteBool(this.CanStack);
    }
    if (this.NotStackMax)
    {
      output.WriteRawTag((byte) 72);
      output.WriteBool(this.NotStackMax);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ShieldType != CS_ShieldDataSync.Types.ShieldType.Normal)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.ShieldType);
    if (this.OwnerNid != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.OwnerNid);
    if (this.MaterialType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MaterialType);
    if ((double) this.CurShield != 0.0)
      size += 5;
    if ((double) this.MaxShield != 0.0)
      size += 5;
    if ((double) this.Reg != 0.0)
      size += 5;
    if ((double) this.DelayTime != 0.0)
      size += 5;
    if (this.CanStack)
      size += 2;
    if (this.NotStackMax)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_ShieldDataSync other)
  {
    if (other == null)
      return;
    if (other.ShieldType != CS_ShieldDataSync.Types.ShieldType.Normal)
      this.ShieldType = other.ShieldType;
    if (other.OwnerNid != 0)
      this.OwnerNid = other.OwnerNid;
    if (other.MaterialType != 0)
      this.MaterialType = other.MaterialType;
    if ((double) other.CurShield != 0.0)
      this.CurShield = other.CurShield;
    if ((double) other.MaxShield != 0.0)
      this.MaxShield = other.MaxShield;
    if ((double) other.Reg != 0.0)
      this.Reg = other.Reg;
    if ((double) other.DelayTime != 0.0)
      this.DelayTime = other.DelayTime;
    if (other.CanStack)
      this.CanStack = other.CanStack;
    if (other.NotStackMax)
      this.NotStackMax = other.NotStackMax;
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
          this.ShieldType = (CS_ShieldDataSync.Types.ShieldType) input.ReadEnum();
          continue;
        case 16 /*0x10*/:
          this.OwnerNid = input.ReadInt32();
          continue;
        case 24:
          this.MaterialType = input.ReadInt32();
          continue;
        case 37:
          this.CurShield = input.ReadFloat();
          continue;
        case 45:
          this.MaxShield = input.ReadFloat();
          continue;
        case 53:
          this.Reg = input.ReadFloat();
          continue;
        case 61:
          this.DelayTime = input.ReadFloat();
          continue;
        case 64 /*0x40*/:
          this.CanStack = input.ReadBool();
          continue;
        case 72:
          this.NotStackMax = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }

  [DebuggerNonUserCode]
  public static class Types
  {
    public enum ShieldType
    {
      [OriginalName("Normal")] Normal,
      [OriginalName("Limit")] Limit,
      [OriginalName("Safety")] Safety,
    }
  }
}

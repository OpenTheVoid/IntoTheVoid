// Decompiled with JetBrains decompiler
// Type: Protos.CS_BeAttachPointDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_BeAttachPointDamage : 
  IMessage<CS_BeAttachPointDamage>,
  IMessage,
  IEquatable<CS_BeAttachPointDamage>,
  IDeepCloneable<CS_BeAttachPointDamage>
{
  private static readonly MessageParser<CS_BeAttachPointDamage> _parser = new MessageParser<CS_BeAttachPointDamage>((Func<CS_BeAttachPointDamage>) (() => new CS_BeAttachPointDamage()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int PointIdFieldNumber = 2;
  private int pointId_;
  public const int ChangeHpFieldNumber = 3;
  private int changeHp_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_BeAttachPointDamage> Parser => CS_BeAttachPointDamage._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[39];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_BeAttachPointDamage.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_BeAttachPointDamage()
  {
  }

  [DebuggerNonUserCode]
  public CS_BeAttachPointDamage(CS_BeAttachPointDamage other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.pointId_ = other.pointId_;
    this.changeHp_ = other.changeHp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_BeAttachPointDamage Clone() => new CS_BeAttachPointDamage(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int PointId
  {
    get => this.pointId_;
    set => this.pointId_ = value;
  }

  [DebuggerNonUserCode]
  public int ChangeHp
  {
    get => this.changeHp_;
    set => this.changeHp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_BeAttachPointDamage);

  [DebuggerNonUserCode]
  public bool Equals(CS_BeAttachPointDamage other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.PointId == other.PointId && this.ChangeHp == other.ChangeHp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.PointId != 0)
    {
      int num3 = hashCode1;
      num1 = this.PointId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.ChangeHp != 0)
    {
      int num4 = hashCode1;
      num1 = this.ChangeHp;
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
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this.PointId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.PointId);
    }
    if (this.ChangeHp != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.ChangeHp);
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
    if (this.PointId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PointId);
    if (this.ChangeHp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ChangeHp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_BeAttachPointDamage other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.PointId != 0)
      this.PointId = other.PointId;
    if (other.ChangeHp != 0)
      this.ChangeHp = other.ChangeHp;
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
          this.PointId = input.ReadInt32();
          continue;
        case 24:
          this.ChangeHp = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

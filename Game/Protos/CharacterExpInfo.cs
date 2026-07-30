// Decompiled with JetBrains decompiler
// Type: Protos.CharacterExpInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CharacterExpInfo : 
  IMessage<CharacterExpInfo>,
  IMessage,
  IEquatable<CharacterExpInfo>,
  IDeepCloneable<CharacterExpInfo>
{
  private static readonly MessageParser<CharacterExpInfo> _parser = new MessageParser<CharacterExpInfo>((Func<CharacterExpInfo>) (() => new CharacterExpInfo()));
  private UnknownFieldSet _unknownFields;
  public const int CharacterIDFieldNumber = 1;
  private int characterID_;
  public const int FrameSeqIDFieldNumber = 2;
  private int frameSeqID_;
  public const int GainFrameExpFieldNumber = 3;
  private int gainFrameExp_;
  public const int WeaponSeqIDFieldNumber = 4;
  private int weaponSeqID_;
  public const int GainWeaponExpFieldNumber = 5;
  private int gainWeaponExp_;

  [DebuggerNonUserCode]
  public static MessageParser<CharacterExpInfo> Parser => CharacterExpInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[51];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CharacterExpInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public CharacterExpInfo()
  {
  }

  [DebuggerNonUserCode]
  public CharacterExpInfo(CharacterExpInfo other)
    : this()
  {
    this.characterID_ = other.characterID_;
    this.frameSeqID_ = other.frameSeqID_;
    this.gainFrameExp_ = other.gainFrameExp_;
    this.weaponSeqID_ = other.weaponSeqID_;
    this.gainWeaponExp_ = other.gainWeaponExp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CharacterExpInfo Clone() => new CharacterExpInfo(this);

  [DebuggerNonUserCode]
  public int CharacterID
  {
    get => this.characterID_;
    set => this.characterID_ = value;
  }

  [DebuggerNonUserCode]
  public int FrameSeqID
  {
    get => this.frameSeqID_;
    set => this.frameSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int GainFrameExp
  {
    get => this.gainFrameExp_;
    set => this.gainFrameExp_ = value;
  }

  [DebuggerNonUserCode]
  public int WeaponSeqID
  {
    get => this.weaponSeqID_;
    set => this.weaponSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int GainWeaponExp
  {
    get => this.gainWeaponExp_;
    set => this.gainWeaponExp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CharacterExpInfo);

  [DebuggerNonUserCode]
  public bool Equals(CharacterExpInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CharacterID == other.CharacterID && this.FrameSeqID == other.FrameSeqID && this.GainFrameExp == other.GainFrameExp && this.WeaponSeqID == other.WeaponSeqID && this.GainWeaponExp == other.GainWeaponExp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CharacterID != 0)
    {
      int num2 = hashCode1;
      num1 = this.CharacterID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.FrameSeqID != 0)
    {
      int num3 = hashCode1;
      num1 = this.FrameSeqID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.GainFrameExp != 0)
    {
      int num4 = hashCode1;
      num1 = this.GainFrameExp;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.WeaponSeqID != 0)
    {
      int num5 = hashCode1;
      num1 = this.WeaponSeqID;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.GainWeaponExp != 0)
    {
      int num6 = hashCode1;
      num1 = this.GainWeaponExp;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num6 ^ hashCode6;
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
    if (this.CharacterID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CharacterID);
    }
    if (this.FrameSeqID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.FrameSeqID);
    }
    if (this.GainFrameExp != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.GainFrameExp);
    }
    if (this.WeaponSeqID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.WeaponSeqID);
    }
    if (this.GainWeaponExp != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.GainWeaponExp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CharacterID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CharacterID);
    if (this.FrameSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FrameSeqID);
    if (this.GainFrameExp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GainFrameExp);
    if (this.WeaponSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.WeaponSeqID);
    if (this.GainWeaponExp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GainWeaponExp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CharacterExpInfo other)
  {
    if (other == null)
      return;
    if (other.CharacterID != 0)
      this.CharacterID = other.CharacterID;
    if (other.FrameSeqID != 0)
      this.FrameSeqID = other.FrameSeqID;
    if (other.GainFrameExp != 0)
      this.GainFrameExp = other.GainFrameExp;
    if (other.WeaponSeqID != 0)
      this.WeaponSeqID = other.WeaponSeqID;
    if (other.GainWeaponExp != 0)
      this.GainWeaponExp = other.GainWeaponExp;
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
          this.CharacterID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.FrameSeqID = input.ReadInt32();
          continue;
        case 24:
          this.GainFrameExp = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.WeaponSeqID = input.ReadInt32();
          continue;
        case 40:
          this.GainWeaponExp = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

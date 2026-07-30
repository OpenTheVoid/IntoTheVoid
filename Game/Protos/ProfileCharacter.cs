// Decompiled with JetBrains decompiler
// Type: Protos.ProfileCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProfileCharacter : 
  IMessage<ProfileCharacter>,
  IMessage,
  IEquatable<ProfileCharacter>,
  IDeepCloneable<ProfileCharacter>
{
  private static readonly MessageParser<ProfileCharacter> _parser = new MessageParser<ProfileCharacter>((Func<ProfileCharacter>) (() => new ProfileCharacter()));
  private UnknownFieldSet _unknownFields;
  public const int CharacterIDFieldNumber = 1;
  private int characterID_;
  public const int SkinIDFieldNumber = 2;
  private int skinID_;
  public const int WeaponItemIDFieldNumber = 3;
  private int weaponItemID_;
  public const int FrameItemIDFieldNumber = 4;
  private int frameItemID_;

  [DebuggerNonUserCode]
  public static MessageParser<ProfileCharacter> Parser => ProfileCharacter._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProfileCharacter.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProfileCharacter()
  {
  }

  [DebuggerNonUserCode]
  public ProfileCharacter(ProfileCharacter other)
    : this()
  {
    this.characterID_ = other.characterID_;
    this.skinID_ = other.skinID_;
    this.weaponItemID_ = other.weaponItemID_;
    this.frameItemID_ = other.frameItemID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProfileCharacter Clone() => new ProfileCharacter(this);

  [DebuggerNonUserCode]
  public int CharacterID
  {
    get => this.characterID_;
    set => this.characterID_ = value;
  }

  [DebuggerNonUserCode]
  public int SkinID
  {
    get => this.skinID_;
    set => this.skinID_ = value;
  }

  [DebuggerNonUserCode]
  public int WeaponItemID
  {
    get => this.weaponItemID_;
    set => this.weaponItemID_ = value;
  }

  [DebuggerNonUserCode]
  public int FrameItemID
  {
    get => this.frameItemID_;
    set => this.frameItemID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProfileCharacter);

  [DebuggerNonUserCode]
  public bool Equals(ProfileCharacter other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CharacterID == other.CharacterID && this.SkinID == other.SkinID && this.WeaponItemID == other.WeaponItemID && this.FrameItemID == other.FrameItemID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.SkinID != 0)
    {
      int num3 = hashCode1;
      num1 = this.SkinID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.WeaponItemID != 0)
    {
      int num4 = hashCode1;
      num1 = this.WeaponItemID;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.FrameItemID != 0)
    {
      int num5 = hashCode1;
      num1 = this.FrameItemID;
      int hashCode5 = num1.GetHashCode();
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
    if (this.CharacterID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CharacterID);
    }
    if (this.SkinID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SkinID);
    }
    if (this.WeaponItemID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.WeaponItemID);
    }
    if (this.FrameItemID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.FrameItemID);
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
    if (this.SkinID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SkinID);
    if (this.WeaponItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.WeaponItemID);
    if (this.FrameItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FrameItemID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProfileCharacter other)
  {
    if (other == null)
      return;
    if (other.CharacterID != 0)
      this.CharacterID = other.CharacterID;
    if (other.SkinID != 0)
      this.SkinID = other.SkinID;
    if (other.WeaponItemID != 0)
      this.WeaponItemID = other.WeaponItemID;
    if (other.FrameItemID != 0)
      this.FrameItemID = other.FrameItemID;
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
          this.SkinID = input.ReadInt32();
          continue;
        case 24:
          this.WeaponItemID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.FrameItemID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.TeamMemberCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class TeamMemberCharacter : 
  IMessage<TeamMemberCharacter>,
  IMessage,
  IEquatable<TeamMemberCharacter>,
  IDeepCloneable<TeamMemberCharacter>
{
  private static readonly MessageParser<TeamMemberCharacter> _parser = new MessageParser<TeamMemberCharacter>((Func<TeamMemberCharacter>) (() => new TeamMemberCharacter()));
  private UnknownFieldSet _unknownFields;
  public const int CharacterIDFieldNumber = 1;
  private int characterID_;
  public const int FrameItemIDFieldNumber = 2;
  private int frameItemID_;
  public const int FrameRankFieldNumber = 3;
  private int frameRank_;
  public const int WeaponItemIDFieldNumber = 4;
  private int weaponItemID_;
  public const int WeaponRankFieldNumber = 5;
  private int weaponRank_;

  [DebuggerNonUserCode]
  public static MessageParser<TeamMemberCharacter> Parser => TeamMemberCharacter._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TeamMemberCharacter.Descriptor;
  }

  [DebuggerNonUserCode]
  public TeamMemberCharacter()
  {
  }

  [DebuggerNonUserCode]
  public TeamMemberCharacter(TeamMemberCharacter other)
    : this()
  {
    this.characterID_ = other.characterID_;
    this.frameItemID_ = other.frameItemID_;
    this.frameRank_ = other.frameRank_;
    this.weaponItemID_ = other.weaponItemID_;
    this.weaponRank_ = other.weaponRank_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TeamMemberCharacter Clone() => new TeamMemberCharacter(this);

  [DebuggerNonUserCode]
  public int CharacterID
  {
    get => this.characterID_;
    set => this.characterID_ = value;
  }

  [DebuggerNonUserCode]
  public int FrameItemID
  {
    get => this.frameItemID_;
    set => this.frameItemID_ = value;
  }

  [DebuggerNonUserCode]
  public int FrameRank
  {
    get => this.frameRank_;
    set => this.frameRank_ = value;
  }

  [DebuggerNonUserCode]
  public int WeaponItemID
  {
    get => this.weaponItemID_;
    set => this.weaponItemID_ = value;
  }

  [DebuggerNonUserCode]
  public int WeaponRank
  {
    get => this.weaponRank_;
    set => this.weaponRank_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TeamMemberCharacter);

  [DebuggerNonUserCode]
  public bool Equals(TeamMemberCharacter other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CharacterID == other.CharacterID && this.FrameItemID == other.FrameItemID && this.FrameRank == other.FrameRank && this.WeaponItemID == other.WeaponItemID && this.WeaponRank == other.WeaponRank && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.FrameItemID != 0)
    {
      int num3 = hashCode1;
      num1 = this.FrameItemID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.FrameRank != 0)
    {
      int num4 = hashCode1;
      num1 = this.FrameRank;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.WeaponItemID != 0)
    {
      int num5 = hashCode1;
      num1 = this.WeaponItemID;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.WeaponRank != 0)
    {
      int num6 = hashCode1;
      num1 = this.WeaponRank;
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
    if (this.FrameItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.FrameItemID);
    }
    if (this.FrameRank != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.FrameRank);
    }
    if (this.WeaponItemID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.WeaponItemID);
    }
    if (this.WeaponRank != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.WeaponRank);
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
    if (this.FrameItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FrameItemID);
    if (this.FrameRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FrameRank);
    if (this.WeaponItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.WeaponItemID);
    if (this.WeaponRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.WeaponRank);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TeamMemberCharacter other)
  {
    if (other == null)
      return;
    if (other.CharacterID != 0)
      this.CharacterID = other.CharacterID;
    if (other.FrameItemID != 0)
      this.FrameItemID = other.FrameItemID;
    if (other.FrameRank != 0)
      this.FrameRank = other.FrameRank;
    if (other.WeaponItemID != 0)
      this.WeaponItemID = other.WeaponItemID;
    if (other.WeaponRank != 0)
      this.WeaponRank = other.WeaponRank;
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
          this.FrameItemID = input.ReadInt32();
          continue;
        case 24:
          this.FrameRank = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.WeaponItemID = input.ReadInt32();
          continue;
        case 40:
          this.WeaponRank = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.TeamMemberInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class TeamMemberInfo : 
  IMessage<TeamMemberInfo>,
  IMessage,
  IEquatable<TeamMemberInfo>,
  IDeepCloneable<TeamMemberInfo>
{
  private static readonly MessageParser<TeamMemberInfo> _parser = new MessageParser<TeamMemberInfo>((Func<TeamMemberInfo>) (() => new TeamMemberInfo()));
  private UnknownFieldSet _unknownFields;
  public const int TeamIdFieldNumber = 1;
  private long teamId_;
  public const int UIDFieldNumber = 2;
  private string uID_ = "";
  public const int NicknameFieldNumber = 3;
  private string nickname_ = "";
  public const int LevelFieldNumber = 4;
  private int level_;
  public const int JoinTimeFieldNumber = 5;
  private long joinTime_;
  public const int IconFieldNumber = 6;
  private string icon_ = "";
  public const int IconFrameFieldNumber = 7;
  private string iconFrame_ = "";
  public const int MRLevelFieldNumber = 8;
  private int mRLevel_;
  public const int CharacterFieldNumber = 9;
  private TeamMemberCharacter character_;
  public const int Character2FieldNumber = 10;
  private TeamMemberCharacter character2_;
  public const int PetNameFieldNumber = 11;
  private string petName_ = "";
  public const int PetRankFieldNumber = 12;
  private int petRank_;

  [DebuggerNonUserCode]
  public static MessageParser<TeamMemberInfo> Parser => TeamMemberInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TeamMemberInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public TeamMemberInfo()
  {
  }

  [DebuggerNonUserCode]
  public TeamMemberInfo(TeamMemberInfo other)
    : this()
  {
    this.teamId_ = other.teamId_;
    this.uID_ = other.uID_;
    this.nickname_ = other.nickname_;
    this.level_ = other.level_;
    this.joinTime_ = other.joinTime_;
    this.icon_ = other.icon_;
    this.iconFrame_ = other.iconFrame_;
    this.mRLevel_ = other.mRLevel_;
    this.character_ = other.character_ != null ? other.character_.Clone() : (TeamMemberCharacter) null;
    this.character2_ = other.character2_ != null ? other.character2_.Clone() : (TeamMemberCharacter) null;
    this.petName_ = other.petName_;
    this.petRank_ = other.petRank_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TeamMemberInfo Clone() => new TeamMemberInfo(this);

  [DebuggerNonUserCode]
  public long TeamId
  {
    get => this.teamId_;
    set => this.teamId_ = value;
  }

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Nickname
  {
    get => this.nickname_;
    set => this.nickname_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public long JoinTime
  {
    get => this.joinTime_;
    set => this.joinTime_ = value;
  }

  [DebuggerNonUserCode]
  public string Icon
  {
    get => this.icon_;
    set => this.icon_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string IconFrame
  {
    get => this.iconFrame_;
    set => this.iconFrame_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int MRLevel
  {
    get => this.mRLevel_;
    set => this.mRLevel_ = value;
  }

  [DebuggerNonUserCode]
  public TeamMemberCharacter Character
  {
    get => this.character_;
    set => this.character_ = value;
  }

  [DebuggerNonUserCode]
  public TeamMemberCharacter Character2
  {
    get => this.character2_;
    set => this.character2_ = value;
  }

  [DebuggerNonUserCode]
  public string PetName
  {
    get => this.petName_;
    set => this.petName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int PetRank
  {
    get => this.petRank_;
    set => this.petRank_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TeamMemberInfo);

  [DebuggerNonUserCode]
  public bool Equals(TeamMemberInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TeamId == other.TeamId && !(this.UID != other.UID) && !(this.Nickname != other.Nickname) && this.Level == other.Level && this.JoinTime == other.JoinTime && !(this.Icon != other.Icon) && !(this.IconFrame != other.IconFrame) && this.MRLevel == other.MRLevel && object.Equals((object) this.Character, (object) other.Character) && object.Equals((object) this.Character2, (object) other.Character2) && !(this.PetName != other.PetName) && this.PetRank == other.PetRank && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    long num1;
    if (this.TeamId != 0L)
    {
      int num2 = hashCode1;
      num1 = this.TeamId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.UID.Length != 0)
      hashCode1 ^= this.UID.GetHashCode();
    if (this.Nickname.Length != 0)
      hashCode1 ^= this.Nickname.GetHashCode();
    int num3;
    if (this.Level != 0)
    {
      int num4 = hashCode1;
      num3 = this.Level;
      int hashCode3 = num3.GetHashCode();
      hashCode1 = num4 ^ hashCode3;
    }
    if (this.JoinTime != 0L)
    {
      int num5 = hashCode1;
      num1 = this.JoinTime;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode4;
    }
    if (this.Icon.Length != 0)
      hashCode1 ^= this.Icon.GetHashCode();
    if (this.IconFrame.Length != 0)
      hashCode1 ^= this.IconFrame.GetHashCode();
    if (this.MRLevel != 0)
    {
      int num6 = hashCode1;
      num3 = this.MRLevel;
      int hashCode5 = num3.GetHashCode();
      hashCode1 = num6 ^ hashCode5;
    }
    if (this.character_ != null)
      hashCode1 ^= this.Character.GetHashCode();
    if (this.character2_ != null)
      hashCode1 ^= this.Character2.GetHashCode();
    if (this.PetName.Length != 0)
      hashCode1 ^= this.PetName.GetHashCode();
    if (this.PetRank != 0)
    {
      int num7 = hashCode1;
      num3 = this.PetRank;
      int hashCode6 = num3.GetHashCode();
      hashCode1 = num7 ^ hashCode6;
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
    if (this.TeamId != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.TeamId);
    }
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.UID);
    }
    if (this.Nickname.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Nickname);
    }
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Level);
    }
    if (this.JoinTime != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.JoinTime);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 50);
      output.WriteString(this.Icon);
    }
    if (this.IconFrame.Length != 0)
    {
      output.WriteRawTag((byte) 58);
      output.WriteString(this.IconFrame);
    }
    if (this.MRLevel != 0)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt32(this.MRLevel);
    }
    if (this.character_ != null)
    {
      output.WriteRawTag((byte) 74);
      output.WriteMessage((IMessage) this.Character);
    }
    if (this.character2_ != null)
    {
      output.WriteRawTag((byte) 82);
      output.WriteMessage((IMessage) this.Character2);
    }
    if (this.PetName.Length != 0)
    {
      output.WriteRawTag((byte) 90);
      output.WriteString(this.PetName);
    }
    if (this.PetRank != 0)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteInt32(this.PetRank);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TeamId != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TeamId);
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.Nickname.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Nickname);
    if (this.Level != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.JoinTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.JoinTime);
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.IconFrame.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this.MRLevel != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MRLevel);
    if (this.character_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Character);
    if (this.character2_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Character2);
    if (this.PetName.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PetName);
    if (this.PetRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PetRank);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TeamMemberInfo other)
  {
    if (other == null)
      return;
    if (other.TeamId != 0L)
      this.TeamId = other.TeamId;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.JoinTime != 0L)
      this.JoinTime = other.JoinTime;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.IconFrame.Length != 0)
      this.IconFrame = other.IconFrame;
    if (other.MRLevel != 0)
      this.MRLevel = other.MRLevel;
    if (other.character_ != null)
    {
      if (this.character_ == null)
        this.Character = new TeamMemberCharacter();
      this.Character.MergeFrom(other.Character);
    }
    if (other.character2_ != null)
    {
      if (this.character2_ == null)
        this.Character2 = new TeamMemberCharacter();
      this.Character2.MergeFrom(other.Character2);
    }
    if (other.PetName.Length != 0)
      this.PetName = other.PetName;
    if (other.PetRank != 0)
      this.PetRank = other.PetRank;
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
          this.TeamId = input.ReadInt64();
          continue;
        case 18:
          this.UID = input.ReadString();
          continue;
        case 26:
          this.Nickname = input.ReadString();
          continue;
        case 32 /*0x20*/:
          this.Level = input.ReadInt32();
          continue;
        case 40:
          this.JoinTime = input.ReadInt64();
          continue;
        case 50:
          this.Icon = input.ReadString();
          continue;
        case 58:
          this.IconFrame = input.ReadString();
          continue;
        case 64 /*0x40*/:
          this.MRLevel = input.ReadInt32();
          continue;
        case 74:
          if (this.character_ == null)
            this.Character = new TeamMemberCharacter();
          input.ReadMessage((IMessage) this.Character);
          continue;
        case 82:
          if (this.character2_ == null)
            this.Character2 = new TeamMemberCharacter();
          input.ReadMessage((IMessage) this.Character2);
          continue;
        case 90:
          this.PetName = input.ReadString();
          continue;
        case 96 /*0x60*/:
          this.PetRank = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

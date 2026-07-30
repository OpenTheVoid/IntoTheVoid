// Decompiled with JetBrains decompiler
// Type: Protos.GetProfileResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetProfileResponse : 
  IMessage<GetProfileResponse>,
  IMessage,
  IEquatable<GetProfileResponse>,
  IDeepCloneable<GetProfileResponse>
{
  private static readonly MessageParser<GetProfileResponse> _parser = new MessageParser<GetProfileResponse>((Func<GetProfileResponse>) (() => new GetProfileResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int MRFieldNumber = 2;
  private int mR_;
  public const int ExpFieldNumber = 3;
  private int exp_;
  public const int NicknameFieldNumber = 4;
  private string nickname_ = "";
  public const int EquipmentCountFieldNumber = 5;
  private int equipmentCount_;
  public const int ModCountFieldNumber = 6;
  private int modCount_;
  public const int AvatarIDFieldNumber = 7;
  private int avatarID_;
  public const int AvatarFrameIDFieldNumber = 8;
  private int avatarFrameID_;
  public const int ProfileCharacterFieldNumber = 9;
  private ProfileCharacter profileCharacter_;
  public const int IntroduceFieldNumber = 10;
  private string introduce_ = "";
  public const int IconFieldNumber = 11;
  private string icon_ = "";
  public const int IconFrameFieldNumber = 12;
  private string iconFrame_ = "";
  public const int ThemeFieldNumber = 13;
  private string theme_ = "";
  public const int RRFieldNumber = 14;
  private int rR_;
  public const int GuildIDFieldNumber = 15;
  private int guildID_;
  public const int GuildNameFieldNumber = 16 /*0x10*/;
  private string guildName_ = "";
  public const int TeamMemberCountFieldNumber = 17;
  private int teamMemberCount_;
  public const int PositionFieldNumber = 18;
  private int position_;
  public const int TitleFieldNumber = 19;
  private string title_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<GetProfileResponse> Parser => GetProfileResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetProfileResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetProfileResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetProfileResponse(GetProfileResponse other)
    : this()
  {
    this.uID_ = other.uID_;
    this.mR_ = other.mR_;
    this.exp_ = other.exp_;
    this.nickname_ = other.nickname_;
    this.equipmentCount_ = other.equipmentCount_;
    this.modCount_ = other.modCount_;
    this.avatarID_ = other.avatarID_;
    this.avatarFrameID_ = other.avatarFrameID_;
    this.profileCharacter_ = other.profileCharacter_ != null ? other.profileCharacter_.Clone() : (ProfileCharacter) null;
    this.introduce_ = other.introduce_;
    this.icon_ = other.icon_;
    this.iconFrame_ = other.iconFrame_;
    this.theme_ = other.theme_;
    this.rR_ = other.rR_;
    this.guildID_ = other.guildID_;
    this.guildName_ = other.guildName_;
    this.teamMemberCount_ = other.teamMemberCount_;
    this.position_ = other.position_;
    this.title_ = other.title_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetProfileResponse Clone() => new GetProfileResponse(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int MR
  {
    get => this.mR_;
    set => this.mR_ = value;
  }

  [DebuggerNonUserCode]
  public int Exp
  {
    get => this.exp_;
    set => this.exp_ = value;
  }

  [DebuggerNonUserCode]
  public string Nickname
  {
    get => this.nickname_;
    set => this.nickname_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int EquipmentCount
  {
    get => this.equipmentCount_;
    set => this.equipmentCount_ = value;
  }

  [DebuggerNonUserCode]
  public int ModCount
  {
    get => this.modCount_;
    set => this.modCount_ = value;
  }

  [DebuggerNonUserCode]
  public int AvatarID
  {
    get => this.avatarID_;
    set => this.avatarID_ = value;
  }

  [DebuggerNonUserCode]
  public int AvatarFrameID
  {
    get => this.avatarFrameID_;
    set => this.avatarFrameID_ = value;
  }

  [DebuggerNonUserCode]
  public ProfileCharacter ProfileCharacter
  {
    get => this.profileCharacter_;
    set => this.profileCharacter_ = value;
  }

  [DebuggerNonUserCode]
  public string Introduce
  {
    get => this.introduce_;
    set => this.introduce_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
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
  public string Theme
  {
    get => this.theme_;
    set => this.theme_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int RR
  {
    get => this.rR_;
    set => this.rR_ = value;
  }

  [DebuggerNonUserCode]
  public int GuildID
  {
    get => this.guildID_;
    set => this.guildID_ = value;
  }

  [DebuggerNonUserCode]
  public string GuildName
  {
    get => this.guildName_;
    set => this.guildName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int TeamMemberCount
  {
    get => this.teamMemberCount_;
    set => this.teamMemberCount_ = value;
  }

  [DebuggerNonUserCode]
  public int Position
  {
    get => this.position_;
    set => this.position_ = value;
  }

  [DebuggerNonUserCode]
  public string Title
  {
    get => this.title_;
    set => this.title_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetProfileResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetProfileResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.MR == other.MR && this.Exp == other.Exp && !(this.Nickname != other.Nickname) && this.EquipmentCount == other.EquipmentCount && this.ModCount == other.ModCount && this.AvatarID == other.AvatarID && this.AvatarFrameID == other.AvatarFrameID && object.Equals((object) this.ProfileCharacter, (object) other.ProfileCharacter) && !(this.Introduce != other.Introduce) && !(this.Icon != other.Icon) && !(this.IconFrame != other.IconFrame) && !(this.Theme != other.Theme) && this.RR == other.RR && this.GuildID == other.GuildID && !(this.GuildName != other.GuildName) && this.TeamMemberCount == other.TeamMemberCount && this.Position == other.Position && !(this.Title != other.Title) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.MR != 0)
      hashCode ^= this.MR.GetHashCode();
    if (this.Exp != 0)
      hashCode ^= this.Exp.GetHashCode();
    if (this.Nickname.Length != 0)
      hashCode ^= this.Nickname.GetHashCode();
    if (this.EquipmentCount != 0)
      hashCode ^= this.EquipmentCount.GetHashCode();
    if (this.ModCount != 0)
      hashCode ^= this.ModCount.GetHashCode();
    if (this.AvatarID != 0)
      hashCode ^= this.AvatarID.GetHashCode();
    if (this.AvatarFrameID != 0)
      hashCode ^= this.AvatarFrameID.GetHashCode();
    if (this.profileCharacter_ != null)
      hashCode ^= this.ProfileCharacter.GetHashCode();
    if (this.Introduce.Length != 0)
      hashCode ^= this.Introduce.GetHashCode();
    if (this.Icon.Length != 0)
      hashCode ^= this.Icon.GetHashCode();
    if (this.IconFrame.Length != 0)
      hashCode ^= this.IconFrame.GetHashCode();
    if (this.Theme.Length != 0)
      hashCode ^= this.Theme.GetHashCode();
    if (this.RR != 0)
      hashCode ^= this.RR.GetHashCode();
    if (this.GuildID != 0)
      hashCode ^= this.GuildID.GetHashCode();
    if (this.GuildName.Length != 0)
      hashCode ^= this.GuildName.GetHashCode();
    if (this.TeamMemberCount != 0)
      hashCode ^= this.TeamMemberCount.GetHashCode();
    if (this.Position != 0)
      hashCode ^= this.Position.GetHashCode();
    if (this.Title.Length != 0)
      hashCode ^= this.Title.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.UID);
    }
    if (this.MR != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.MR);
    }
    if (this.Exp != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Exp);
    }
    if (this.Nickname.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.Nickname);
    }
    if (this.EquipmentCount != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.EquipmentCount);
    }
    if (this.ModCount != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.ModCount);
    }
    if (this.AvatarID != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.AvatarID);
    }
    if (this.AvatarFrameID != 0)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt32(this.AvatarFrameID);
    }
    if (this.profileCharacter_ != null)
    {
      output.WriteRawTag((byte) 74);
      output.WriteMessage((IMessage) this.ProfileCharacter);
    }
    if (this.Introduce.Length != 0)
    {
      output.WriteRawTag((byte) 82);
      output.WriteString(this.Introduce);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 90);
      output.WriteString(this.Icon);
    }
    if (this.IconFrame.Length != 0)
    {
      output.WriteRawTag((byte) 98);
      output.WriteString(this.IconFrame);
    }
    if (this.Theme.Length != 0)
    {
      output.WriteRawTag((byte) 106);
      output.WriteString(this.Theme);
    }
    if (this.RR != 0)
    {
      output.WriteRawTag((byte) 112 /*0x70*/);
      output.WriteInt32(this.RR);
    }
    if (this.GuildID != 0)
    {
      output.WriteRawTag((byte) 120);
      output.WriteInt32(this.GuildID);
    }
    if (this.GuildName.Length != 0)
    {
      output.WriteRawTag((byte) 130, (byte) 1);
      output.WriteString(this.GuildName);
    }
    if (this.TeamMemberCount != 0)
    {
      output.WriteRawTag((byte) 136, (byte) 1);
      output.WriteInt32(this.TeamMemberCount);
    }
    if (this.Position != 0)
    {
      output.WriteRawTag((byte) 144 /*0x90*/, (byte) 1);
      output.WriteInt32(this.Position);
    }
    if (this.Title.Length != 0)
    {
      output.WriteRawTag((byte) 154, (byte) 1);
      output.WriteString(this.Title);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.MR != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MR);
    if (this.Exp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Exp);
    if (this.Nickname.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Nickname);
    if (this.EquipmentCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EquipmentCount);
    if (this.ModCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ModCount);
    if (this.AvatarID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AvatarID);
    if (this.AvatarFrameID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AvatarFrameID);
    if (this.profileCharacter_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ProfileCharacter);
    if (this.Introduce.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Introduce);
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.IconFrame.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this.Theme.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Theme);
    if (this.RR != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RR);
    if (this.GuildID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GuildID);
    if (this.GuildName.Length != 0)
      size += 2 + CodedOutputStream.ComputeStringSize(this.GuildName);
    if (this.TeamMemberCount != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.TeamMemberCount);
    if (this.Position != 0)
      size += 2 + CodedOutputStream.ComputeInt32Size(this.Position);
    if (this.Title.Length != 0)
      size += 2 + CodedOutputStream.ComputeStringSize(this.Title);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetProfileResponse other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.MR != 0)
      this.MR = other.MR;
    if (other.Exp != 0)
      this.Exp = other.Exp;
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
    if (other.EquipmentCount != 0)
      this.EquipmentCount = other.EquipmentCount;
    if (other.ModCount != 0)
      this.ModCount = other.ModCount;
    if (other.AvatarID != 0)
      this.AvatarID = other.AvatarID;
    if (other.AvatarFrameID != 0)
      this.AvatarFrameID = other.AvatarFrameID;
    if (other.profileCharacter_ != null)
    {
      if (this.profileCharacter_ == null)
        this.ProfileCharacter = new ProfileCharacter();
      this.ProfileCharacter.MergeFrom(other.ProfileCharacter);
    }
    if (other.Introduce.Length != 0)
      this.Introduce = other.Introduce;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.IconFrame.Length != 0)
      this.IconFrame = other.IconFrame;
    if (other.Theme.Length != 0)
      this.Theme = other.Theme;
    if (other.RR != 0)
      this.RR = other.RR;
    if (other.GuildID != 0)
      this.GuildID = other.GuildID;
    if (other.GuildName.Length != 0)
      this.GuildName = other.GuildName;
    if (other.TeamMemberCount != 0)
      this.TeamMemberCount = other.TeamMemberCount;
    if (other.Position != 0)
      this.Position = other.Position;
    if (other.Title.Length != 0)
      this.Title = other.Title;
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
        case 10:
          this.UID = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.MR = input.ReadInt32();
          continue;
        case 24:
          this.Exp = input.ReadInt32();
          continue;
        case 34:
          this.Nickname = input.ReadString();
          continue;
        case 40:
          this.EquipmentCount = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.ModCount = input.ReadInt32();
          continue;
        case 56:
          this.AvatarID = input.ReadInt32();
          continue;
        case 64 /*0x40*/:
          this.AvatarFrameID = input.ReadInt32();
          continue;
        case 74:
          if (this.profileCharacter_ == null)
            this.ProfileCharacter = new ProfileCharacter();
          input.ReadMessage((IMessage) this.ProfileCharacter);
          continue;
        case 82:
          this.Introduce = input.ReadString();
          continue;
        case 90:
          this.Icon = input.ReadString();
          continue;
        case 98:
          this.IconFrame = input.ReadString();
          continue;
        case 106:
          this.Theme = input.ReadString();
          continue;
        case 112 /*0x70*/:
          this.RR = input.ReadInt32();
          continue;
        case 120:
          this.GuildID = input.ReadInt32();
          continue;
        case 130:
          this.GuildName = input.ReadString();
          continue;
        case 136:
          this.TeamMemberCount = input.ReadInt32();
          continue;
        case 144 /*0x90*/:
          this.Position = input.ReadInt32();
          continue;
        case 154:
          this.Title = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

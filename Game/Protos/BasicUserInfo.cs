// Decompiled with JetBrains decompiler
// Type: Protos.BasicUserInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BasicUserInfo : 
  IMessage<BasicUserInfo>,
  IMessage,
  IEquatable<BasicUserInfo>,
  IDeepCloneable<BasicUserInfo>
{
  private static readonly MessageParser<BasicUserInfo> _parser = new MessageParser<BasicUserInfo>((Func<BasicUserInfo>) (() => new BasicUserInfo()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int NicknameFieldNumber = 2;
  private string nickname_ = "";
  public const int AvatarIDFieldNumber = 3;
  private int avatarID_;
  public const int AvatarFrameIDFieldNumber = 4;
  private int avatarFrameID_;
  public const int LastLogoutTimestampFieldNumber = 5;
  private long lastLogoutTimestamp_;
  public const int RoadsRankFieldNumber = 6;
  private int roadsRank_;
  public const int IconFieldNumber = 7;
  private string icon_ = "";
  public const int IconFrameFieldNumber = 8;
  private string iconFrame_ = "";
  public const int IsInBlackFieldNumber = 9;
  private bool isInBlack_;
  public const int MRLevelFieldNumber = 10;
  private int mRLevel_;
  public const int InGameLevelFieldNumber = 11;
  private int inGameLevel_;
  public const int TeamMemberNumFieldNumber = 12;
  private int teamMemberNum_;
  public const int TitleFieldNumber = 13;
  private string title_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<BasicUserInfo> Parser => BasicUserInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BasicUserInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public BasicUserInfo()
  {
  }

  [DebuggerNonUserCode]
  public BasicUserInfo(BasicUserInfo other)
    : this()
  {
    this.uID_ = other.uID_;
    this.nickname_ = other.nickname_;
    this.avatarID_ = other.avatarID_;
    this.avatarFrameID_ = other.avatarFrameID_;
    this.lastLogoutTimestamp_ = other.lastLogoutTimestamp_;
    this.roadsRank_ = other.roadsRank_;
    this.icon_ = other.icon_;
    this.iconFrame_ = other.iconFrame_;
    this.isInBlack_ = other.isInBlack_;
    this.mRLevel_ = other.mRLevel_;
    this.inGameLevel_ = other.inGameLevel_;
    this.teamMemberNum_ = other.teamMemberNum_;
    this.title_ = other.title_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BasicUserInfo Clone() => new BasicUserInfo(this);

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
  public long LastLogoutTimestamp
  {
    get => this.lastLogoutTimestamp_;
    set => this.lastLogoutTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public int RoadsRank
  {
    get => this.roadsRank_;
    set => this.roadsRank_ = value;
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
  public bool IsInBlack
  {
    get => this.isInBlack_;
    set => this.isInBlack_ = value;
  }

  [DebuggerNonUserCode]
  public int MRLevel
  {
    get => this.mRLevel_;
    set => this.mRLevel_ = value;
  }

  [DebuggerNonUserCode]
  public int InGameLevel
  {
    get => this.inGameLevel_;
    set => this.inGameLevel_ = value;
  }

  [DebuggerNonUserCode]
  public int TeamMemberNum
  {
    get => this.teamMemberNum_;
    set => this.teamMemberNum_ = value;
  }

  [DebuggerNonUserCode]
  public string Title
  {
    get => this.title_;
    set => this.title_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BasicUserInfo);

  [DebuggerNonUserCode]
  public bool Equals(BasicUserInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && !(this.Nickname != other.Nickname) && this.AvatarID == other.AvatarID && this.AvatarFrameID == other.AvatarFrameID && this.LastLogoutTimestamp == other.LastLogoutTimestamp && this.RoadsRank == other.RoadsRank && !(this.Icon != other.Icon) && !(this.IconFrame != other.IconFrame) && this.IsInBlack == other.IsInBlack && this.MRLevel == other.MRLevel && this.InGameLevel == other.InGameLevel && this.TeamMemberNum == other.TeamMemberNum && !(this.Title != other.Title) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.Nickname.Length != 0)
      hashCode ^= this.Nickname.GetHashCode();
    if (this.AvatarID != 0)
      hashCode ^= this.AvatarID.GetHashCode();
    if (this.AvatarFrameID != 0)
      hashCode ^= this.AvatarFrameID.GetHashCode();
    if (this.LastLogoutTimestamp != 0L)
      hashCode ^= this.LastLogoutTimestamp.GetHashCode();
    if (this.RoadsRank != 0)
      hashCode ^= this.RoadsRank.GetHashCode();
    if (this.Icon.Length != 0)
      hashCode ^= this.Icon.GetHashCode();
    if (this.IconFrame.Length != 0)
      hashCode ^= this.IconFrame.GetHashCode();
    if (this.IsInBlack)
      hashCode ^= this.IsInBlack.GetHashCode();
    if (this.MRLevel != 0)
      hashCode ^= this.MRLevel.GetHashCode();
    if (this.InGameLevel != 0)
      hashCode ^= this.InGameLevel.GetHashCode();
    if (this.TeamMemberNum != 0)
      hashCode ^= this.TeamMemberNum.GetHashCode();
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
    if (this.Nickname.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Nickname);
    }
    if (this.AvatarID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.AvatarID);
    }
    if (this.AvatarFrameID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.AvatarFrameID);
    }
    if (this.LastLogoutTimestamp != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.LastLogoutTimestamp);
    }
    if (this.RoadsRank != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.RoadsRank);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 58);
      output.WriteString(this.Icon);
    }
    if (this.IconFrame.Length != 0)
    {
      output.WriteRawTag((byte) 66);
      output.WriteString(this.IconFrame);
    }
    if (this.IsInBlack)
    {
      output.WriteRawTag((byte) 72);
      output.WriteBool(this.IsInBlack);
    }
    if (this.MRLevel != 0)
    {
      output.WriteRawTag((byte) 80 /*0x50*/);
      output.WriteInt32(this.MRLevel);
    }
    if (this.InGameLevel != 0)
    {
      output.WriteRawTag((byte) 88);
      output.WriteInt32(this.InGameLevel);
    }
    if (this.TeamMemberNum != 0)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteInt32(this.TeamMemberNum);
    }
    if (this.Title.Length != 0)
    {
      output.WriteRawTag((byte) 106);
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
    if (this.Nickname.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Nickname);
    if (this.AvatarID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AvatarID);
    if (this.AvatarFrameID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AvatarFrameID);
    if (this.LastLogoutTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.LastLogoutTimestamp);
    if (this.RoadsRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RoadsRank);
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.IconFrame.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this.IsInBlack)
      size += 2;
    if (this.MRLevel != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MRLevel);
    if (this.InGameLevel != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.InGameLevel);
    if (this.TeamMemberNum != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TeamMemberNum);
    if (this.Title.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Title);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BasicUserInfo other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
    if (other.AvatarID != 0)
      this.AvatarID = other.AvatarID;
    if (other.AvatarFrameID != 0)
      this.AvatarFrameID = other.AvatarFrameID;
    if (other.LastLogoutTimestamp != 0L)
      this.LastLogoutTimestamp = other.LastLogoutTimestamp;
    if (other.RoadsRank != 0)
      this.RoadsRank = other.RoadsRank;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.IconFrame.Length != 0)
      this.IconFrame = other.IconFrame;
    if (other.IsInBlack)
      this.IsInBlack = other.IsInBlack;
    if (other.MRLevel != 0)
      this.MRLevel = other.MRLevel;
    if (other.InGameLevel != 0)
      this.InGameLevel = other.InGameLevel;
    if (other.TeamMemberNum != 0)
      this.TeamMemberNum = other.TeamMemberNum;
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
        case 18:
          this.Nickname = input.ReadString();
          continue;
        case 24:
          this.AvatarID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.AvatarFrameID = input.ReadInt32();
          continue;
        case 40:
          this.LastLogoutTimestamp = input.ReadInt64();
          continue;
        case 48 /*0x30*/:
          this.RoadsRank = input.ReadInt32();
          continue;
        case 58:
          this.Icon = input.ReadString();
          continue;
        case 66:
          this.IconFrame = input.ReadString();
          continue;
        case 72:
          this.IsInBlack = input.ReadBool();
          continue;
        case 80 /*0x50*/:
          this.MRLevel = input.ReadInt32();
          continue;
        case 88:
          this.InGameLevel = input.ReadInt32();
          continue;
        case 96 /*0x60*/:
          this.TeamMemberNum = input.ReadInt32();
          continue;
        case 106:
          this.Title = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

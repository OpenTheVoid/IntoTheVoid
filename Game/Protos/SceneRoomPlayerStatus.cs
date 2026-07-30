// Decompiled with JetBrains decompiler
// Type: Protos.SceneRoomPlayerStatus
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

public sealed class SceneRoomPlayerStatus : 
  IMessage<SceneRoomPlayerStatus>,
  IMessage,
  IEquatable<SceneRoomPlayerStatus>,
  IDeepCloneable<SceneRoomPlayerStatus>
{
  private static readonly MessageParser<SceneRoomPlayerStatus> _parser = new MessageParser<SceneRoomPlayerStatus>((Func<SceneRoomPlayerStatus>) (() => new SceneRoomPlayerStatus()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int CharacterIDFieldNumber = 2;
  private int characterID_;
  public const int FrameFieldNumber = 3;
  private FrameS frame_;
  public const int WeaponFieldNumber = 4;
  private WeaponS weapon_;
  public const int PlayerPosFieldNumber = 5;
  private PlayerPosition playerPos_;
  public const int NicknameFieldNumber = 6;
  private string nickname_ = "";
  public const int GuildNameFieldNumber = 7;
  private string guildName_ = "";
  public const int IconFieldNumber = 8;
  private string icon_ = "";
  public const int IconFrameFieldNumber = 9;
  private string iconFrame_ = "";
  public const int RRLevelFieldNumber = 10;
  private int rRLevel_;
  public const int MRLevelFieldNumber = 11;
  private int mRLevel_;
  public const int CharacterID2FieldNumber = 12;
  private int characterID2_;
  public const int Frame2FieldNumber = 13;
  private FrameS frame2_;
  public const int Weapon2FieldNumber = 14;
  private WeaponS weapon2_;
  public const int TitleFieldNumber = 15;
  private string title_ = "";
  public const int PetFieldNumber = 16 /*0x10*/;
  private PetS pet_;
  public const int MechaArrFieldNumber = 17;
  private static readonly FieldCodec<MechaS> _repeated_mechaArr_codec = FieldCodec.ForMessage<MechaS>(138U, MechaS.Parser);
  private readonly RepeatedField<MechaS> mechaArr_ = new RepeatedField<MechaS>();

  [DebuggerNonUserCode]
  public static MessageParser<SceneRoomPlayerStatus> Parser => SceneRoomPlayerStatus._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[79];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneRoomPlayerStatus.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerStatus()
  {
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerStatus(SceneRoomPlayerStatus other)
    : this()
  {
    this.uID_ = other.uID_;
    this.characterID_ = other.characterID_;
    this.frame_ = other.frame_ != null ? other.frame_.Clone() : (FrameS) null;
    this.weapon_ = other.weapon_ != null ? other.weapon_.Clone() : (WeaponS) null;
    this.playerPos_ = other.playerPos_ != null ? other.playerPos_.Clone() : (PlayerPosition) null;
    this.nickname_ = other.nickname_;
    this.guildName_ = other.guildName_;
    this.icon_ = other.icon_;
    this.iconFrame_ = other.iconFrame_;
    this.rRLevel_ = other.rRLevel_;
    this.mRLevel_ = other.mRLevel_;
    this.characterID2_ = other.characterID2_;
    this.frame2_ = other.frame2_ != null ? other.frame2_.Clone() : (FrameS) null;
    this.weapon2_ = other.weapon2_ != null ? other.weapon2_.Clone() : (WeaponS) null;
    this.title_ = other.title_;
    this.pet_ = other.pet_ != null ? other.pet_.Clone() : (PetS) null;
    this.mechaArr_ = other.mechaArr_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerStatus Clone() => new SceneRoomPlayerStatus(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int CharacterID
  {
    get => this.characterID_;
    set => this.characterID_ = value;
  }

  [DebuggerNonUserCode]
  public FrameS Frame
  {
    get => this.frame_;
    set => this.frame_ = value;
  }

  [DebuggerNonUserCode]
  public WeaponS Weapon
  {
    get => this.weapon_;
    set => this.weapon_ = value;
  }

  [DebuggerNonUserCode]
  public PlayerPosition PlayerPos
  {
    get => this.playerPos_;
    set => this.playerPos_ = value;
  }

  [DebuggerNonUserCode]
  public string Nickname
  {
    get => this.nickname_;
    set => this.nickname_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string GuildName
  {
    get => this.guildName_;
    set => this.guildName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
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
  public int RRLevel
  {
    get => this.rRLevel_;
    set => this.rRLevel_ = value;
  }

  [DebuggerNonUserCode]
  public int MRLevel
  {
    get => this.mRLevel_;
    set => this.mRLevel_ = value;
  }

  [DebuggerNonUserCode]
  public int CharacterID2
  {
    get => this.characterID2_;
    set => this.characterID2_ = value;
  }

  [DebuggerNonUserCode]
  public FrameS Frame2
  {
    get => this.frame2_;
    set => this.frame2_ = value;
  }

  [DebuggerNonUserCode]
  public WeaponS Weapon2
  {
    get => this.weapon2_;
    set => this.weapon2_ = value;
  }

  [DebuggerNonUserCode]
  public string Title
  {
    get => this.title_;
    set => this.title_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public PetS Pet
  {
    get => this.pet_;
    set => this.pet_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<MechaS> MechaArr => this.mechaArr_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneRoomPlayerStatus);

  [DebuggerNonUserCode]
  public bool Equals(SceneRoomPlayerStatus other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.CharacterID == other.CharacterID && object.Equals((object) this.Frame, (object) other.Frame) && object.Equals((object) this.Weapon, (object) other.Weapon) && object.Equals((object) this.PlayerPos, (object) other.PlayerPos) && !(this.Nickname != other.Nickname) && !(this.GuildName != other.GuildName) && !(this.Icon != other.Icon) && !(this.IconFrame != other.IconFrame) && this.RRLevel == other.RRLevel && this.MRLevel == other.MRLevel && this.CharacterID2 == other.CharacterID2 && object.Equals((object) this.Frame2, (object) other.Frame2) && object.Equals((object) this.Weapon2, (object) other.Weapon2) && !(this.Title != other.Title) && object.Equals((object) this.Pet, (object) other.Pet) && this.mechaArr_.Equals(other.mechaArr_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.UID.Length != 0)
      num ^= this.UID.GetHashCode();
    if (this.CharacterID != 0)
      num ^= this.CharacterID.GetHashCode();
    if (this.frame_ != null)
      num ^= this.Frame.GetHashCode();
    if (this.weapon_ != null)
      num ^= this.Weapon.GetHashCode();
    if (this.playerPos_ != null)
      num ^= this.PlayerPos.GetHashCode();
    if (this.Nickname.Length != 0)
      num ^= this.Nickname.GetHashCode();
    if (this.GuildName.Length != 0)
      num ^= this.GuildName.GetHashCode();
    if (this.Icon.Length != 0)
      num ^= this.Icon.GetHashCode();
    if (this.IconFrame.Length != 0)
      num ^= this.IconFrame.GetHashCode();
    if (this.RRLevel != 0)
      num ^= this.RRLevel.GetHashCode();
    if (this.MRLevel != 0)
      num ^= this.MRLevel.GetHashCode();
    if (this.CharacterID2 != 0)
      num ^= this.CharacterID2.GetHashCode();
    if (this.frame2_ != null)
      num ^= this.Frame2.GetHashCode();
    if (this.weapon2_ != null)
      num ^= this.Weapon2.GetHashCode();
    if (this.Title.Length != 0)
      num ^= this.Title.GetHashCode();
    if (this.pet_ != null)
      num ^= this.Pet.GetHashCode();
    int hashCode = num ^ this.mechaArr_.GetHashCode();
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
    if (this.CharacterID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CharacterID);
    }
    if (this.frame_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Frame);
    }
    if (this.weapon_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.Weapon);
    }
    if (this.playerPos_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.PlayerPos);
    }
    if (this.Nickname.Length != 0)
    {
      output.WriteRawTag((byte) 50);
      output.WriteString(this.Nickname);
    }
    if (this.GuildName.Length != 0)
    {
      output.WriteRawTag((byte) 58);
      output.WriteString(this.GuildName);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 66);
      output.WriteString(this.Icon);
    }
    if (this.IconFrame.Length != 0)
    {
      output.WriteRawTag((byte) 74);
      output.WriteString(this.IconFrame);
    }
    if (this.RRLevel != 0)
    {
      output.WriteRawTag((byte) 80 /*0x50*/);
      output.WriteInt32(this.RRLevel);
    }
    if (this.MRLevel != 0)
    {
      output.WriteRawTag((byte) 88);
      output.WriteInt32(this.MRLevel);
    }
    if (this.CharacterID2 != 0)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteInt32(this.CharacterID2);
    }
    if (this.frame2_ != null)
    {
      output.WriteRawTag((byte) 106);
      output.WriteMessage((IMessage) this.Frame2);
    }
    if (this.weapon2_ != null)
    {
      output.WriteRawTag((byte) 114);
      output.WriteMessage((IMessage) this.Weapon2);
    }
    if (this.Title.Length != 0)
    {
      output.WriteRawTag((byte) 122);
      output.WriteString(this.Title);
    }
    if (this.pet_ != null)
    {
      output.WriteRawTag((byte) 130, (byte) 1);
      output.WriteMessage((IMessage) this.Pet);
    }
    this.mechaArr_.WriteTo(output, SceneRoomPlayerStatus._repeated_mechaArr_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.UID.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.CharacterID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CharacterID);
    if (this.frame_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Frame);
    if (this.weapon_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Weapon);
    if (this.playerPos_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PlayerPos);
    if (this.Nickname.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.Nickname);
    if (this.GuildName.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.GuildName);
    if (this.Icon.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.IconFrame.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this.RRLevel != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.RRLevel);
    if (this.MRLevel != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.MRLevel);
    if (this.CharacterID2 != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CharacterID2);
    if (this.frame2_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Frame2);
    if (this.weapon2_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Weapon2);
    if (this.Title.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.Title);
    if (this.pet_ != null)
      num += 2 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pet);
    int size = num + this.mechaArr_.CalculateSize(SceneRoomPlayerStatus._repeated_mechaArr_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneRoomPlayerStatus other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.CharacterID != 0)
      this.CharacterID = other.CharacterID;
    if (other.frame_ != null)
    {
      if (this.frame_ == null)
        this.Frame = new FrameS();
      this.Frame.MergeFrom(other.Frame);
    }
    if (other.weapon_ != null)
    {
      if (this.weapon_ == null)
        this.Weapon = new WeaponS();
      this.Weapon.MergeFrom(other.Weapon);
    }
    if (other.playerPos_ != null)
    {
      if (this.playerPos_ == null)
        this.PlayerPos = new PlayerPosition();
      this.PlayerPos.MergeFrom(other.PlayerPos);
    }
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
    if (other.GuildName.Length != 0)
      this.GuildName = other.GuildName;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.IconFrame.Length != 0)
      this.IconFrame = other.IconFrame;
    if (other.RRLevel != 0)
      this.RRLevel = other.RRLevel;
    if (other.MRLevel != 0)
      this.MRLevel = other.MRLevel;
    if (other.CharacterID2 != 0)
      this.CharacterID2 = other.CharacterID2;
    if (other.frame2_ != null)
    {
      if (this.frame2_ == null)
        this.Frame2 = new FrameS();
      this.Frame2.MergeFrom(other.Frame2);
    }
    if (other.weapon2_ != null)
    {
      if (this.weapon2_ == null)
        this.Weapon2 = new WeaponS();
      this.Weapon2.MergeFrom(other.Weapon2);
    }
    if (other.Title.Length != 0)
      this.Title = other.Title;
    if (other.pet_ != null)
    {
      if (this.pet_ == null)
        this.Pet = new PetS();
      this.Pet.MergeFrom(other.Pet);
    }
    this.mechaArr_.Add((IEnumerable<MechaS>) other.mechaArr_);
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
          this.CharacterID = input.ReadInt32();
          continue;
        case 26:
          if (this.frame_ == null)
            this.Frame = new FrameS();
          input.ReadMessage((IMessage) this.Frame);
          continue;
        case 34:
          if (this.weapon_ == null)
            this.Weapon = new WeaponS();
          input.ReadMessage((IMessage) this.Weapon);
          continue;
        case 42:
          if (this.playerPos_ == null)
            this.PlayerPos = new PlayerPosition();
          input.ReadMessage((IMessage) this.PlayerPos);
          continue;
        case 50:
          this.Nickname = input.ReadString();
          continue;
        case 58:
          this.GuildName = input.ReadString();
          continue;
        case 66:
          this.Icon = input.ReadString();
          continue;
        case 74:
          this.IconFrame = input.ReadString();
          continue;
        case 80 /*0x50*/:
          this.RRLevel = input.ReadInt32();
          continue;
        case 88:
          this.MRLevel = input.ReadInt32();
          continue;
        case 96 /*0x60*/:
          this.CharacterID2 = input.ReadInt32();
          continue;
        case 106:
          if (this.frame2_ == null)
            this.Frame2 = new FrameS();
          input.ReadMessage((IMessage) this.Frame2);
          continue;
        case 114:
          if (this.weapon2_ == null)
            this.Weapon2 = new WeaponS();
          input.ReadMessage((IMessage) this.Weapon2);
          continue;
        case 122:
          this.Title = input.ReadString();
          continue;
        case 130:
          if (this.pet_ == null)
            this.Pet = new PetS();
          input.ReadMessage((IMessage) this.Pet);
          continue;
        case 138:
          this.mechaArr_.AddEntriesFrom(input, SceneRoomPlayerStatus._repeated_mechaArr_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

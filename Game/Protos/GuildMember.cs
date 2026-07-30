// Decompiled with JetBrains decompiler
// Type: Protos.GuildMember
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GuildMember : 
  IMessage<GuildMember>,
  IMessage,
  IEquatable<GuildMember>,
  IDeepCloneable<GuildMember>
{
  private static readonly MessageParser<GuildMember> _parser = new MessageParser<GuildMember>((Func<GuildMember>) (() => new GuildMember()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int NicknameFieldNumber = 2;
  private string nickname_ = "";
  public const int LevelFieldNumber = 3;
  private int level_;
  public const int RRFieldNumber = 4;
  private int rR_;
  public const int OnLineFieldNumber = 5;
  private long onLine_;
  public const int PositionFieldNumber = 6;
  private GuildPositionType position_;
  public const int MutedFieldNumber = 7;
  private int muted_;
  public const int JoinTimeFieldNumber = 8;
  private long joinTime_;
  public const int IconFieldNumber = 9;
  private string icon_ = "";
  public const int IconFrameFieldNumber = 10;
  private string iconFrame_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<GuildMember> Parser => GuildMember._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildMember.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildMember()
  {
  }

  [DebuggerNonUserCode]
  public GuildMember(GuildMember other)
    : this()
  {
    this.uID_ = other.uID_;
    this.nickname_ = other.nickname_;
    this.level_ = other.level_;
    this.rR_ = other.rR_;
    this.onLine_ = other.onLine_;
    this.position_ = other.position_;
    this.muted_ = other.muted_;
    this.joinTime_ = other.joinTime_;
    this.icon_ = other.icon_;
    this.iconFrame_ = other.iconFrame_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildMember Clone() => new GuildMember(this);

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
  public int RR
  {
    get => this.rR_;
    set => this.rR_ = value;
  }

  [DebuggerNonUserCode]
  public long OnLine
  {
    get => this.onLine_;
    set => this.onLine_ = value;
  }

  [DebuggerNonUserCode]
  public GuildPositionType Position
  {
    get => this.position_;
    set => this.position_ = value;
  }

  [DebuggerNonUserCode]
  public int Muted
  {
    get => this.muted_;
    set => this.muted_ = value;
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
  public override bool Equals(object other) => this.Equals(other as GuildMember);

  [DebuggerNonUserCode]
  public bool Equals(GuildMember other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && !(this.Nickname != other.Nickname) && this.Level == other.Level && this.RR == other.RR && this.OnLine == other.OnLine && this.Position == other.Position && this.Muted == other.Muted && this.JoinTime == other.JoinTime && !(this.Icon != other.Icon) && !(this.IconFrame != other.IconFrame) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.Nickname.Length != 0)
      hashCode ^= this.Nickname.GetHashCode();
    if (this.Level != 0)
      hashCode ^= this.Level.GetHashCode();
    if (this.RR != 0)
      hashCode ^= this.RR.GetHashCode();
    if (this.OnLine != 0L)
      hashCode ^= this.OnLine.GetHashCode();
    if (this.Position != GuildPositionType.InvalidPos)
      hashCode ^= this.Position.GetHashCode();
    if (this.Muted != 0)
      hashCode ^= this.Muted.GetHashCode();
    if (this.JoinTime != 0L)
      hashCode ^= this.JoinTime.GetHashCode();
    if (this.Icon.Length != 0)
      hashCode ^= this.Icon.GetHashCode();
    if (this.IconFrame.Length != 0)
      hashCode ^= this.IconFrame.GetHashCode();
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
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Level);
    }
    if (this.RR != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.RR);
    }
    if (this.OnLine != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.OnLine);
    }
    if (this.Position != GuildPositionType.InvalidPos)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteEnum((int) this.Position);
    }
    if (this.Muted != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.Muted);
    }
    if (this.JoinTime != 0L)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt64(this.JoinTime);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 74);
      output.WriteString(this.Icon);
    }
    if (this.IconFrame.Length != 0)
    {
      output.WriteRawTag((byte) 82);
      output.WriteString(this.IconFrame);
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
    if (this.Level != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.RR != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RR);
    if (this.OnLine != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.OnLine);
    if (this.Position != GuildPositionType.InvalidPos)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Position);
    if (this.Muted != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Muted);
    if (this.JoinTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.JoinTime);
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.IconFrame.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildMember other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.RR != 0)
      this.RR = other.RR;
    if (other.OnLine != 0L)
      this.OnLine = other.OnLine;
    if (other.Position != GuildPositionType.InvalidPos)
      this.Position = other.Position;
    if (other.Muted != 0)
      this.Muted = other.Muted;
    if (other.JoinTime != 0L)
      this.JoinTime = other.JoinTime;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.IconFrame.Length != 0)
      this.IconFrame = other.IconFrame;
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
          this.Level = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.RR = input.ReadInt32();
          continue;
        case 40:
          this.OnLine = input.ReadInt64();
          continue;
        case 48 /*0x30*/:
          this.Position = (GuildPositionType) input.ReadEnum();
          continue;
        case 56:
          this.Muted = input.ReadInt32();
          continue;
        case 64 /*0x40*/:
          this.JoinTime = input.ReadInt64();
          continue;
        case 74:
          this.Icon = input.ReadString();
          continue;
        case 82:
          this.IconFrame = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

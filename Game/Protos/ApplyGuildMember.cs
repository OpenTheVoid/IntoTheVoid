// Decompiled with JetBrains decompiler
// Type: Protos.ApplyGuildMember
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ApplyGuildMember : 
  IMessage<ApplyGuildMember>,
  IMessage,
  IEquatable<ApplyGuildMember>,
  IDeepCloneable<ApplyGuildMember>
{
  private static readonly MessageParser<ApplyGuildMember> _parser = new MessageParser<ApplyGuildMember>((Func<ApplyGuildMember>) (() => new ApplyGuildMember()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int NicknameFieldNumber = 2;
  private string nickname_ = "";
  public const int LevelFieldNumber = 3;
  private int level_;
  public const int OnLineFieldNumber = 4;
  private long onLine_;
  public const int ApplyTimeFieldNumber = 5;
  private long applyTime_;
  public const int IconFieldNumber = 6;
  private string icon_ = "";
  public const int IconFrameFieldNumber = 7;
  private string iconFrame_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<ApplyGuildMember> Parser => ApplyGuildMember._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ApplyGuildMember.Descriptor;
  }

  [DebuggerNonUserCode]
  public ApplyGuildMember()
  {
  }

  [DebuggerNonUserCode]
  public ApplyGuildMember(ApplyGuildMember other)
    : this()
  {
    this.uID_ = other.uID_;
    this.nickname_ = other.nickname_;
    this.level_ = other.level_;
    this.onLine_ = other.onLine_;
    this.applyTime_ = other.applyTime_;
    this.icon_ = other.icon_;
    this.iconFrame_ = other.iconFrame_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ApplyGuildMember Clone() => new ApplyGuildMember(this);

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
  public long OnLine
  {
    get => this.onLine_;
    set => this.onLine_ = value;
  }

  [DebuggerNonUserCode]
  public long ApplyTime
  {
    get => this.applyTime_;
    set => this.applyTime_ = value;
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
  public override bool Equals(object other) => this.Equals(other as ApplyGuildMember);

  [DebuggerNonUserCode]
  public bool Equals(ApplyGuildMember other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && !(this.Nickname != other.Nickname) && this.Level == other.Level && this.OnLine == other.OnLine && this.ApplyTime == other.ApplyTime && !(this.Icon != other.Icon) && !(this.IconFrame != other.IconFrame) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.OnLine != 0L)
      hashCode ^= this.OnLine.GetHashCode();
    if (this.ApplyTime != 0L)
      hashCode ^= this.ApplyTime.GetHashCode();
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
    if (this.OnLine != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.OnLine);
    }
    if (this.ApplyTime != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.ApplyTime);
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
    if (this.OnLine != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.OnLine);
    if (this.ApplyTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ApplyTime);
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.IconFrame.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ApplyGuildMember other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.OnLine != 0L)
      this.OnLine = other.OnLine;
    if (other.ApplyTime != 0L)
      this.ApplyTime = other.ApplyTime;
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
          this.OnLine = input.ReadInt64();
          continue;
        case 40:
          this.ApplyTime = input.ReadInt64();
          continue;
        case 50:
          this.Icon = input.ReadString();
          continue;
        case 58:
          this.IconFrame = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

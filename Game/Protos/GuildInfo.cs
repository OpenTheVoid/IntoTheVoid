// Decompiled with JetBrains decompiler
// Type: Protos.GuildInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GuildInfo : 
  IMessage<GuildInfo>,
  IMessage,
  IEquatable<GuildInfo>,
  IDeepCloneable<GuildInfo>
{
  private static readonly MessageParser<GuildInfo> _parser = new MessageParser<GuildInfo>((Func<GuildInfo>) (() => new GuildInfo()));
  private UnknownFieldSet _unknownFields;
  public const int GuildIDFieldNumber = 1;
  private int guildID_;
  public const int NameFieldNumber = 2;
  private string name_ = "";
  public const int IconFieldNumber = 3;
  private string icon_ = "";
  public const int NoticeFieldNumber = 4;
  private string notice_ = "";
  public const int ContentFieldNumber = 5;
  private string content_ = "";
  public const int JoinTypeFieldNumber = 6;
  private int joinType_;
  public const int PolicyFieldNumber = 7;
  private int policy_;
  public const int ScaleFieldNumber = 8;
  private int scale_;
  public const int LeaderFirstFieldNumber = 9;
  private GuildMember leaderFirst_;
  public const int MemberNumFieldNumber = 10;
  private int memberNum_;
  public const int SueTimeFieldNumber = 11;
  private long sueTime_;
  public const int CreateTimeFieldNumber = 12;
  private long createTime_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildInfo> Parser => GuildInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildInfo()
  {
  }

  [DebuggerNonUserCode]
  public GuildInfo(GuildInfo other)
    : this()
  {
    this.guildID_ = other.guildID_;
    this.name_ = other.name_;
    this.icon_ = other.icon_;
    this.notice_ = other.notice_;
    this.content_ = other.content_;
    this.joinType_ = other.joinType_;
    this.policy_ = other.policy_;
    this.scale_ = other.scale_;
    this.leaderFirst_ = other.leaderFirst_ != null ? other.leaderFirst_.Clone() : (GuildMember) null;
    this.memberNum_ = other.memberNum_;
    this.sueTime_ = other.sueTime_;
    this.createTime_ = other.createTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildInfo Clone() => new GuildInfo(this);

  [DebuggerNonUserCode]
  public int GuildID
  {
    get => this.guildID_;
    set => this.guildID_ = value;
  }

  [DebuggerNonUserCode]
  public string Name
  {
    get => this.name_;
    set => this.name_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Icon
  {
    get => this.icon_;
    set => this.icon_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Notice
  {
    get => this.notice_;
    set => this.notice_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Content
  {
    get => this.content_;
    set => this.content_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int JoinType
  {
    get => this.joinType_;
    set => this.joinType_ = value;
  }

  [DebuggerNonUserCode]
  public int Policy
  {
    get => this.policy_;
    set => this.policy_ = value;
  }

  [DebuggerNonUserCode]
  public int Scale
  {
    get => this.scale_;
    set => this.scale_ = value;
  }

  [DebuggerNonUserCode]
  public GuildMember LeaderFirst
  {
    get => this.leaderFirst_;
    set => this.leaderFirst_ = value;
  }

  [DebuggerNonUserCode]
  public int MemberNum
  {
    get => this.memberNum_;
    set => this.memberNum_ = value;
  }

  [DebuggerNonUserCode]
  public long SueTime
  {
    get => this.sueTime_;
    set => this.sueTime_ = value;
  }

  [DebuggerNonUserCode]
  public long CreateTime
  {
    get => this.createTime_;
    set => this.createTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildInfo);

  [DebuggerNonUserCode]
  public bool Equals(GuildInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.GuildID == other.GuildID && !(this.Name != other.Name) && !(this.Icon != other.Icon) && !(this.Notice != other.Notice) && !(this.Content != other.Content) && this.JoinType == other.JoinType && this.Policy == other.Policy && this.Scale == other.Scale && object.Equals((object) this.LeaderFirst, (object) other.LeaderFirst) && this.MemberNum == other.MemberNum && this.SueTime == other.SueTime && this.CreateTime == other.CreateTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.GuildID != 0)
    {
      int num2 = hashCode1;
      num1 = this.GuildID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Name.Length != 0)
      hashCode1 ^= this.Name.GetHashCode();
    if (this.Icon.Length != 0)
      hashCode1 ^= this.Icon.GetHashCode();
    if (this.Notice.Length != 0)
      hashCode1 ^= this.Notice.GetHashCode();
    if (this.Content.Length != 0)
      hashCode1 ^= this.Content.GetHashCode();
    if (this.JoinType != 0)
    {
      int num3 = hashCode1;
      num1 = this.JoinType;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Policy != 0)
    {
      int num4 = hashCode1;
      num1 = this.Policy;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.Scale != 0)
    {
      int num5 = hashCode1;
      num1 = this.Scale;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.leaderFirst_ != null)
      hashCode1 ^= this.LeaderFirst.GetHashCode();
    if (this.MemberNum != 0)
    {
      int num6 = hashCode1;
      num1 = this.MemberNum;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num6 ^ hashCode6;
    }
    long num7;
    if (this.SueTime != 0L)
    {
      int num8 = hashCode1;
      num7 = this.SueTime;
      int hashCode7 = num7.GetHashCode();
      hashCode1 = num8 ^ hashCode7;
    }
    if (this.CreateTime != 0L)
    {
      int num9 = hashCode1;
      num7 = this.CreateTime;
      int hashCode8 = num7.GetHashCode();
      hashCode1 = num9 ^ hashCode8;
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
    if (this.GuildID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.GuildID);
    }
    if (this.Name.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Name);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Icon);
    }
    if (this.Notice.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.Notice);
    }
    if (this.Content.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.Content);
    }
    if (this.JoinType != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.JoinType);
    }
    if (this.Policy != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.Policy);
    }
    if (this.Scale != 0)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt32(this.Scale);
    }
    if (this.leaderFirst_ != null)
    {
      output.WriteRawTag((byte) 74);
      output.WriteMessage((IMessage) this.LeaderFirst);
    }
    if (this.MemberNum != 0)
    {
      output.WriteRawTag((byte) 80 /*0x50*/);
      output.WriteInt32(this.MemberNum);
    }
    if (this.SueTime != 0L)
    {
      output.WriteRawTag((byte) 88);
      output.WriteInt64(this.SueTime);
    }
    if (this.CreateTime != 0L)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteInt64(this.CreateTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.GuildID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GuildID);
    if (this.Name.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.Notice.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Notice);
    if (this.Content.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Content);
    if (this.JoinType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.JoinType);
    if (this.Policy != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Policy);
    if (this.Scale != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Scale);
    if (this.leaderFirst_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.LeaderFirst);
    if (this.MemberNum != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MemberNum);
    if (this.SueTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.SueTime);
    if (this.CreateTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.CreateTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildInfo other)
  {
    if (other == null)
      return;
    if (other.GuildID != 0)
      this.GuildID = other.GuildID;
    if (other.Name.Length != 0)
      this.Name = other.Name;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.Notice.Length != 0)
      this.Notice = other.Notice;
    if (other.Content.Length != 0)
      this.Content = other.Content;
    if (other.JoinType != 0)
      this.JoinType = other.JoinType;
    if (other.Policy != 0)
      this.Policy = other.Policy;
    if (other.Scale != 0)
      this.Scale = other.Scale;
    if (other.leaderFirst_ != null)
    {
      if (this.leaderFirst_ == null)
        this.LeaderFirst = new GuildMember();
      this.LeaderFirst.MergeFrom(other.LeaderFirst);
    }
    if (other.MemberNum != 0)
      this.MemberNum = other.MemberNum;
    if (other.SueTime != 0L)
      this.SueTime = other.SueTime;
    if (other.CreateTime != 0L)
      this.CreateTime = other.CreateTime;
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
          this.GuildID = input.ReadInt32();
          continue;
        case 18:
          this.Name = input.ReadString();
          continue;
        case 26:
          this.Icon = input.ReadString();
          continue;
        case 34:
          this.Notice = input.ReadString();
          continue;
        case 42:
          this.Content = input.ReadString();
          continue;
        case 48 /*0x30*/:
          this.JoinType = input.ReadInt32();
          continue;
        case 56:
          this.Policy = input.ReadInt32();
          continue;
        case 64 /*0x40*/:
          this.Scale = input.ReadInt32();
          continue;
        case 74:
          if (this.leaderFirst_ == null)
            this.LeaderFirst = new GuildMember();
          input.ReadMessage((IMessage) this.LeaderFirst);
          continue;
        case 80 /*0x50*/:
          this.MemberNum = input.ReadInt32();
          continue;
        case 88:
          this.SueTime = input.ReadInt64();
          continue;
        case 96 /*0x60*/:
          this.CreateTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

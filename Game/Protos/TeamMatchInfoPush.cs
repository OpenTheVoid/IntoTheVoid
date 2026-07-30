// Decompiled with JetBrains decompiler
// Type: Protos.TeamMatchInfoPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class TeamMatchInfoPush : 
  IMessage<TeamMatchInfoPush>,
  IMessage,
  IEquatable<TeamMatchInfoPush>,
  IDeepCloneable<TeamMatchInfoPush>
{
  private static readonly MessageParser<TeamMatchInfoPush> _parser = new MessageParser<TeamMatchInfoPush>((Func<TeamMatchInfoPush>) (() => new TeamMatchInfoPush()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private TeamMatchInfoType type_;
  public const int TeamIdFieldNumber = 2;
  private long teamId_;
  public const int LevelFieldNumber = 3;
  private int level_;
  public const int LevelStatusFieldNumber = 4;
  private TeamLevelStatus levelStatus_;
  public const int EndReadSceTimeFieldNumber = 5;
  private long endReadSceTime_;

  [DebuggerNonUserCode]
  public static MessageParser<TeamMatchInfoPush> Parser => TeamMatchInfoPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[30];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TeamMatchInfoPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public TeamMatchInfoPush()
  {
  }

  [DebuggerNonUserCode]
  public TeamMatchInfoPush(TeamMatchInfoPush other)
    : this()
  {
    this.type_ = other.type_;
    this.teamId_ = other.teamId_;
    this.level_ = other.level_;
    this.levelStatus_ = other.levelStatus_;
    this.endReadSceTime_ = other.endReadSceTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TeamMatchInfoPush Clone() => new TeamMatchInfoPush(this);

  [DebuggerNonUserCode]
  public TeamMatchInfoType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public long TeamId
  {
    get => this.teamId_;
    set => this.teamId_ = value;
  }

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public TeamLevelStatus LevelStatus
  {
    get => this.levelStatus_;
    set => this.levelStatus_ = value;
  }

  [DebuggerNonUserCode]
  public long EndReadSceTime
  {
    get => this.endReadSceTime_;
    set => this.endReadSceTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TeamMatchInfoPush);

  [DebuggerNonUserCode]
  public bool Equals(TeamMatchInfoPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && this.TeamId == other.TeamId && this.Level == other.Level && this.LevelStatus == other.LevelStatus && this.EndReadSceTime == other.EndReadSceTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.Type != TeamMatchInfoType.SelectMatch)
      hashCode1 ^= this.Type.GetHashCode();
    long num1;
    if (this.TeamId != 0L)
    {
      int num2 = hashCode1;
      num1 = this.TeamId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Level != 0)
      hashCode1 ^= this.Level.GetHashCode();
    if (this.LevelStatus != TeamLevelStatus.TeamLevelDefault)
      hashCode1 ^= this.LevelStatus.GetHashCode();
    if (this.EndReadSceTime != 0L)
    {
      int num3 = hashCode1;
      num1 = this.EndReadSceTime;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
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
    if (this.Type != TeamMatchInfoType.SelectMatch)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Type);
    }
    if (this.TeamId != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.TeamId);
    }
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Level);
    }
    if (this.LevelStatus != TeamLevelStatus.TeamLevelDefault)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteEnum((int) this.LevelStatus);
    }
    if (this.EndReadSceTime != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.EndReadSceTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Type != TeamMatchInfoType.SelectMatch)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.TeamId != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TeamId);
    if (this.Level != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.LevelStatus != TeamLevelStatus.TeamLevelDefault)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.LevelStatus);
    if (this.EndReadSceTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.EndReadSceTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TeamMatchInfoPush other)
  {
    if (other == null)
      return;
    if (other.Type != TeamMatchInfoType.SelectMatch)
      this.Type = other.Type;
    if (other.TeamId != 0L)
      this.TeamId = other.TeamId;
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.LevelStatus != TeamLevelStatus.TeamLevelDefault)
      this.LevelStatus = other.LevelStatus;
    if (other.EndReadSceTime != 0L)
      this.EndReadSceTime = other.EndReadSceTime;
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
          this.Type = (TeamMatchInfoType) input.ReadEnum();
          continue;
        case 16 /*0x10*/:
          this.TeamId = input.ReadInt64();
          continue;
        case 24:
          this.Level = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.LevelStatus = (TeamLevelStatus) input.ReadEnum();
          continue;
        case 40:
          this.EndReadSceTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.TeamInfoPush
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

public sealed class TeamInfoPush : 
  IMessage<TeamInfoPush>,
  IMessage,
  IEquatable<TeamInfoPush>,
  IDeepCloneable<TeamInfoPush>
{
  private static readonly MessageParser<TeamInfoPush> _parser = new MessageParser<TeamInfoPush>((Func<TeamInfoPush>) (() => new TeamInfoPush()));
  private UnknownFieldSet _unknownFields;
  public const int TeamIdFieldNumber = 1;
  private long teamId_;
  public const int LevelFieldNumber = 2;
  private int level_;
  public const int LevelStatusFieldNumber = 3;
  private int levelStatus_;
  public const int ConfirmArrFieldNumber = 4;
  private static readonly FieldCodec<string> _repeated_confirmArr_codec = FieldCodec.ForString(34U);
  private readonly RepeatedField<string> confirmArr_ = new RepeatedField<string>();
  public const int MemberArrFieldNumber = 5;
  private static readonly FieldCodec<TeamMemberInfo> _repeated_memberArr_codec = FieldCodec.ForMessage<TeamMemberInfo>(42U, TeamMemberInfo.Parser);
  private readonly RepeatedField<TeamMemberInfo> memberArr_ = new RepeatedField<TeamMemberInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<TeamInfoPush> Parser => TeamInfoPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TeamInfoPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public TeamInfoPush()
  {
  }

  [DebuggerNonUserCode]
  public TeamInfoPush(TeamInfoPush other)
    : this()
  {
    this.teamId_ = other.teamId_;
    this.level_ = other.level_;
    this.levelStatus_ = other.levelStatus_;
    this.confirmArr_ = other.confirmArr_.Clone();
    this.memberArr_ = other.memberArr_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TeamInfoPush Clone() => new TeamInfoPush(this);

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
  public int LevelStatus
  {
    get => this.levelStatus_;
    set => this.levelStatus_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<string> ConfirmArr => this.confirmArr_;

  [DebuggerNonUserCode]
  public RepeatedField<TeamMemberInfo> MemberArr => this.memberArr_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TeamInfoPush);

  [DebuggerNonUserCode]
  public bool Equals(TeamInfoPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TeamId == other.TeamId && this.Level == other.Level && this.LevelStatus == other.LevelStatus && this.confirmArr_.Equals(other.confirmArr_) && this.memberArr_.Equals(other.memberArr_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.TeamId != 0L)
      num1 ^= this.TeamId.GetHashCode();
    int num2;
    if (this.Level != 0)
    {
      int num3 = num1;
      num2 = this.Level;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.LevelStatus != 0)
    {
      int num4 = num1;
      num2 = this.LevelStatus;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.confirmArr_.GetHashCode() ^ this.memberArr_.GetHashCode();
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
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Level);
    }
    if (this.LevelStatus != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.LevelStatus);
    }
    this.confirmArr_.WriteTo(output, TeamInfoPush._repeated_confirmArr_codec);
    this.memberArr_.WriteTo(output, TeamInfoPush._repeated_memberArr_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.TeamId != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.TeamId);
    if (this.Level != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this.LevelStatus != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.LevelStatus);
    int size = num + this.confirmArr_.CalculateSize(TeamInfoPush._repeated_confirmArr_codec) + this.memberArr_.CalculateSize(TeamInfoPush._repeated_memberArr_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TeamInfoPush other)
  {
    if (other == null)
      return;
    if (other.TeamId != 0L)
      this.TeamId = other.TeamId;
    if (other.Level != 0)
      this.Level = other.Level;
    if (other.LevelStatus != 0)
      this.LevelStatus = other.LevelStatus;
    this.confirmArr_.Add((IEnumerable<string>) other.confirmArr_);
    this.memberArr_.Add((IEnumerable<TeamMemberInfo>) other.memberArr_);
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
        case 16 /*0x10*/:
          this.Level = input.ReadInt32();
          continue;
        case 24:
          this.LevelStatus = input.ReadInt32();
          continue;
        case 34:
          this.confirmArr_.AddEntriesFrom(input, TeamInfoPush._repeated_confirmArr_codec);
          continue;
        case 42:
          this.memberArr_.AddEntriesFrom(input, TeamInfoPush._repeated_memberArr_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

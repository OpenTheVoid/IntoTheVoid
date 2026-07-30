// Decompiled with JetBrains decompiler
// Type: Protos.TeamMemberInfoUpdatePush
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

public sealed class TeamMemberInfoUpdatePush : 
  IMessage<TeamMemberInfoUpdatePush>,
  IMessage,
  IEquatable<TeamMemberInfoUpdatePush>,
  IDeepCloneable<TeamMemberInfoUpdatePush>
{
  private static readonly MessageParser<TeamMemberInfoUpdatePush> _parser = new MessageParser<TeamMemberInfoUpdatePush>((Func<TeamMemberInfoUpdatePush>) (() => new TeamMemberInfoUpdatePush()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int TypeFieldNumber = 2;
  private TeamMemberUpdateType type_;
  public const int ParamFieldNumber = 3;
  private string param_ = "";
  public const int Param2FieldNumber = 4;
  private int param2_;
  public const int CharactersFieldNumber = 5;
  private static readonly FieldCodec<TeamMemberCharacter> _repeated_characters_codec = FieldCodec.ForMessage<TeamMemberCharacter>(42U, TeamMemberCharacter.Parser);
  private readonly RepeatedField<TeamMemberCharacter> characters_ = new RepeatedField<TeamMemberCharacter>();

  [DebuggerNonUserCode]
  public static MessageParser<TeamMemberInfoUpdatePush> Parser => TeamMemberInfoUpdatePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[23];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TeamMemberInfoUpdatePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public TeamMemberInfoUpdatePush()
  {
  }

  [DebuggerNonUserCode]
  public TeamMemberInfoUpdatePush(TeamMemberInfoUpdatePush other)
    : this()
  {
    this.uID_ = other.uID_;
    this.type_ = other.type_;
    this.param_ = other.param_;
    this.param2_ = other.param2_;
    this.characters_ = other.characters_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TeamMemberInfoUpdatePush Clone() => new TeamMemberInfoUpdatePush(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public TeamMemberUpdateType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string Param
  {
    get => this.param_;
    set => this.param_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Param2
  {
    get => this.param2_;
    set => this.param2_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<TeamMemberCharacter> Characters => this.characters_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TeamMemberInfoUpdatePush);

  [DebuggerNonUserCode]
  public bool Equals(TeamMemberInfoUpdatePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.Type == other.Type && !(this.Param != other.Param) && this.Param2 == other.Param2 && this.characters_.Equals(other.characters_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.UID.Length != 0)
      num ^= this.UID.GetHashCode();
    if (this.Type != TeamMemberUpdateType.TeamMemUpdateTypeName)
      num ^= this.Type.GetHashCode();
    if (this.Param.Length != 0)
      num ^= this.Param.GetHashCode();
    if (this.Param2 != 0)
      num ^= this.Param2.GetHashCode();
    int hashCode = num ^ this.characters_.GetHashCode();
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
    if (this.Type != TeamMemberUpdateType.TeamMemUpdateTypeName)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Type);
    }
    if (this.Param.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Param);
    }
    if (this.Param2 != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Param2);
    }
    this.characters_.WriteTo(output, TeamMemberInfoUpdatePush._repeated_characters_codec);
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
    if (this.Type != TeamMemberUpdateType.TeamMemUpdateTypeName)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.Param.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.Param);
    if (this.Param2 != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Param2);
    int size = num + this.characters_.CalculateSize(TeamMemberInfoUpdatePush._repeated_characters_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TeamMemberInfoUpdatePush other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.Type != TeamMemberUpdateType.TeamMemUpdateTypeName)
      this.Type = other.Type;
    if (other.Param.Length != 0)
      this.Param = other.Param;
    if (other.Param2 != 0)
      this.Param2 = other.Param2;
    this.characters_.Add((IEnumerable<TeamMemberCharacter>) other.characters_);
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
          this.Type = (TeamMemberUpdateType) input.ReadEnum();
          continue;
        case 26:
          this.Param = input.ReadString();
          continue;
        case 32 /*0x20*/:
          this.Param2 = input.ReadInt32();
          continue;
        case 42:
          this.characters_.AddEntriesFrom(input, TeamMemberInfoUpdatePush._repeated_characters_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

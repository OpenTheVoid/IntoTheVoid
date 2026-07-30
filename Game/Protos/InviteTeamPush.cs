// Decompiled with JetBrains decompiler
// Type: Protos.InviteTeamPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class InviteTeamPush : 
  IMessage<InviteTeamPush>,
  IMessage,
  IEquatable<InviteTeamPush>,
  IDeepCloneable<InviteTeamPush>
{
  private static readonly MessageParser<InviteTeamPush> _parser = new MessageParser<InviteTeamPush>((Func<InviteTeamPush>) (() => new InviteTeamPush()));
  private UnknownFieldSet _unknownFields;
  public const int TeamIdFieldNumber = 1;
  private long teamId_;
  public const int UIDFieldNumber = 2;
  private string uID_ = "";
  public const int NicknameFieldNumber = 3;
  private string nickname_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<InviteTeamPush> Parser => InviteTeamPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => InviteTeamPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public InviteTeamPush()
  {
  }

  [DebuggerNonUserCode]
  public InviteTeamPush(InviteTeamPush other)
    : this()
  {
    this.teamId_ = other.teamId_;
    this.uID_ = other.uID_;
    this.nickname_ = other.nickname_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public InviteTeamPush Clone() => new InviteTeamPush(this);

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
  public override bool Equals(object other) => this.Equals(other as InviteTeamPush);

  [DebuggerNonUserCode]
  public bool Equals(InviteTeamPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TeamId == other.TeamId && !(this.UID != other.UID) && !(this.Nickname != other.Nickname) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.TeamId != 0L)
      hashCode ^= this.TeamId.GetHashCode();
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.Nickname.Length != 0)
      hashCode ^= this.Nickname.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(InviteTeamPush other)
  {
    if (other == null)
      return;
    if (other.TeamId != 0L)
      this.TeamId = other.TeamId;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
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
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

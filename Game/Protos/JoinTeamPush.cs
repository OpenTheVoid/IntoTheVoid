// Decompiled with JetBrains decompiler
// Type: Protos.JoinTeamPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class JoinTeamPush : 
  IMessage<JoinTeamPush>,
  IMessage,
  IEquatable<JoinTeamPush>,
  IDeepCloneable<JoinTeamPush>
{
  private static readonly MessageParser<JoinTeamPush> _parser = new MessageParser<JoinTeamPush>((Func<JoinTeamPush>) (() => new JoinTeamPush()));
  private UnknownFieldSet _unknownFields;
  public const int MemberFieldNumber = 1;
  private TeamMemberInfo member_;

  [DebuggerNonUserCode]
  public static MessageParser<JoinTeamPush> Parser => JoinTeamPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => JoinTeamPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public JoinTeamPush()
  {
  }

  [DebuggerNonUserCode]
  public JoinTeamPush(JoinTeamPush other)
    : this()
  {
    this.member_ = other.member_ != null ? other.member_.Clone() : (TeamMemberInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public JoinTeamPush Clone() => new JoinTeamPush(this);

  [DebuggerNonUserCode]
  public TeamMemberInfo Member
  {
    get => this.member_;
    set => this.member_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as JoinTeamPush);

  [DebuggerNonUserCode]
  public bool Equals(JoinTeamPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Member, (object) other.Member) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.member_ != null)
      hashCode ^= this.Member.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.member_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Member);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.member_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Member);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(JoinTeamPush other)
  {
    if (other == null)
      return;
    if (other.member_ != null)
    {
      if (this.member_ == null)
        this.Member = new TeamMemberInfo();
      this.Member.MergeFrom(other.Member);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.member_ == null)
          this.Member = new TeamMemberInfo();
        input.ReadMessage((IMessage) this.Member);
      }
    }
  }
}

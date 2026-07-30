// Decompiled with JetBrains decompiler
// Type: Protos.InviteBackTeamRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class InviteBackTeamRequest : 
  IMessage<InviteBackTeamRequest>,
  IMessage,
  IEquatable<InviteBackTeamRequest>,
  IDeepCloneable<InviteBackTeamRequest>
{
  private static readonly MessageParser<InviteBackTeamRequest> _parser = new MessageParser<InviteBackTeamRequest>((Func<InviteBackTeamRequest>) (() => new InviteBackTeamRequest()));
  private UnknownFieldSet _unknownFields;
  public const int AcceptFieldNumber = 1;
  private bool accept_;
  public const int TeamIdFieldNumber = 2;
  private long teamId_;

  [DebuggerNonUserCode]
  public static MessageParser<InviteBackTeamRequest> Parser => InviteBackTeamRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => InviteBackTeamRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public InviteBackTeamRequest()
  {
  }

  [DebuggerNonUserCode]
  public InviteBackTeamRequest(InviteBackTeamRequest other)
    : this()
  {
    this.accept_ = other.accept_;
    this.teamId_ = other.teamId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public InviteBackTeamRequest Clone() => new InviteBackTeamRequest(this);

  [DebuggerNonUserCode]
  public bool Accept
  {
    get => this.accept_;
    set => this.accept_ = value;
  }

  [DebuggerNonUserCode]
  public long TeamId
  {
    get => this.teamId_;
    set => this.teamId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as InviteBackTeamRequest);

  [DebuggerNonUserCode]
  public bool Equals(InviteBackTeamRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Accept == other.Accept && this.TeamId == other.TeamId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Accept)
      hashCode ^= this.Accept.GetHashCode();
    if (this.TeamId != 0L)
      hashCode ^= this.TeamId.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Accept)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.Accept);
    }
    if (this.TeamId != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.TeamId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Accept)
      size += 2;
    if (this.TeamId != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TeamId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(InviteBackTeamRequest other)
  {
    if (other == null)
      return;
    if (other.Accept)
      this.Accept = other.Accept;
    if (other.TeamId != 0L)
      this.TeamId = other.TeamId;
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
          this.Accept = input.ReadBool();
          continue;
        case 16 /*0x10*/:
          this.TeamId = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

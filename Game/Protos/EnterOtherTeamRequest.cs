// Decompiled with JetBrains decompiler
// Type: Protos.EnterOtherTeamRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EnterOtherTeamRequest : 
  IMessage<EnterOtherTeamRequest>,
  IMessage,
  IEquatable<EnterOtherTeamRequest>,
  IDeepCloneable<EnterOtherTeamRequest>
{
  private static readonly MessageParser<EnterOtherTeamRequest> _parser = new MessageParser<EnterOtherTeamRequest>((Func<EnterOtherTeamRequest>) (() => new EnterOtherTeamRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TeamIdFieldNumber = 1;
  private long teamId_;

  [DebuggerNonUserCode]
  public static MessageParser<EnterOtherTeamRequest> Parser => EnterOtherTeamRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EnterOtherTeamRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public EnterOtherTeamRequest()
  {
  }

  [DebuggerNonUserCode]
  public EnterOtherTeamRequest(EnterOtherTeamRequest other)
    : this()
  {
    this.teamId_ = other.teamId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EnterOtherTeamRequest Clone() => new EnterOtherTeamRequest(this);

  [DebuggerNonUserCode]
  public long TeamId
  {
    get => this.teamId_;
    set => this.teamId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EnterOtherTeamRequest);

  [DebuggerNonUserCode]
  public bool Equals(EnterOtherTeamRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TeamId == other.TeamId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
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
    if (this.TeamId != 0L)
    {
      output.WriteRawTag((byte) 8);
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
    if (this.TeamId != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TeamId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EnterOtherTeamRequest other)
  {
    if (other == null)
      return;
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
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.TeamId = input.ReadInt64();
    }
  }
}

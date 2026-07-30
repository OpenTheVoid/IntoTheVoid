// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildMembersRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetGuildMembersRequest : 
  IMessage<GetGuildMembersRequest>,
  IMessage,
  IEquatable<GetGuildMembersRequest>,
  IDeepCloneable<GetGuildMembersRequest>
{
  private static readonly MessageParser<GetGuildMembersRequest> _parser = new MessageParser<GetGuildMembersRequest>((Func<GetGuildMembersRequest>) (() => new GetGuildMembersRequest()));
  private UnknownFieldSet _unknownFields;
  public const int GuildIDFieldNumber = 1;
  private int guildID_;

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildMembersRequest> Parser => GetGuildMembersRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildMembersRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildMembersRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildMembersRequest(GetGuildMembersRequest other)
    : this()
  {
    this.guildID_ = other.guildID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildMembersRequest Clone() => new GetGuildMembersRequest(this);

  [DebuggerNonUserCode]
  public int GuildID
  {
    get => this.guildID_;
    set => this.guildID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildMembersRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildMembersRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.GuildID == other.GuildID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.GuildID != 0)
      hashCode ^= this.GuildID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildMembersRequest other)
  {
    if (other == null)
      return;
    if (other.GuildID != 0)
      this.GuildID = other.GuildID;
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
        this.GuildID = input.ReadInt32();
    }
  }
}

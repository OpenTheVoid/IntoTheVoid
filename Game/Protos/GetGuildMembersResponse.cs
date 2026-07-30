// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildMembersResponse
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

public sealed class GetGuildMembersResponse : 
  IMessage<GetGuildMembersResponse>,
  IMessage,
  IEquatable<GetGuildMembersResponse>,
  IDeepCloneable<GetGuildMembersResponse>
{
  private static readonly MessageParser<GetGuildMembersResponse> _parser = new MessageParser<GetGuildMembersResponse>((Func<GetGuildMembersResponse>) (() => new GetGuildMembersResponse()));
  private UnknownFieldSet _unknownFields;
  public const int GuildIDFieldNumber = 1;
  private int guildID_;
  public const int GuildMembersFieldNumber = 2;
  private static readonly FieldCodec<GuildMember> _repeated_guildMembers_codec = FieldCodec.ForMessage<GuildMember>(18U, GuildMember.Parser);
  private readonly RepeatedField<GuildMember> guildMembers_ = new RepeatedField<GuildMember>();

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildMembersResponse> Parser => GetGuildMembersResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[13];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildMembersResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildMembersResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildMembersResponse(GetGuildMembersResponse other)
    : this()
  {
    this.guildID_ = other.guildID_;
    this.guildMembers_ = other.guildMembers_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildMembersResponse Clone() => new GetGuildMembersResponse(this);

  [DebuggerNonUserCode]
  public int GuildID
  {
    get => this.guildID_;
    set => this.guildID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<GuildMember> GuildMembers => this.guildMembers_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildMembersResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildMembersResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.GuildID == other.GuildID && this.guildMembers_.Equals(other.guildMembers_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.GuildID != 0)
      num ^= this.GuildID.GetHashCode();
    int hashCode = num ^ this.guildMembers_.GetHashCode();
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
    this.guildMembers_.WriteTo(output, GetGuildMembersResponse._repeated_guildMembers_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.GuildID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.GuildID);
    int size = num + this.guildMembers_.CalculateSize(GetGuildMembersResponse._repeated_guildMembers_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildMembersResponse other)
  {
    if (other == null)
      return;
    if (other.GuildID != 0)
      this.GuildID = other.GuildID;
    this.guildMembers_.Add((IEnumerable<GuildMember>) other.guildMembers_);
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
          this.guildMembers_.AddEntriesFrom(input, GetGuildMembersResponse._repeated_guildMembers_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

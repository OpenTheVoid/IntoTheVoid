// Decompiled with JetBrains decompiler
// Type: Protos.GetRecentlyTeamPlayersResponse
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

public sealed class GetRecentlyTeamPlayersResponse : 
  IMessage<GetRecentlyTeamPlayersResponse>,
  IMessage,
  IEquatable<GetRecentlyTeamPlayersResponse>,
  IDeepCloneable<GetRecentlyTeamPlayersResponse>
{
  private static readonly MessageParser<GetRecentlyTeamPlayersResponse> _parser = new MessageParser<GetRecentlyTeamPlayersResponse>((Func<GetRecentlyTeamPlayersResponse>) (() => new GetRecentlyTeamPlayersResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PlayersFieldNumber = 1;
  private static readonly FieldCodec<BasicUserInfo> _repeated_players_codec = FieldCodec.ForMessage<BasicUserInfo>(10U, BasicUserInfo.Parser);
  private readonly RepeatedField<BasicUserInfo> players_ = new RepeatedField<BasicUserInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<GetRecentlyTeamPlayersResponse> Parser
  {
    get => GetRecentlyTeamPlayersResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[18];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetRecentlyTeamPlayersResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetRecentlyTeamPlayersResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetRecentlyTeamPlayersResponse(GetRecentlyTeamPlayersResponse other)
    : this()
  {
    this.players_ = other.players_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetRecentlyTeamPlayersResponse Clone() => new GetRecentlyTeamPlayersResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<BasicUserInfo> Players => this.players_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetRecentlyTeamPlayersResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetRecentlyTeamPlayersResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.players_.Equals(other.players_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.players_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.players_.WriteTo(output, GetRecentlyTeamPlayersResponse._repeated_players_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.players_.CalculateSize(GetRecentlyTeamPlayersResponse._repeated_players_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetRecentlyTeamPlayersResponse other)
  {
    if (other == null)
      return;
    this.players_.Add((IEnumerable<BasicUserInfo>) other.players_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.players_.AddEntriesFrom(input, GetRecentlyTeamPlayersResponse._repeated_players_codec);
    }
  }
}

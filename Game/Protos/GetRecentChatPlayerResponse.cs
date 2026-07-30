// Decompiled with JetBrains decompiler
// Type: Protos.GetRecentChatPlayerResponse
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

public sealed class GetRecentChatPlayerResponse : 
  IMessage<GetRecentChatPlayerResponse>,
  IMessage,
  IEquatable<GetRecentChatPlayerResponse>,
  IDeepCloneable<GetRecentChatPlayerResponse>
{
  private static readonly MessageParser<GetRecentChatPlayerResponse> _parser = new MessageParser<GetRecentChatPlayerResponse>((Func<GetRecentChatPlayerResponse>) (() => new GetRecentChatPlayerResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PlayerListFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_playerList_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> playerList_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<GetRecentChatPlayerResponse> Parser
  {
    get => GetRecentChatPlayerResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetRecentChatPlayerResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetRecentChatPlayerResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetRecentChatPlayerResponse(GetRecentChatPlayerResponse other)
    : this()
  {
    this.playerList_ = other.playerList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetRecentChatPlayerResponse Clone() => new GetRecentChatPlayerResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> PlayerList => this.playerList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetRecentChatPlayerResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetRecentChatPlayerResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.playerList_.Equals(other.playerList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.playerList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.playerList_.WriteTo(output, GetRecentChatPlayerResponse._repeated_playerList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.playerList_.CalculateSize(GetRecentChatPlayerResponse._repeated_playerList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetRecentChatPlayerResponse other)
  {
    if (other == null)
      return;
    this.playerList_.Add((IEnumerable<int>) other.playerList_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.playerList_.AddEntriesFrom(input, GetRecentChatPlayerResponse._repeated_playerList_codec);
    }
  }
}

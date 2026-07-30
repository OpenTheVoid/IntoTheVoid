// Decompiled with JetBrains decompiler
// Type: Protos.GetFriendNotesResponse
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

public sealed class GetFriendNotesResponse : 
  IMessage<GetFriendNotesResponse>,
  IMessage,
  IEquatable<GetFriendNotesResponse>,
  IDeepCloneable<GetFriendNotesResponse>
{
  private static readonly MessageParser<GetFriendNotesResponse> _parser = new MessageParser<GetFriendNotesResponse>((Func<GetFriendNotesResponse>) (() => new GetFriendNotesResponse()));
  private UnknownFieldSet _unknownFields;
  public const int FriendNotesFieldNumber = 1;
  private static readonly MapField<string, string>.Codec _map_friendNotes_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForString(18U, ""), 10U);
  private readonly MapField<string, string> friendNotes_ = new MapField<string, string>();

  [DebuggerNonUserCode]
  public static MessageParser<GetFriendNotesResponse> Parser => GetFriendNotesResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[22];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetFriendNotesResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetFriendNotesResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetFriendNotesResponse(GetFriendNotesResponse other)
    : this()
  {
    this.friendNotes_ = other.friendNotes_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetFriendNotesResponse Clone() => new GetFriendNotesResponse(this);

  [DebuggerNonUserCode]
  public MapField<string, string> FriendNotes => this.friendNotes_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetFriendNotesResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetFriendNotesResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FriendNotes.Equals(other.FriendNotes) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.FriendNotes.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.friendNotes_.WriteTo(output, GetFriendNotesResponse._map_friendNotes_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.friendNotes_.CalculateSize(GetFriendNotesResponse._map_friendNotes_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetFriendNotesResponse other)
  {
    if (other == null)
      return;
    this.friendNotes_.Add((IDictionary<string, string>) other.friendNotes_);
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
        this.friendNotes_.AddEntriesFrom(input, GetFriendNotesResponse._map_friendNotes_codec);
    }
  }
}

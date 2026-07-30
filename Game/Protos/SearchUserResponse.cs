// Decompiled with JetBrains decompiler
// Type: Protos.SearchUserResponse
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

public sealed class SearchUserResponse : 
  IMessage<SearchUserResponse>,
  IMessage,
  IEquatable<SearchUserResponse>,
  IDeepCloneable<SearchUserResponse>
{
  private static readonly MessageParser<SearchUserResponse> _parser = new MessageParser<SearchUserResponse>((Func<SearchUserResponse>) (() => new SearchUserResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UserListFieldNumber = 1;
  private static readonly FieldCodec<BasicUserInfo> _repeated_userList_codec = FieldCodec.ForMessage<BasicUserInfo>(10U, BasicUserInfo.Parser);
  private readonly RepeatedField<BasicUserInfo> userList_ = new RepeatedField<BasicUserInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<SearchUserResponse> Parser => SearchUserResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SearchUserResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SearchUserResponse()
  {
  }

  [DebuggerNonUserCode]
  public SearchUserResponse(SearchUserResponse other)
    : this()
  {
    this.userList_ = other.userList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SearchUserResponse Clone() => new SearchUserResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<BasicUserInfo> UserList => this.userList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SearchUserResponse);

  [DebuggerNonUserCode]
  public bool Equals(SearchUserResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.userList_.Equals(other.userList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.userList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.userList_.WriteTo(output, SearchUserResponse._repeated_userList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.userList_.CalculateSize(SearchUserResponse._repeated_userList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SearchUserResponse other)
  {
    if (other == null)
      return;
    this.userList_.Add((IEnumerable<BasicUserInfo>) other.userList_);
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
        this.userList_.AddEntriesFrom(input, SearchUserResponse._repeated_userList_codec);
    }
  }
}

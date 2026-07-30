// Decompiled with JetBrains decompiler
// Type: Protos.GetFriendListResponse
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

public sealed class GetFriendListResponse : 
  IMessage<GetFriendListResponse>,
  IMessage,
  IEquatable<GetFriendListResponse>,
  IDeepCloneable<GetFriendListResponse>
{
  private static readonly MessageParser<GetFriendListResponse> _parser = new MessageParser<GetFriendListResponse>((Func<GetFriendListResponse>) (() => new GetFriendListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int FriendListTypeFieldNumber = 1;
  private FriendListType friendListType_;
  public const int UserListFieldNumber = 2;
  private static readonly FieldCodec<BasicUserInfo> _repeated_userList_codec = FieldCodec.ForMessage<BasicUserInfo>(18U, BasicUserInfo.Parser);
  private readonly RepeatedField<BasicUserInfo> userList_ = new RepeatedField<BasicUserInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<GetFriendListResponse> Parser => GetFriendListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetFriendListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetFriendListResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetFriendListResponse(GetFriendListResponse other)
    : this()
  {
    this.friendListType_ = other.friendListType_;
    this.userList_ = other.userList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetFriendListResponse Clone() => new GetFriendListResponse(this);

  [DebuggerNonUserCode]
  public FriendListType FriendListType
  {
    get => this.friendListType_;
    set => this.friendListType_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BasicUserInfo> UserList => this.userList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetFriendListResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetFriendListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FriendListType == other.FriendListType && this.userList_.Equals(other.userList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.FriendListType != FriendListType.Friend)
      num ^= this.FriendListType.GetHashCode();
    int hashCode = num ^ this.userList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.FriendListType != FriendListType.Friend)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.FriendListType);
    }
    this.userList_.WriteTo(output, GetFriendListResponse._repeated_userList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.FriendListType != FriendListType.Friend)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.FriendListType);
    int size = num + this.userList_.CalculateSize(GetFriendListResponse._repeated_userList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetFriendListResponse other)
  {
    if (other == null)
      return;
    if (other.FriendListType != FriendListType.Friend)
      this.FriendListType = other.FriendListType;
    this.userList_.Add((IEnumerable<BasicUserInfo>) other.userList_);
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
          this.FriendListType = (FriendListType) input.ReadEnum();
          continue;
        case 18:
          this.userList_.AddEntriesFrom(input, GetFriendListResponse._repeated_userList_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

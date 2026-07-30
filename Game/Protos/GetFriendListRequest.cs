// Decompiled with JetBrains decompiler
// Type: Protos.GetFriendListRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetFriendListRequest : 
  IMessage<GetFriendListRequest>,
  IMessage,
  IEquatable<GetFriendListRequest>,
  IDeepCloneable<GetFriendListRequest>
{
  private static readonly MessageParser<GetFriendListRequest> _parser = new MessageParser<GetFriendListRequest>((Func<GetFriendListRequest>) (() => new GetFriendListRequest()));
  private UnknownFieldSet _unknownFields;
  public const int FriendListTypeFieldNumber = 1;
  private FriendListType friendListType_;

  [DebuggerNonUserCode]
  public static MessageParser<GetFriendListRequest> Parser => GetFriendListRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetFriendListRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetFriendListRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetFriendListRequest(GetFriendListRequest other)
    : this()
  {
    this.friendListType_ = other.friendListType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetFriendListRequest Clone() => new GetFriendListRequest(this);

  [DebuggerNonUserCode]
  public FriendListType FriendListType
  {
    get => this.friendListType_;
    set => this.friendListType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetFriendListRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetFriendListRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FriendListType == other.FriendListType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.FriendListType != FriendListType.Friend)
      hashCode ^= this.FriendListType.GetHashCode();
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
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.FriendListType != FriendListType.Friend)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.FriendListType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetFriendListRequest other)
  {
    if (other == null)
      return;
    if (other.FriendListType != FriendListType.Friend)
      this.FriendListType = other.FriendListType;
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
        this.FriendListType = (FriendListType) input.ReadEnum();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.NewFriendPushResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class NewFriendPushResponse : 
  IMessage<NewFriendPushResponse>,
  IMessage,
  IEquatable<NewFriendPushResponse>,
  IDeepCloneable<NewFriendPushResponse>
{
  private static readonly MessageParser<NewFriendPushResponse> _parser = new MessageParser<NewFriendPushResponse>((Func<NewFriendPushResponse>) (() => new NewFriendPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int FriendInfoFieldNumber = 1;
  private BasicUserInfo friendInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<NewFriendPushResponse> Parser => NewFriendPushResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NewFriendPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public NewFriendPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public NewFriendPushResponse(NewFriendPushResponse other)
    : this()
  {
    this.friendInfo_ = other.friendInfo_ != null ? other.friendInfo_.Clone() : (BasicUserInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NewFriendPushResponse Clone() => new NewFriendPushResponse(this);

  [DebuggerNonUserCode]
  public BasicUserInfo FriendInfo
  {
    get => this.friendInfo_;
    set => this.friendInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NewFriendPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(NewFriendPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.FriendInfo, (object) other.FriendInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.friendInfo_ != null)
      hashCode ^= this.FriendInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.friendInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.FriendInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.friendInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.FriendInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NewFriendPushResponse other)
  {
    if (other == null)
      return;
    if (other.friendInfo_ != null)
    {
      if (this.friendInfo_ == null)
        this.FriendInfo = new BasicUserInfo();
      this.FriendInfo.MergeFrom(other.FriendInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.friendInfo_ == null)
          this.FriendInfo = new BasicUserInfo();
        input.ReadMessage((IMessage) this.FriendInfo);
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.FriendRequestPushResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FriendRequestPushResponse : 
  IMessage<FriendRequestPushResponse>,
  IMessage,
  IEquatable<FriendRequestPushResponse>,
  IDeepCloneable<FriendRequestPushResponse>
{
  private static readonly MessageParser<FriendRequestPushResponse> _parser = new MessageParser<FriendRequestPushResponse>((Func<FriendRequestPushResponse>) (() => new FriendRequestPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RequestUserInfoFieldNumber = 1;
  private BasicUserInfo requestUserInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<FriendRequestPushResponse> Parser
  {
    get => FriendRequestPushResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FriendRequestPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public FriendRequestPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public FriendRequestPushResponse(FriendRequestPushResponse other)
    : this()
  {
    this.requestUserInfo_ = other.requestUserInfo_ != null ? other.requestUserInfo_.Clone() : (BasicUserInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FriendRequestPushResponse Clone() => new FriendRequestPushResponse(this);

  [DebuggerNonUserCode]
  public BasicUserInfo RequestUserInfo
  {
    get => this.requestUserInfo_;
    set => this.requestUserInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FriendRequestPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(FriendRequestPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.RequestUserInfo, (object) other.RequestUserInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.requestUserInfo_ != null)
      hashCode ^= this.RequestUserInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.requestUserInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.RequestUserInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.requestUserInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.RequestUserInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FriendRequestPushResponse other)
  {
    if (other == null)
      return;
    if (other.requestUserInfo_ != null)
    {
      if (this.requestUserInfo_ == null)
        this.RequestUserInfo = new BasicUserInfo();
      this.RequestUserInfo.MergeFrom(other.RequestUserInfo);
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
        if (this.requestUserInfo_ == null)
          this.RequestUserInfo = new BasicUserInfo();
        input.ReadMessage((IMessage) this.RequestUserInfo);
      }
    }
  }
}

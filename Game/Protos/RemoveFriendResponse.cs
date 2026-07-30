// Decompiled with JetBrains decompiler
// Type: Protos.RemoveFriendResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RemoveFriendResponse : 
  IMessage<RemoveFriendResponse>,
  IMessage,
  IEquatable<RemoveFriendResponse>,
  IDeepCloneable<RemoveFriendResponse>
{
  private static readonly MessageParser<RemoveFriendResponse> _parser = new MessageParser<RemoveFriendResponse>((Func<RemoveFriendResponse>) (() => new RemoveFriendResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int FriendListTypeFieldNumber = 2;
  private FriendListType friendListType_;

  [DebuggerNonUserCode]
  public static MessageParser<RemoveFriendResponse> Parser => RemoveFriendResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RemoveFriendResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RemoveFriendResponse()
  {
  }

  [DebuggerNonUserCode]
  public RemoveFriendResponse(RemoveFriendResponse other)
    : this()
  {
    this.uID_ = other.uID_;
    this.friendListType_ = other.friendListType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RemoveFriendResponse Clone() => new RemoveFriendResponse(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public FriendListType FriendListType
  {
    get => this.friendListType_;
    set => this.friendListType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RemoveFriendResponse);

  [DebuggerNonUserCode]
  public bool Equals(RemoveFriendResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.FriendListType == other.FriendListType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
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
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.UID);
    }
    if (this.FriendListType != FriendListType.Friend)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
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
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.FriendListType != FriendListType.Friend)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.FriendListType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RemoveFriendResponse other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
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
      switch (num)
      {
        case 10:
          this.UID = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.FriendListType = (FriendListType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

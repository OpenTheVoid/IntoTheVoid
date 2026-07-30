// Decompiled with JetBrains decompiler
// Type: Protos.SetAvatarResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetAvatarResponse : 
  IMessage<SetAvatarResponse>,
  IMessage,
  IEquatable<SetAvatarResponse>,
  IDeepCloneable<SetAvatarResponse>
{
  private static readonly MessageParser<SetAvatarResponse> _parser = new MessageParser<SetAvatarResponse>((Func<SetAvatarResponse>) (() => new SetAvatarResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AvatarIDFieldNumber = 1;
  private int avatarID_;
  public const int AvatarFrameIDFieldNumber = 2;
  private int avatarFrameID_;

  [DebuggerNonUserCode]
  public static MessageParser<SetAvatarResponse> Parser => SetAvatarResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetAvatarResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetAvatarResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetAvatarResponse(SetAvatarResponse other)
    : this()
  {
    this.avatarID_ = other.avatarID_;
    this.avatarFrameID_ = other.avatarFrameID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetAvatarResponse Clone() => new SetAvatarResponse(this);

  [DebuggerNonUserCode]
  public int AvatarID
  {
    get => this.avatarID_;
    set => this.avatarID_ = value;
  }

  [DebuggerNonUserCode]
  public int AvatarFrameID
  {
    get => this.avatarFrameID_;
    set => this.avatarFrameID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetAvatarResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetAvatarResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AvatarID == other.AvatarID && this.AvatarFrameID == other.AvatarFrameID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.AvatarID != 0)
    {
      int num2 = hashCode1;
      num1 = this.AvatarID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.AvatarFrameID != 0)
    {
      int num3 = hashCode1;
      num1 = this.AvatarFrameID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.AvatarID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.AvatarID);
    }
    if (this.AvatarFrameID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.AvatarFrameID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.AvatarID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AvatarID);
    if (this.AvatarFrameID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AvatarFrameID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetAvatarResponse other)
  {
    if (other == null)
      return;
    if (other.AvatarID != 0)
      this.AvatarID = other.AvatarID;
    if (other.AvatarFrameID != 0)
      this.AvatarFrameID = other.AvatarFrameID;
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
          this.AvatarID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.AvatarFrameID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

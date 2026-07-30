// Decompiled with JetBrains decompiler
// Type: Protos.SendMessageRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SendMessageRequest : 
  IMessage<SendMessageRequest>,
  IMessage,
  IEquatable<SendMessageRequest>,
  IDeepCloneable<SendMessageRequest>
{
  private static readonly MessageParser<SendMessageRequest> _parser = new MessageParser<SendMessageRequest>((Func<SendMessageRequest>) (() => new SendMessageRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ContentFieldNumber = 1;
  private ByteString content_ = ByteString.Empty;
  public const int TypeFieldNumber = 2;
  private RoomType type_;
  public const int TargetIDFieldNumber = 3;
  private string targetID_ = "";
  public const int RoomIDFieldNumber = 4;
  private string roomID_ = "";
  public const int TeamIdFieldNumber = 5;
  private long teamId_;

  [DebuggerNonUserCode]
  public static MessageParser<SendMessageRequest> Parser => SendMessageRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SendMessageRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SendMessageRequest()
  {
  }

  [DebuggerNonUserCode]
  public SendMessageRequest(SendMessageRequest other)
    : this()
  {
    this.content_ = other.content_;
    this.type_ = other.type_;
    this.targetID_ = other.targetID_;
    this.roomID_ = other.roomID_;
    this.teamId_ = other.teamId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SendMessageRequest Clone() => new SendMessageRequest(this);

  [DebuggerNonUserCode]
  public ByteString Content
  {
    get => this.content_;
    set => this.content_ = ProtoPreconditions.CheckNotNull<ByteString>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public RoomType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string TargetID
  {
    get => this.targetID_;
    set => this.targetID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string RoomID
  {
    get => this.roomID_;
    set => this.roomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public long TeamId
  {
    get => this.teamId_;
    set => this.teamId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SendMessageRequest);

  [DebuggerNonUserCode]
  public bool Equals(SendMessageRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Content != other.Content) && this.Type == other.Type && !(this.TargetID != other.TargetID) && !(this.RoomID != other.RoomID) && this.TeamId == other.TeamId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Content.Length != 0)
      hashCode ^= this.Content.GetHashCode();
    if (this.Type != RoomType.GlobalRoom)
      hashCode ^= this.Type.GetHashCode();
    if (this.TargetID.Length != 0)
      hashCode ^= this.TargetID.GetHashCode();
    if (this.RoomID.Length != 0)
      hashCode ^= this.RoomID.GetHashCode();
    if (this.TeamId != 0L)
      hashCode ^= this.TeamId.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Content.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteBytes(this.Content);
    }
    if (this.Type != RoomType.GlobalRoom)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Type);
    }
    if (this.TargetID.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.TargetID);
    }
    if (this.RoomID.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.RoomID);
    }
    if (this.TeamId != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.TeamId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Content.Length != 0)
      size += 1 + CodedOutputStream.ComputeBytesSize(this.Content);
    if (this.Type != RoomType.GlobalRoom)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.TargetID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.TargetID);
    if (this.RoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.RoomID);
    if (this.TeamId != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TeamId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SendMessageRequest other)
  {
    if (other == null)
      return;
    if (other.Content.Length != 0)
      this.Content = other.Content;
    if (other.Type != RoomType.GlobalRoom)
      this.Type = other.Type;
    if (other.TargetID.Length != 0)
      this.TargetID = other.TargetID;
    if (other.RoomID.Length != 0)
      this.RoomID = other.RoomID;
    if (other.TeamId != 0L)
      this.TeamId = other.TeamId;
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
          this.Content = input.ReadBytes();
          continue;
        case 16 /*0x10*/:
          this.Type = (RoomType) input.ReadEnum();
          continue;
        case 26:
          this.TargetID = input.ReadString();
          continue;
        case 34:
          this.RoomID = input.ReadString();
          continue;
        case 40:
          this.TeamId = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

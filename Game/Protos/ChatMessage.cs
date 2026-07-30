// Decompiled with JetBrains decompiler
// Type: Protos.ChatMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ChatMessage : 
  IMessage<ChatMessage>,
  IMessage,
  IEquatable<ChatMessage>,
  IDeepCloneable<ChatMessage>
{
  private static readonly MessageParser<ChatMessage> _parser = new MessageParser<ChatMessage>((Func<ChatMessage>) (() => new ChatMessage()));
  private UnknownFieldSet _unknownFields;
  public const int RoomIDFieldNumber = 1;
  private string roomID_ = "";
  public const int ContentFieldNumber = 2;
  private ByteString content_ = ByteString.Empty;
  public const int TimestampFieldNumber = 3;
  private long timestamp_;
  public const int UIDFieldNumber = 4;
  private string uID_ = "";
  public const int SenderNicknameFieldNumber = 5;
  private string senderNickname_ = "";
  public const int AvatarIDFieldNumber = 6;
  private int avatarID_;
  public const int AvatarFrameIDFieldNumber = 7;
  private int avatarFrameID_;
  public const int MessageIDFieldNumber = 8;
  private long messageID_;
  public const int TypeFieldNumber = 9;
  private RoomType type_;
  public const int IconFieldNumber = 10;
  private string icon_ = "";
  public const int IconFrameFieldNumber = 11;
  private string iconFrame_ = "";
  public const int TeamIdFieldNumber = 12;
  private long teamId_;
  public const int TitleFieldNumber = 13;
  private string title_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<ChatMessage> Parser => ChatMessage._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChatMessage.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChatMessage()
  {
  }

  [DebuggerNonUserCode]
  public ChatMessage(ChatMessage other)
    : this()
  {
    this.roomID_ = other.roomID_;
    this.content_ = other.content_;
    this.timestamp_ = other.timestamp_;
    this.uID_ = other.uID_;
    this.senderNickname_ = other.senderNickname_;
    this.avatarID_ = other.avatarID_;
    this.avatarFrameID_ = other.avatarFrameID_;
    this.messageID_ = other.messageID_;
    this.type_ = other.type_;
    this.icon_ = other.icon_;
    this.iconFrame_ = other.iconFrame_;
    this.teamId_ = other.teamId_;
    this.title_ = other.title_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChatMessage Clone() => new ChatMessage(this);

  [DebuggerNonUserCode]
  public string RoomID
  {
    get => this.roomID_;
    set => this.roomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public ByteString Content
  {
    get => this.content_;
    set => this.content_ = ProtoPreconditions.CheckNotNull<ByteString>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public long Timestamp
  {
    get => this.timestamp_;
    set => this.timestamp_ = value;
  }

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string SenderNickname
  {
    get => this.senderNickname_;
    set => this.senderNickname_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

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
  public long MessageID
  {
    get => this.messageID_;
    set => this.messageID_ = value;
  }

  [DebuggerNonUserCode]
  public RoomType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string Icon
  {
    get => this.icon_;
    set => this.icon_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string IconFrame
  {
    get => this.iconFrame_;
    set => this.iconFrame_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public long TeamId
  {
    get => this.teamId_;
    set => this.teamId_ = value;
  }

  [DebuggerNonUserCode]
  public string Title
  {
    get => this.title_;
    set => this.title_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChatMessage);

  [DebuggerNonUserCode]
  public bool Equals(ChatMessage other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.RoomID != other.RoomID) && !(this.Content != other.Content) && this.Timestamp == other.Timestamp && !(this.UID != other.UID) && !(this.SenderNickname != other.SenderNickname) && this.AvatarID == other.AvatarID && this.AvatarFrameID == other.AvatarFrameID && this.MessageID == other.MessageID && this.Type == other.Type && !(this.Icon != other.Icon) && !(this.IconFrame != other.IconFrame) && this.TeamId == other.TeamId && !(this.Title != other.Title) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RoomID.Length != 0)
      hashCode ^= this.RoomID.GetHashCode();
    if (this.Content.Length != 0)
      hashCode ^= this.Content.GetHashCode();
    if (this.Timestamp != 0L)
      hashCode ^= this.Timestamp.GetHashCode();
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.SenderNickname.Length != 0)
      hashCode ^= this.SenderNickname.GetHashCode();
    if (this.AvatarID != 0)
      hashCode ^= this.AvatarID.GetHashCode();
    if (this.AvatarFrameID != 0)
      hashCode ^= this.AvatarFrameID.GetHashCode();
    if (this.MessageID != 0L)
      hashCode ^= this.MessageID.GetHashCode();
    if (this.Type != RoomType.GlobalRoom)
      hashCode ^= this.Type.GetHashCode();
    if (this.Icon.Length != 0)
      hashCode ^= this.Icon.GetHashCode();
    if (this.IconFrame.Length != 0)
      hashCode ^= this.IconFrame.GetHashCode();
    if (this.TeamId != 0L)
      hashCode ^= this.TeamId.GetHashCode();
    if (this.Title.Length != 0)
      hashCode ^= this.Title.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RoomID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.RoomID);
    }
    if (this.Content.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteBytes(this.Content);
    }
    if (this.Timestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.Timestamp);
    }
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.UID);
    }
    if (this.SenderNickname.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.SenderNickname);
    }
    if (this.AvatarID != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.AvatarID);
    }
    if (this.AvatarFrameID != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.AvatarFrameID);
    }
    if (this.MessageID != 0L)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt64(this.MessageID);
    }
    if (this.Type != RoomType.GlobalRoom)
    {
      output.WriteRawTag((byte) 72);
      output.WriteEnum((int) this.Type);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 82);
      output.WriteString(this.Icon);
    }
    if (this.IconFrame.Length != 0)
    {
      output.WriteRawTag((byte) 90);
      output.WriteString(this.IconFrame);
    }
    if (this.TeamId != 0L)
    {
      output.WriteRawTag((byte) 96 /*0x60*/);
      output.WriteInt64(this.TeamId);
    }
    if (this.Title.Length != 0)
    {
      output.WriteRawTag((byte) 106);
      output.WriteString(this.Title);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.RoomID);
    if (this.Content.Length != 0)
      size += 1 + CodedOutputStream.ComputeBytesSize(this.Content);
    if (this.Timestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Timestamp);
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.SenderNickname.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SenderNickname);
    if (this.AvatarID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AvatarID);
    if (this.AvatarFrameID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AvatarFrameID);
    if (this.MessageID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.MessageID);
    if (this.Type != RoomType.GlobalRoom)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.IconFrame.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.IconFrame);
    if (this.TeamId != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TeamId);
    if (this.Title.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Title);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChatMessage other)
  {
    if (other == null)
      return;
    if (other.RoomID.Length != 0)
      this.RoomID = other.RoomID;
    if (other.Content.Length != 0)
      this.Content = other.Content;
    if (other.Timestamp != 0L)
      this.Timestamp = other.Timestamp;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.SenderNickname.Length != 0)
      this.SenderNickname = other.SenderNickname;
    if (other.AvatarID != 0)
      this.AvatarID = other.AvatarID;
    if (other.AvatarFrameID != 0)
      this.AvatarFrameID = other.AvatarFrameID;
    if (other.MessageID != 0L)
      this.MessageID = other.MessageID;
    if (other.Type != RoomType.GlobalRoom)
      this.Type = other.Type;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.IconFrame.Length != 0)
      this.IconFrame = other.IconFrame;
    if (other.TeamId != 0L)
      this.TeamId = other.TeamId;
    if (other.Title.Length != 0)
      this.Title = other.Title;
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
          this.RoomID = input.ReadString();
          continue;
        case 18:
          this.Content = input.ReadBytes();
          continue;
        case 24:
          this.Timestamp = input.ReadInt64();
          continue;
        case 34:
          this.UID = input.ReadString();
          continue;
        case 42:
          this.SenderNickname = input.ReadString();
          continue;
        case 48 /*0x30*/:
          this.AvatarID = input.ReadInt32();
          continue;
        case 56:
          this.AvatarFrameID = input.ReadInt32();
          continue;
        case 64 /*0x40*/:
          this.MessageID = input.ReadInt64();
          continue;
        case 72:
          this.Type = (RoomType) input.ReadEnum();
          continue;
        case 82:
          this.Icon = input.ReadString();
          continue;
        case 90:
          this.IconFrame = input.ReadString();
          continue;
        case 96 /*0x60*/:
          this.TeamId = input.ReadInt64();
          continue;
        case 106:
          this.Title = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

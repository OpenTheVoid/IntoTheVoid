// Decompiled with JetBrains decompiler
// Type: Protos.SceneRoomPlayerStatusPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SceneRoomPlayerStatusPush : 
  IMessage<SceneRoomPlayerStatusPush>,
  IMessage,
  IEquatable<SceneRoomPlayerStatusPush>,
  IDeepCloneable<SceneRoomPlayerStatusPush>
{
  private static readonly MessageParser<SceneRoomPlayerStatusPush> _parser = new MessageParser<SceneRoomPlayerStatusPush>((Func<SceneRoomPlayerStatusPush>) (() => new SceneRoomPlayerStatusPush()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private SceneRoomPlayerStatusPushType type_;
  public const int UIDFieldNumber = 2;
  private string uID_ = "";
  public const int PlayerStatusFieldNumber = 3;
  private SceneRoomPlayerStatus playerStatus_;

  [DebuggerNonUserCode]
  public static MessageParser<SceneRoomPlayerStatusPush> Parser
  {
    get => SceneRoomPlayerStatusPush._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[96 /*0x60*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneRoomPlayerStatusPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerStatusPush()
  {
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerStatusPush(SceneRoomPlayerStatusPush other)
    : this()
  {
    this.type_ = other.type_;
    this.uID_ = other.uID_;
    this.playerStatus_ = other.playerStatus_ != null ? other.playerStatus_.Clone() : (SceneRoomPlayerStatus) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerStatusPush Clone() => new SceneRoomPlayerStatusPush(this);

  [DebuggerNonUserCode]
  public SceneRoomPlayerStatusPushType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public SceneRoomPlayerStatus PlayerStatus
  {
    get => this.playerStatus_;
    set => this.playerStatus_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneRoomPlayerStatusPush);

  [DebuggerNonUserCode]
  public bool Equals(SceneRoomPlayerStatusPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && !(this.UID != other.UID) && object.Equals((object) this.PlayerStatus, (object) other.PlayerStatus) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Type != SceneRoomPlayerStatusPushType.SceneRoomJoin)
      hashCode ^= this.Type.GetHashCode();
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.playerStatus_ != null)
      hashCode ^= this.PlayerStatus.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != SceneRoomPlayerStatusPushType.SceneRoomJoin)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Type);
    }
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.UID);
    }
    if (this.playerStatus_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.PlayerStatus);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Type != SceneRoomPlayerStatusPushType.SceneRoomJoin)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.playerStatus_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PlayerStatus);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneRoomPlayerStatusPush other)
  {
    if (other == null)
      return;
    if (other.Type != SceneRoomPlayerStatusPushType.SceneRoomJoin)
      this.Type = other.Type;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.playerStatus_ != null)
    {
      if (this.playerStatus_ == null)
        this.PlayerStatus = new SceneRoomPlayerStatus();
      this.PlayerStatus.MergeFrom(other.PlayerStatus);
    }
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
          this.Type = (SceneRoomPlayerStatusPushType) input.ReadEnum();
          continue;
        case 18:
          this.UID = input.ReadString();
          continue;
        case 26:
          if (this.playerStatus_ == null)
            this.PlayerStatus = new SceneRoomPlayerStatus();
          input.ReadMessage((IMessage) this.PlayerStatus);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

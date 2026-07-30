// Decompiled with JetBrains decompiler
// Type: Protos.InviteJoinBackSceneRoomPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class InviteJoinBackSceneRoomPush : 
  IMessage<InviteJoinBackSceneRoomPush>,
  IMessage,
  IEquatable<InviteJoinBackSceneRoomPush>,
  IDeepCloneable<InviteJoinBackSceneRoomPush>
{
  private static readonly MessageParser<InviteJoinBackSceneRoomPush> _parser = new MessageParser<InviteJoinBackSceneRoomPush>((Func<InviteJoinBackSceneRoomPush>) (() => new InviteJoinBackSceneRoomPush()));
  private UnknownFieldSet _unknownFields;
  public const int AcceptFieldNumber = 1;
  private bool accept_;
  public const int NicknameFieldNumber = 2;
  private string nickname_ = "";
  public const int SceneRoomIDFieldNumber = 3;
  private string sceneRoomID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<InviteJoinBackSceneRoomPush> Parser
  {
    get => InviteJoinBackSceneRoomPush._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[102];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => InviteJoinBackSceneRoomPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public InviteJoinBackSceneRoomPush()
  {
  }

  [DebuggerNonUserCode]
  public InviteJoinBackSceneRoomPush(InviteJoinBackSceneRoomPush other)
    : this()
  {
    this.accept_ = other.accept_;
    this.nickname_ = other.nickname_;
    this.sceneRoomID_ = other.sceneRoomID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public InviteJoinBackSceneRoomPush Clone() => new InviteJoinBackSceneRoomPush(this);

  [DebuggerNonUserCode]
  public bool Accept
  {
    get => this.accept_;
    set => this.accept_ = value;
  }

  [DebuggerNonUserCode]
  public string Nickname
  {
    get => this.nickname_;
    set => this.nickname_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as InviteJoinBackSceneRoomPush);

  [DebuggerNonUserCode]
  public bool Equals(InviteJoinBackSceneRoomPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Accept == other.Accept && !(this.Nickname != other.Nickname) && !(this.SceneRoomID != other.SceneRoomID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Accept)
      hashCode ^= this.Accept.GetHashCode();
    if (this.Nickname.Length != 0)
      hashCode ^= this.Nickname.GetHashCode();
    if (this.SceneRoomID.Length != 0)
      hashCode ^= this.SceneRoomID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Accept)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.Accept);
    }
    if (this.Nickname.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Nickname);
    }
    if (this.SceneRoomID.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.SceneRoomID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Accept)
      size += 2;
    if (this.Nickname.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Nickname);
    if (this.SceneRoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(InviteJoinBackSceneRoomPush other)
  {
    if (other == null)
      return;
    if (other.Accept)
      this.Accept = other.Accept;
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
    if (other.SceneRoomID.Length != 0)
      this.SceneRoomID = other.SceneRoomID;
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
          this.Accept = input.ReadBool();
          continue;
        case 18:
          this.Nickname = input.ReadString();
          continue;
        case 26:
          this.SceneRoomID = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

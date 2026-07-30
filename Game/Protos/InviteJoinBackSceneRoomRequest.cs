// Decompiled with JetBrains decompiler
// Type: Protos.InviteJoinBackSceneRoomRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class InviteJoinBackSceneRoomRequest : 
  IMessage<InviteJoinBackSceneRoomRequest>,
  IMessage,
  IEquatable<InviteJoinBackSceneRoomRequest>,
  IDeepCloneable<InviteJoinBackSceneRoomRequest>
{
  private static readonly MessageParser<InviteJoinBackSceneRoomRequest> _parser = new MessageParser<InviteJoinBackSceneRoomRequest>((Func<InviteJoinBackSceneRoomRequest>) (() => new InviteJoinBackSceneRoomRequest()));
  private UnknownFieldSet _unknownFields;
  public const int AcceptFieldNumber = 1;
  private bool accept_;
  public const int UIDFieldNumber = 2;
  private string uID_ = "";
  public const int SceneRoomIDFieldNumber = 3;
  private string sceneRoomID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<InviteJoinBackSceneRoomRequest> Parser
  {
    get => InviteJoinBackSceneRoomRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[100];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => InviteJoinBackSceneRoomRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public InviteJoinBackSceneRoomRequest()
  {
  }

  [DebuggerNonUserCode]
  public InviteJoinBackSceneRoomRequest(InviteJoinBackSceneRoomRequest other)
    : this()
  {
    this.accept_ = other.accept_;
    this.uID_ = other.uID_;
    this.sceneRoomID_ = other.sceneRoomID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public InviteJoinBackSceneRoomRequest Clone() => new InviteJoinBackSceneRoomRequest(this);

  [DebuggerNonUserCode]
  public bool Accept
  {
    get => this.accept_;
    set => this.accept_ = value;
  }

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as InviteJoinBackSceneRoomRequest);

  [DebuggerNonUserCode]
  public bool Equals(InviteJoinBackSceneRoomRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Accept == other.Accept && !(this.UID != other.UID) && !(this.SceneRoomID != other.SceneRoomID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Accept)
      hashCode ^= this.Accept.GetHashCode();
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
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
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.UID);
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
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.SceneRoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(InviteJoinBackSceneRoomRequest other)
  {
    if (other == null)
      return;
    if (other.Accept)
      this.Accept = other.Accept;
    if (other.UID.Length != 0)
      this.UID = other.UID;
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
          this.UID = input.ReadString();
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

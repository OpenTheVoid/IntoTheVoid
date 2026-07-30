// Decompiled with JetBrains decompiler
// Type: Protos.CreateTownInteractiveRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CreateTownInteractiveRequest : 
  IMessage<CreateTownInteractiveRequest>,
  IMessage,
  IEquatable<CreateTownInteractiveRequest>,
  IDeepCloneable<CreateTownInteractiveRequest>
{
  private static readonly MessageParser<CreateTownInteractiveRequest> _parser = new MessageParser<CreateTownInteractiveRequest>((Func<CreateTownInteractiveRequest>) (() => new CreateTownInteractiveRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SceneRoomIDFieldNumber = 1;
  private string sceneRoomID_ = "";
  public const int InteractiveLevelIDFieldNumber = 2;
  private int interactiveLevelID_;
  public const int PosFieldNumber = 3;
  private PlayerPosition pos_;
  public const int RotFieldNumber = 4;
  private PlayerPosition rot_;

  [DebuggerNonUserCode]
  public static MessageParser<CreateTownInteractiveRequest> Parser
  {
    get => CreateTownInteractiveRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[114];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CreateTownInteractiveRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CreateTownInteractiveRequest()
  {
  }

  [DebuggerNonUserCode]
  public CreateTownInteractiveRequest(CreateTownInteractiveRequest other)
    : this()
  {
    this.sceneRoomID_ = other.sceneRoomID_;
    this.interactiveLevelID_ = other.interactiveLevelID_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (PlayerPosition) null;
    this.rot_ = other.rot_ != null ? other.rot_.Clone() : (PlayerPosition) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CreateTownInteractiveRequest Clone() => new CreateTownInteractiveRequest(this);

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int InteractiveLevelID
  {
    get => this.interactiveLevelID_;
    set => this.interactiveLevelID_ = value;
  }

  [DebuggerNonUserCode]
  public PlayerPosition Pos
  {
    get => this.pos_;
    set => this.pos_ = value;
  }

  [DebuggerNonUserCode]
  public PlayerPosition Rot
  {
    get => this.rot_;
    set => this.rot_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CreateTownInteractiveRequest);

  [DebuggerNonUserCode]
  public bool Equals(CreateTownInteractiveRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.SceneRoomID != other.SceneRoomID) && this.InteractiveLevelID == other.InteractiveLevelID && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this.Rot, (object) other.Rot) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SceneRoomID.Length != 0)
      hashCode ^= this.SceneRoomID.GetHashCode();
    if (this.InteractiveLevelID != 0)
      hashCode ^= this.InteractiveLevelID.GetHashCode();
    if (this.pos_ != null)
      hashCode ^= this.Pos.GetHashCode();
    if (this.rot_ != null)
      hashCode ^= this.Rot.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SceneRoomID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.SceneRoomID);
    }
    if (this.InteractiveLevelID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.InteractiveLevelID);
    }
    if (this.pos_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Pos);
    }
    if (this.rot_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.Rot);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SceneRoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomID);
    if (this.InteractiveLevelID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.InteractiveLevelID);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.rot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Rot);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CreateTownInteractiveRequest other)
  {
    if (other == null)
      return;
    if (other.SceneRoomID.Length != 0)
      this.SceneRoomID = other.SceneRoomID;
    if (other.InteractiveLevelID != 0)
      this.InteractiveLevelID = other.InteractiveLevelID;
    if (other.pos_ != null)
    {
      if (this.pos_ == null)
        this.Pos = new PlayerPosition();
      this.Pos.MergeFrom(other.Pos);
    }
    if (other.rot_ != null)
    {
      if (this.rot_ == null)
        this.Rot = new PlayerPosition();
      this.Rot.MergeFrom(other.Rot);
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
        case 10:
          this.SceneRoomID = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.InteractiveLevelID = input.ReadInt32();
          continue;
        case 26:
          if (this.pos_ == null)
            this.Pos = new PlayerPosition();
          input.ReadMessage((IMessage) this.Pos);
          continue;
        case 34:
          if (this.rot_ == null)
            this.Rot = new PlayerPosition();
          input.ReadMessage((IMessage) this.Rot);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

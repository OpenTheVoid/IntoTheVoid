// Decompiled with JetBrains decompiler
// Type: Protos.SceneInteractiveChangeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SceneInteractiveChangeRequest : 
  IMessage<SceneInteractiveChangeRequest>,
  IMessage,
  IEquatable<SceneInteractiveChangeRequest>,
  IDeepCloneable<SceneInteractiveChangeRequest>
{
  private static readonly MessageParser<SceneInteractiveChangeRequest> _parser = new MessageParser<SceneInteractiveChangeRequest>((Func<SceneInteractiveChangeRequest>) (() => new SceneInteractiveChangeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int StatusFieldNumber = 1;
  private RoomInteractiveStatus status_;
  public const int SceneRoomIDFieldNumber = 2;
  private string sceneRoomID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SceneInteractiveChangeRequest> Parser
  {
    get => SceneInteractiveChangeRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[104];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneInteractiveChangeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneInteractiveChangeRequest()
  {
  }

  [DebuggerNonUserCode]
  public SceneInteractiveChangeRequest(SceneInteractiveChangeRequest other)
    : this()
  {
    this.status_ = other.status_ != null ? other.status_.Clone() : (RoomInteractiveStatus) null;
    this.sceneRoomID_ = other.sceneRoomID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneInteractiveChangeRequest Clone() => new SceneInteractiveChangeRequest(this);

  [DebuggerNonUserCode]
  public RoomInteractiveStatus Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneInteractiveChangeRequest);

  [DebuggerNonUserCode]
  public bool Equals(SceneInteractiveChangeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Status, (object) other.Status) && !(this.SceneRoomID != other.SceneRoomID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.status_ != null)
      hashCode ^= this.Status.GetHashCode();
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
    if (this.status_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Status);
    }
    if (this.SceneRoomID.Length != 0)
    {
      output.WriteRawTag((byte) 18);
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
    if (this.status_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Status);
    if (this.SceneRoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneInteractiveChangeRequest other)
  {
    if (other == null)
      return;
    if (other.status_ != null)
    {
      if (this.status_ == null)
        this.Status = new RoomInteractiveStatus();
      this.Status.MergeFrom(other.Status);
    }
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
        case 10:
          if (this.status_ == null)
            this.Status = new RoomInteractiveStatus();
          input.ReadMessage((IMessage) this.Status);
          continue;
        case 18:
          this.SceneRoomID = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

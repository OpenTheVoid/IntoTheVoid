// Decompiled with JetBrains decompiler
// Type: Protos.DeleteTownInteractiveRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class DeleteTownInteractiveRequest : 
  IMessage<DeleteTownInteractiveRequest>,
  IMessage,
  IEquatable<DeleteTownInteractiveRequest>,
  IDeepCloneable<DeleteTownInteractiveRequest>
{
  private static readonly MessageParser<DeleteTownInteractiveRequest> _parser = new MessageParser<DeleteTownInteractiveRequest>((Func<DeleteTownInteractiveRequest>) (() => new DeleteTownInteractiveRequest()));
  private UnknownFieldSet _unknownFields;
  public const int InteractiveUIDFieldNumber = 1;
  private int interactiveUID_;
  public const int SceneRoomIDFieldNumber = 2;
  private string sceneRoomID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<DeleteTownInteractiveRequest> Parser
  {
    get => DeleteTownInteractiveRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[117];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => DeleteTownInteractiveRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public DeleteTownInteractiveRequest()
  {
  }

  [DebuggerNonUserCode]
  public DeleteTownInteractiveRequest(DeleteTownInteractiveRequest other)
    : this()
  {
    this.interactiveUID_ = other.interactiveUID_;
    this.sceneRoomID_ = other.sceneRoomID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public DeleteTownInteractiveRequest Clone() => new DeleteTownInteractiveRequest(this);

  [DebuggerNonUserCode]
  public int InteractiveUID
  {
    get => this.interactiveUID_;
    set => this.interactiveUID_ = value;
  }

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as DeleteTownInteractiveRequest);

  [DebuggerNonUserCode]
  public bool Equals(DeleteTownInteractiveRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.InteractiveUID == other.InteractiveUID && !(this.SceneRoomID != other.SceneRoomID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.InteractiveUID != 0)
      hashCode ^= this.InteractiveUID.GetHashCode();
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
    if (this.InteractiveUID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.InteractiveUID);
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
    if (this.InteractiveUID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.InteractiveUID);
    if (this.SceneRoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(DeleteTownInteractiveRequest other)
  {
    if (other == null)
      return;
    if (other.InteractiveUID != 0)
      this.InteractiveUID = other.InteractiveUID;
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
          this.InteractiveUID = input.ReadInt32();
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

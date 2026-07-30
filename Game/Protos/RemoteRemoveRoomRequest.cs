// Decompiled with JetBrains decompiler
// Type: Protos.RemoteRemoveRoomRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RemoteRemoveRoomRequest : 
  IMessage<RemoteRemoveRoomRequest>,
  IMessage,
  IEquatable<RemoteRemoveRoomRequest>,
  IDeepCloneable<RemoteRemoveRoomRequest>
{
  private static readonly MessageParser<RemoteRemoveRoomRequest> _parser = new MessageParser<RemoteRemoveRoomRequest>((Func<RemoteRemoveRoomRequest>) (() => new RemoteRemoveRoomRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RoomIDFieldNumber = 1;
  private string roomID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<RemoteRemoveRoomRequest> Parser => RemoteRemoveRoomRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GlobalReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RemoteRemoveRoomRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RemoteRemoveRoomRequest()
  {
  }

  [DebuggerNonUserCode]
  public RemoteRemoveRoomRequest(RemoteRemoveRoomRequest other)
    : this()
  {
    this.roomID_ = other.roomID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RemoteRemoveRoomRequest Clone() => new RemoteRemoveRoomRequest(this);

  [DebuggerNonUserCode]
  public string RoomID
  {
    get => this.roomID_;
    set => this.roomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RemoteRemoveRoomRequest);

  [DebuggerNonUserCode]
  public bool Equals(RemoteRemoveRoomRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.RoomID != other.RoomID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RoomID.Length != 0)
      hashCode ^= this.RoomID.GetHashCode();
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RemoteRemoveRoomRequest other)
  {
    if (other == null)
      return;
    if (other.RoomID.Length != 0)
      this.RoomID = other.RoomID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.RoomID = input.ReadString();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.ChangeTownInteractiveRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ChangeTownInteractiveRequest : 
  IMessage<ChangeTownInteractiveRequest>,
  IMessage,
  IEquatable<ChangeTownInteractiveRequest>,
  IDeepCloneable<ChangeTownInteractiveRequest>
{
  private static readonly MessageParser<ChangeTownInteractiveRequest> _parser = new MessageParser<ChangeTownInteractiveRequest>((Func<ChangeTownInteractiveRequest>) (() => new ChangeTownInteractiveRequest()));
  private UnknownFieldSet _unknownFields;
  public const int InteractiveUIDFieldNumber = 1;
  private int interactiveUID_;
  public const int TypeFieldNumber = 2;
  private string type_ = "";
  public const int SceneRoomIDFieldNumber = 3;
  private string sceneRoomID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<ChangeTownInteractiveRequest> Parser
  {
    get => ChangeTownInteractiveRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[116];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChangeTownInteractiveRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChangeTownInteractiveRequest()
  {
  }

  [DebuggerNonUserCode]
  public ChangeTownInteractiveRequest(ChangeTownInteractiveRequest other)
    : this()
  {
    this.interactiveUID_ = other.interactiveUID_;
    this.type_ = other.type_;
    this.sceneRoomID_ = other.sceneRoomID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChangeTownInteractiveRequest Clone() => new ChangeTownInteractiveRequest(this);

  [DebuggerNonUserCode]
  public int InteractiveUID
  {
    get => this.interactiveUID_;
    set => this.interactiveUID_ = value;
  }

  [DebuggerNonUserCode]
  public string Type
  {
    get => this.type_;
    set => this.type_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChangeTownInteractiveRequest);

  [DebuggerNonUserCode]
  public bool Equals(ChangeTownInteractiveRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.InteractiveUID == other.InteractiveUID && !(this.Type != other.Type) && !(this.SceneRoomID != other.SceneRoomID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.InteractiveUID != 0)
      hashCode ^= this.InteractiveUID.GetHashCode();
    if (this.Type.Length != 0)
      hashCode ^= this.Type.GetHashCode();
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
    if (this.Type.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Type);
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
    if (this.InteractiveUID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.InteractiveUID);
    if (this.Type.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Type);
    if (this.SceneRoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChangeTownInteractiveRequest other)
  {
    if (other == null)
      return;
    if (other.InteractiveUID != 0)
      this.InteractiveUID = other.InteractiveUID;
    if (other.Type.Length != 0)
      this.Type = other.Type;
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
          this.Type = input.ReadString();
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

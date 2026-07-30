// Decompiled with JetBrains decompiler
// Type: Protos.JoinSceneRoomResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class JoinSceneRoomResponse : 
  IMessage<JoinSceneRoomResponse>,
  IMessage,
  IEquatable<JoinSceneRoomResponse>,
  IDeepCloneable<JoinSceneRoomResponse>
{
  private static readonly MessageParser<JoinSceneRoomResponse> _parser = new MessageParser<JoinSceneRoomResponse>((Func<JoinSceneRoomResponse>) (() => new JoinSceneRoomResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SceneRoomIDFieldNumber = 1;
  private string sceneRoomID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<JoinSceneRoomResponse> Parser => JoinSceneRoomResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[86];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => JoinSceneRoomResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public JoinSceneRoomResponse()
  {
  }

  [DebuggerNonUserCode]
  public JoinSceneRoomResponse(JoinSceneRoomResponse other)
    : this()
  {
    this.sceneRoomID_ = other.sceneRoomID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public JoinSceneRoomResponse Clone() => new JoinSceneRoomResponse(this);

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as JoinSceneRoomResponse);

  [DebuggerNonUserCode]
  public bool Equals(JoinSceneRoomResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.SceneRoomID != other.SceneRoomID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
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
    if (this.SceneRoomID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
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
    if (this.SceneRoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(JoinSceneRoomResponse other)
  {
    if (other == null)
      return;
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
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.SceneRoomID = input.ReadString();
    }
  }
}

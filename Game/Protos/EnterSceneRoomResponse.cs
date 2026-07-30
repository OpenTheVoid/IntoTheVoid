// Decompiled with JetBrains decompiler
// Type: Protos.EnterSceneRoomResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EnterSceneRoomResponse : 
  IMessage<EnterSceneRoomResponse>,
  IMessage,
  IEquatable<EnterSceneRoomResponse>,
  IDeepCloneable<EnterSceneRoomResponse>
{
  private static readonly MessageParser<EnterSceneRoomResponse> _parser = new MessageParser<EnterSceneRoomResponse>((Func<EnterSceneRoomResponse>) (() => new EnterSceneRoomResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private SceneRoomType type_;
  public const int SceneRoomIDFieldNumber = 2;
  private string sceneRoomID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<EnterSceneRoomResponse> Parser => EnterSceneRoomResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[95];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EnterSceneRoomResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public EnterSceneRoomResponse()
  {
  }

  [DebuggerNonUserCode]
  public EnterSceneRoomResponse(EnterSceneRoomResponse other)
    : this()
  {
    this.type_ = other.type_;
    this.sceneRoomID_ = other.sceneRoomID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EnterSceneRoomResponse Clone() => new EnterSceneRoomResponse(this);

  [DebuggerNonUserCode]
  public SceneRoomType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EnterSceneRoomResponse);

  [DebuggerNonUserCode]
  public bool Equals(EnterSceneRoomResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && !(this.SceneRoomID != other.SceneRoomID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Type != SceneRoomType.SceneRoomGuild)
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
    if (this.Type != SceneRoomType.SceneRoomGuild)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Type);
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
    if (this.Type != SceneRoomType.SceneRoomGuild)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.SceneRoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EnterSceneRoomResponse other)
  {
    if (other == null)
      return;
    if (other.Type != SceneRoomType.SceneRoomGuild)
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
          this.Type = (SceneRoomType) input.ReadEnum();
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

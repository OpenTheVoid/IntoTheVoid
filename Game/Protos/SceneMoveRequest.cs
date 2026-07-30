// Decompiled with JetBrains decompiler
// Type: Protos.SceneMoveRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SceneMoveRequest : 
  IMessage<SceneMoveRequest>,
  IMessage,
  IEquatable<SceneMoveRequest>,
  IDeepCloneable<SceneMoveRequest>
{
  private static readonly MessageParser<SceneMoveRequest> _parser = new MessageParser<SceneMoveRequest>((Func<SceneMoveRequest>) (() => new SceneMoveRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SceneRoomIDFieldNumber = 1;
  private string sceneRoomID_ = "";
  public const int XFieldNumber = 2;
  private float x_;
  public const int YFieldNumber = 3;
  private float y_;
  public const int ZFieldNumber = 4;
  private float z_;

  [DebuggerNonUserCode]
  public static MessageParser<SceneMoveRequest> Parser => SceneMoveRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[92];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneMoveRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneMoveRequest()
  {
  }

  [DebuggerNonUserCode]
  public SceneMoveRequest(SceneMoveRequest other)
    : this()
  {
    this.sceneRoomID_ = other.sceneRoomID_;
    this.x_ = other.x_;
    this.y_ = other.y_;
    this.z_ = other.z_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneMoveRequest Clone() => new SceneMoveRequest(this);

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public float X
  {
    get => this.x_;
    set => this.x_ = value;
  }

  [DebuggerNonUserCode]
  public float Y
  {
    get => this.y_;
    set => this.y_ = value;
  }

  [DebuggerNonUserCode]
  public float Z
  {
    get => this.z_;
    set => this.z_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneMoveRequest);

  [DebuggerNonUserCode]
  public bool Equals(SceneMoveRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.SceneRoomID != other.SceneRoomID) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.X, other.X) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Y, other.Y) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Z, other.Z) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SceneRoomID.Length != 0)
      hashCode ^= this.SceneRoomID.GetHashCode();
    if ((double) this.X != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.X);
    if ((double) this.Y != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Y);
    if ((double) this.Z != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Z);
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
    if ((double) this.X != 0.0)
    {
      output.WriteRawTag((byte) 21);
      output.WriteFloat(this.X);
    }
    if ((double) this.Y != 0.0)
    {
      output.WriteRawTag((byte) 29);
      output.WriteFloat(this.Y);
    }
    if ((double) this.Z != 0.0)
    {
      output.WriteRawTag((byte) 37);
      output.WriteFloat(this.Z);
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
    if ((double) this.X != 0.0)
      size += 5;
    if ((double) this.Y != 0.0)
      size += 5;
    if ((double) this.Z != 0.0)
      size += 5;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneMoveRequest other)
  {
    if (other == null)
      return;
    if (other.SceneRoomID.Length != 0)
      this.SceneRoomID = other.SceneRoomID;
    if ((double) other.X != 0.0)
      this.X = other.X;
    if ((double) other.Y != 0.0)
      this.Y = other.Y;
    if ((double) other.Z != 0.0)
      this.Z = other.Z;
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
        case 21:
          this.X = input.ReadFloat();
          continue;
        case 29:
          this.Y = input.ReadFloat();
          continue;
        case 37:
          this.Z = input.ReadFloat();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.ScenePlayerActionRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ScenePlayerActionRequest : 
  IMessage<ScenePlayerActionRequest>,
  IMessage,
  IEquatable<ScenePlayerActionRequest>,
  IDeepCloneable<ScenePlayerActionRequest>
{
  private static readonly MessageParser<ScenePlayerActionRequest> _parser = new MessageParser<ScenePlayerActionRequest>((Func<ScenePlayerActionRequest>) (() => new ScenePlayerActionRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SceneRoomIDFieldNumber = 1;
  private string sceneRoomID_ = "";
  public const int TypeFieldNumber = 2;
  private SceneActionType type_;
  public const int ActionIDFieldNumber = 3;
  private string actionID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<ScenePlayerActionRequest> Parser => ScenePlayerActionRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[122];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ScenePlayerActionRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ScenePlayerActionRequest()
  {
  }

  [DebuggerNonUserCode]
  public ScenePlayerActionRequest(ScenePlayerActionRequest other)
    : this()
  {
    this.sceneRoomID_ = other.sceneRoomID_;
    this.type_ = other.type_;
    this.actionID_ = other.actionID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ScenePlayerActionRequest Clone() => new ScenePlayerActionRequest(this);

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public SceneActionType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string ActionID
  {
    get => this.actionID_;
    set => this.actionID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ScenePlayerActionRequest);

  [DebuggerNonUserCode]
  public bool Equals(ScenePlayerActionRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.SceneRoomID != other.SceneRoomID) && this.Type == other.Type && !(this.ActionID != other.ActionID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SceneRoomID.Length != 0)
      hashCode ^= this.SceneRoomID.GetHashCode();
    if (this.Type != SceneActionType.WheelExpression)
      hashCode ^= this.Type.GetHashCode();
    if (this.ActionID.Length != 0)
      hashCode ^= this.ActionID.GetHashCode();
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
    if (this.Type != SceneActionType.WheelExpression)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Type);
    }
    if (this.ActionID.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.ActionID);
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
    if (this.Type != SceneActionType.WheelExpression)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.ActionID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ActionID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ScenePlayerActionRequest other)
  {
    if (other == null)
      return;
    if (other.SceneRoomID.Length != 0)
      this.SceneRoomID = other.SceneRoomID;
    if (other.Type != SceneActionType.WheelExpression)
      this.Type = other.Type;
    if (other.ActionID.Length != 0)
      this.ActionID = other.ActionID;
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
          this.Type = (SceneActionType) input.ReadEnum();
          continue;
        case 26:
          this.ActionID = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

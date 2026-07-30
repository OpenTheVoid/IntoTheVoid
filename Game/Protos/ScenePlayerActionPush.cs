// Decompiled with JetBrains decompiler
// Type: Protos.ScenePlayerActionPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ScenePlayerActionPush : 
  IMessage<ScenePlayerActionPush>,
  IMessage,
  IEquatable<ScenePlayerActionPush>,
  IDeepCloneable<ScenePlayerActionPush>
{
  private static readonly MessageParser<ScenePlayerActionPush> _parser = new MessageParser<ScenePlayerActionPush>((Func<ScenePlayerActionPush>) (() => new ScenePlayerActionPush()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int TypeFieldNumber = 2;
  private SceneActionType type_;
  public const int ActionIDFieldNumber = 3;
  private string actionID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<ScenePlayerActionPush> Parser => ScenePlayerActionPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[124];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ScenePlayerActionPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public ScenePlayerActionPush()
  {
  }

  [DebuggerNonUserCode]
  public ScenePlayerActionPush(ScenePlayerActionPush other)
    : this()
  {
    this.uID_ = other.uID_;
    this.type_ = other.type_;
    this.actionID_ = other.actionID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ScenePlayerActionPush Clone() => new ScenePlayerActionPush(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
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
  public override bool Equals(object other) => this.Equals(other as ScenePlayerActionPush);

  [DebuggerNonUserCode]
  public bool Equals(ScenePlayerActionPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.Type == other.Type && !(this.ActionID != other.ActionID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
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
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.UID);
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
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.Type != SceneActionType.WheelExpression)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.ActionID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ActionID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ScenePlayerActionPush other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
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
          this.UID = input.ReadString();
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

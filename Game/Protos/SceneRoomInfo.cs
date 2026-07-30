// Decompiled with JetBrains decompiler
// Type: Protos.SceneRoomInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SceneRoomInfo : 
  IMessage<SceneRoomInfo>,
  IMessage,
  IEquatable<SceneRoomInfo>,
  IDeepCloneable<SceneRoomInfo>
{
  private static readonly MessageParser<SceneRoomInfo> _parser = new MessageParser<SceneRoomInfo>((Func<SceneRoomInfo>) (() => new SceneRoomInfo()));
  private UnknownFieldSet _unknownFields;
  public const int SceneRoomIDFieldNumber = 1;
  private string sceneRoomID_ = "";
  public const int NumFieldNumber = 2;
  private int num_;
  public const int PlayerNumFieldNumber = 3;
  private int playerNum_;

  [DebuggerNonUserCode]
  public static MessageParser<SceneRoomInfo> Parser => SceneRoomInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[108];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneRoomInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneRoomInfo()
  {
  }

  [DebuggerNonUserCode]
  public SceneRoomInfo(SceneRoomInfo other)
    : this()
  {
    this.sceneRoomID_ = other.sceneRoomID_;
    this.num_ = other.num_;
    this.playerNum_ = other.playerNum_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneRoomInfo Clone() => new SceneRoomInfo(this);

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Num
  {
    get => this.num_;
    set => this.num_ = value;
  }

  [DebuggerNonUserCode]
  public int PlayerNum
  {
    get => this.playerNum_;
    set => this.playerNum_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneRoomInfo);

  [DebuggerNonUserCode]
  public bool Equals(SceneRoomInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.SceneRoomID != other.SceneRoomID) && this.Num == other.Num && this.PlayerNum == other.PlayerNum && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SceneRoomID.Length != 0)
      hashCode ^= this.SceneRoomID.GetHashCode();
    if (this.Num != 0)
      hashCode ^= this.Num.GetHashCode();
    if (this.PlayerNum != 0)
      hashCode ^= this.PlayerNum.GetHashCode();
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
    if (this.Num != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Num);
    }
    if (this.PlayerNum != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.PlayerNum);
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
    if (this.Num != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Num);
    if (this.PlayerNum != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PlayerNum);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneRoomInfo other)
  {
    if (other == null)
      return;
    if (other.SceneRoomID.Length != 0)
      this.SceneRoomID = other.SceneRoomID;
    if (other.Num != 0)
      this.Num = other.Num;
    if (other.PlayerNum != 0)
      this.PlayerNum = other.PlayerNum;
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
          this.Num = input.ReadInt32();
          continue;
        case 24:
          this.PlayerNum = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.TownInteractiveInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class TownInteractiveInfo : 
  IMessage<TownInteractiveInfo>,
  IMessage,
  IEquatable<TownInteractiveInfo>,
  IDeepCloneable<TownInteractiveInfo>
{
  private static readonly MessageParser<TownInteractiveInfo> _parser = new MessageParser<TownInteractiveInfo>((Func<TownInteractiveInfo>) (() => new TownInteractiveInfo()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int InteractiveUIDFieldNumber = 2;
  private int interactiveUID_;
  public const int InteractiveLevelIDFieldNumber = 3;
  private int interactiveLevelID_;
  public const int PosFieldNumber = 4;
  private PlayerPosition pos_;
  public const int RotFieldNumber = 5;
  private PlayerPosition rot_;
  public const int TypeFieldNumber = 6;
  private string type_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<TownInteractiveInfo> Parser => TownInteractiveInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[113];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TownInteractiveInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public TownInteractiveInfo()
  {
  }

  [DebuggerNonUserCode]
  public TownInteractiveInfo(TownInteractiveInfo other)
    : this()
  {
    this.uID_ = other.uID_;
    this.interactiveUID_ = other.interactiveUID_;
    this.interactiveLevelID_ = other.interactiveLevelID_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (PlayerPosition) null;
    this.rot_ = other.rot_ != null ? other.rot_.Clone() : (PlayerPosition) null;
    this.type_ = other.type_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TownInteractiveInfo Clone() => new TownInteractiveInfo(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int InteractiveUID
  {
    get => this.interactiveUID_;
    set => this.interactiveUID_ = value;
  }

  [DebuggerNonUserCode]
  public int InteractiveLevelID
  {
    get => this.interactiveLevelID_;
    set => this.interactiveLevelID_ = value;
  }

  [DebuggerNonUserCode]
  public PlayerPosition Pos
  {
    get => this.pos_;
    set => this.pos_ = value;
  }

  [DebuggerNonUserCode]
  public PlayerPosition Rot
  {
    get => this.rot_;
    set => this.rot_ = value;
  }

  [DebuggerNonUserCode]
  public string Type
  {
    get => this.type_;
    set => this.type_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TownInteractiveInfo);

  [DebuggerNonUserCode]
  public bool Equals(TownInteractiveInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.InteractiveUID == other.InteractiveUID && this.InteractiveLevelID == other.InteractiveLevelID && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this.Rot, (object) other.Rot) && !(this.Type != other.Type) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.InteractiveUID != 0)
      hashCode ^= this.InteractiveUID.GetHashCode();
    if (this.InteractiveLevelID != 0)
      hashCode ^= this.InteractiveLevelID.GetHashCode();
    if (this.pos_ != null)
      hashCode ^= this.Pos.GetHashCode();
    if (this.rot_ != null)
      hashCode ^= this.Rot.GetHashCode();
    if (this.Type.Length != 0)
      hashCode ^= this.Type.GetHashCode();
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
    if (this.InteractiveUID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.InteractiveUID);
    }
    if (this.InteractiveLevelID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.InteractiveLevelID);
    }
    if (this.pos_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.Pos);
    }
    if (this.rot_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.Rot);
    }
    if (this.Type.Length != 0)
    {
      output.WriteRawTag((byte) 50);
      output.WriteString(this.Type);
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
    if (this.InteractiveUID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.InteractiveUID);
    if (this.InteractiveLevelID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.InteractiveLevelID);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.rot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Rot);
    if (this.Type.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Type);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TownInteractiveInfo other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.InteractiveUID != 0)
      this.InteractiveUID = other.InteractiveUID;
    if (other.InteractiveLevelID != 0)
      this.InteractiveLevelID = other.InteractiveLevelID;
    if (other.pos_ != null)
    {
      if (this.pos_ == null)
        this.Pos = new PlayerPosition();
      this.Pos.MergeFrom(other.Pos);
    }
    if (other.rot_ != null)
    {
      if (this.rot_ == null)
        this.Rot = new PlayerPosition();
      this.Rot.MergeFrom(other.Rot);
    }
    if (other.Type.Length != 0)
      this.Type = other.Type;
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
          this.InteractiveUID = input.ReadInt32();
          continue;
        case 24:
          this.InteractiveLevelID = input.ReadInt32();
          continue;
        case 34:
          if (this.pos_ == null)
            this.Pos = new PlayerPosition();
          input.ReadMessage((IMessage) this.Pos);
          continue;
        case 42:
          if (this.rot_ == null)
            this.Rot = new PlayerPosition();
          input.ReadMessage((IMessage) this.Rot);
          continue;
        case 50:
          this.Type = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

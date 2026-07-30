// Decompiled with JetBrains decompiler
// Type: Protos.FurnitureItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FurnitureItem : 
  IMessage<FurnitureItem>,
  IMessage,
  IEquatable<FurnitureItem>,
  IDeepCloneable<FurnitureItem>
{
  private static readonly MessageParser<FurnitureItem> _parser = new MessageParser<FurnitureItem>((Func<FurnitureItem>) (() => new FurnitureItem()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int SeqIDFieldNumber = 2;
  private long seqID_;
  public const int FurnitureIDFieldNumber = 3;
  private int furnitureID_;
  public const int PosFieldNumber = 4;
  private Vec3 pos_;
  public const int RotFieldNumber = 5;
  private Vec3 rot_;
  public const int ParamFieldNumber = 6;
  private long param_;
  public const int FurniturePropIdFieldNumber = 7;
  private int furniturePropId_;

  [DebuggerNonUserCode]
  public static MessageParser<FurnitureItem> Parser => FurnitureItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FurnitureReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FurnitureItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public FurnitureItem()
  {
  }

  [DebuggerNonUserCode]
  public FurnitureItem(FurnitureItem other)
    : this()
  {
    this.uID_ = other.uID_;
    this.seqID_ = other.seqID_;
    this.furnitureID_ = other.furnitureID_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (Vec3) null;
    this.rot_ = other.rot_ != null ? other.rot_.Clone() : (Vec3) null;
    this.param_ = other.param_;
    this.furniturePropId_ = other.furniturePropId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FurnitureItem Clone() => new FurnitureItem(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public long SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int FurnitureID
  {
    get => this.furnitureID_;
    set => this.furnitureID_ = value;
  }

  [DebuggerNonUserCode]
  public Vec3 Pos
  {
    get => this.pos_;
    set => this.pos_ = value;
  }

  [DebuggerNonUserCode]
  public Vec3 Rot
  {
    get => this.rot_;
    set => this.rot_ = value;
  }

  [DebuggerNonUserCode]
  public long Param
  {
    get => this.param_;
    set => this.param_ = value;
  }

  [DebuggerNonUserCode]
  public int FurniturePropId
  {
    get => this.furniturePropId_;
    set => this.furniturePropId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FurnitureItem);

  [DebuggerNonUserCode]
  public bool Equals(FurnitureItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.SeqID == other.SeqID && this.FurnitureID == other.FurnitureID && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this.Rot, (object) other.Rot) && this.Param == other.Param && this.FurniturePropId == other.FurniturePropId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.SeqID != 0L)
      hashCode ^= this.SeqID.GetHashCode();
    if (this.FurnitureID != 0)
      hashCode ^= this.FurnitureID.GetHashCode();
    if (this.pos_ != null)
      hashCode ^= this.Pos.GetHashCode();
    if (this.rot_ != null)
      hashCode ^= this.Rot.GetHashCode();
    if (this.Param != 0L)
      hashCode ^= this.Param.GetHashCode();
    if (this.FurniturePropId != 0)
      hashCode ^= this.FurniturePropId.GetHashCode();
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
    if (this.SeqID != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.SeqID);
    }
    if (this.FurnitureID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.FurnitureID);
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
    if (this.Param != 0L)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt64(this.Param);
    }
    if (this.FurniturePropId != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.FurniturePropId);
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
    if (this.SeqID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.SeqID);
    if (this.FurnitureID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FurnitureID);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.rot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Rot);
    if (this.Param != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Param);
    if (this.FurniturePropId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FurniturePropId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FurnitureItem other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.SeqID != 0L)
      this.SeqID = other.SeqID;
    if (other.FurnitureID != 0)
      this.FurnitureID = other.FurnitureID;
    if (other.pos_ != null)
    {
      if (this.pos_ == null)
        this.Pos = new Vec3();
      this.Pos.MergeFrom(other.Pos);
    }
    if (other.rot_ != null)
    {
      if (this.rot_ == null)
        this.Rot = new Vec3();
      this.Rot.MergeFrom(other.Rot);
    }
    if (other.Param != 0L)
      this.Param = other.Param;
    if (other.FurniturePropId != 0)
      this.FurniturePropId = other.FurniturePropId;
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
          this.SeqID = input.ReadInt64();
          continue;
        case 24:
          this.FurnitureID = input.ReadInt32();
          continue;
        case 34:
          if (this.pos_ == null)
            this.Pos = new Vec3();
          input.ReadMessage((IMessage) this.Pos);
          continue;
        case 42:
          if (this.rot_ == null)
            this.Rot = new Vec3();
          input.ReadMessage((IMessage) this.Rot);
          continue;
        case 48 /*0x30*/:
          this.Param = input.ReadInt64();
          continue;
        case 56:
          this.FurniturePropId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

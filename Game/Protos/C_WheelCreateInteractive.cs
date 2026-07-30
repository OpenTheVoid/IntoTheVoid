// Decompiled with JetBrains decompiler
// Type: Protos.C_WheelCreateInteractive
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class C_WheelCreateInteractive : 
  IMessage<C_WheelCreateInteractive>,
  IMessage,
  IEquatable<C_WheelCreateInteractive>,
  IDeepCloneable<C_WheelCreateInteractive>
{
  private static readonly MessageParser<C_WheelCreateInteractive> _parser = new MessageParser<C_WheelCreateInteractive>((Func<C_WheelCreateInteractive>) (() => new C_WheelCreateInteractive()));
  private UnknownFieldSet _unknownFields;
  public const int LevelIdFieldNumber = 1;
  private int levelId_;
  public const int PosFieldNumber = 2;
  private v3 pos_;
  public const int RotFieldNumber = 3;
  private v3 rot_;

  [DebuggerNonUserCode]
  public static MessageParser<C_WheelCreateInteractive> Parser => C_WheelCreateInteractive._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[58];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => C_WheelCreateInteractive.Descriptor;
  }

  [DebuggerNonUserCode]
  public C_WheelCreateInteractive()
  {
  }

  [DebuggerNonUserCode]
  public C_WheelCreateInteractive(C_WheelCreateInteractive other)
    : this()
  {
    this.levelId_ = other.levelId_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (v3) null;
    this.rot_ = other.rot_ != null ? other.rot_.Clone() : (v3) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public C_WheelCreateInteractive Clone() => new C_WheelCreateInteractive(this);

  [DebuggerNonUserCode]
  public int LevelId
  {
    get => this.levelId_;
    set => this.levelId_ = value;
  }

  [DebuggerNonUserCode]
  public v3 Pos
  {
    get => this.pos_;
    set => this.pos_ = value;
  }

  [DebuggerNonUserCode]
  public v3 Rot
  {
    get => this.rot_;
    set => this.rot_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as C_WheelCreateInteractive);

  [DebuggerNonUserCode]
  public bool Equals(C_WheelCreateInteractive other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelId == other.LevelId && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this.Rot, (object) other.Rot) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.LevelId != 0)
      hashCode ^= this.LevelId.GetHashCode();
    if (this.pos_ != null)
      hashCode ^= this.Pos.GetHashCode();
    if (this.rot_ != null)
      hashCode ^= this.Rot.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LevelId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.LevelId);
    }
    if (this.pos_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Pos);
    }
    if (this.rot_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Rot);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.LevelId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LevelId);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.rot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Rot);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(C_WheelCreateInteractive other)
  {
    if (other == null)
      return;
    if (other.LevelId != 0)
      this.LevelId = other.LevelId;
    if (other.pos_ != null)
    {
      if (this.pos_ == null)
        this.Pos = new v3();
      this.Pos.MergeFrom(other.Pos);
    }
    if (other.rot_ != null)
    {
      if (this.rot_ == null)
        this.Rot = new v3();
      this.Rot.MergeFrom(other.Rot);
    }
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
          this.LevelId = input.ReadInt32();
          continue;
        case 18:
          if (this.pos_ == null)
            this.Pos = new v3();
          input.ReadMessage((IMessage) this.Pos);
          continue;
        case 26:
          if (this.rot_ == null)
            this.Rot = new v3();
          input.ReadMessage((IMessage) this.Rot);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

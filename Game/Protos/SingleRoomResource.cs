// Decompiled with JetBrains decompiler
// Type: Protos.SingleRoomResource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SingleRoomResource : 
  IMessage<SingleRoomResource>,
  IMessage,
  IEquatable<SingleRoomResource>,
  IDeepCloneable<SingleRoomResource>
{
  private static readonly MessageParser<SingleRoomResource> _parser = new MessageParser<SingleRoomResource>((Func<SingleRoomResource>) (() => new SingleRoomResource()));
  private UnknownFieldSet _unknownFields;
  public const int RoomIDFieldNumber = 1;
  private int roomID_;
  public const int ResIDFieldNumber = 2;
  private int resID_;

  [DebuggerNonUserCode]
  public static MessageParser<SingleRoomResource> Parser => SingleRoomResource._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[16 /*0x10*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SingleRoomResource.Descriptor;
  }

  [DebuggerNonUserCode]
  public SingleRoomResource()
  {
  }

  [DebuggerNonUserCode]
  public SingleRoomResource(SingleRoomResource other)
    : this()
  {
    this.roomID_ = other.roomID_;
    this.resID_ = other.resID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SingleRoomResource Clone() => new SingleRoomResource(this);

  [DebuggerNonUserCode]
  public int RoomID
  {
    get => this.roomID_;
    set => this.roomID_ = value;
  }

  [DebuggerNonUserCode]
  public int ResID
  {
    get => this.resID_;
    set => this.resID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SingleRoomResource);

  [DebuggerNonUserCode]
  public bool Equals(SingleRoomResource other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RoomID == other.RoomID && this.ResID == other.ResID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.RoomID != 0)
    {
      int num2 = hashCode1;
      num1 = this.RoomID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ResID != 0)
    {
      int num3 = hashCode1;
      num1 = this.ResID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RoomID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RoomID);
    }
    if (this.ResID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ResID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RoomID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RoomID);
    if (this.ResID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ResID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SingleRoomResource other)
  {
    if (other == null)
      return;
    if (other.RoomID != 0)
      this.RoomID = other.RoomID;
    if (other.ResID != 0)
      this.ResID = other.ResID;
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
          this.RoomID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ResID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

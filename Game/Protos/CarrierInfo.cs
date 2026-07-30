// Decompiled with JetBrains decompiler
// Type: Protos.CarrierInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CarrierInfo : 
  IMessage<CarrierInfo>,
  IMessage,
  IEquatable<CarrierInfo>,
  IDeepCloneable<CarrierInfo>
{
  private static readonly MessageParser<CarrierInfo> _parser = new MessageParser<CarrierInfo>((Func<CarrierInfo>) (() => new CarrierInfo()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int GroupIDFieldNumber = 2;
  private int groupID_;

  [DebuggerNonUserCode]
  public static MessageParser<CarrierInfo> Parser => CarrierInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[45];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CarrierInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public CarrierInfo()
  {
  }

  [DebuggerNonUserCode]
  public CarrierInfo(CarrierInfo other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.groupID_ = other.groupID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CarrierInfo Clone() => new CarrierInfo(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int GroupID
  {
    get => this.groupID_;
    set => this.groupID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CarrierInfo);

  [DebuggerNonUserCode]
  public bool Equals(CarrierInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.GroupID == other.GroupID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.SeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.SeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.GroupID != 0)
    {
      int num3 = hashCode1;
      num1 = this.GroupID;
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
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.GroupID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.GroupID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.GroupID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GroupID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CarrierInfo other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.GroupID != 0)
      this.GroupID = other.GroupID;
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
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.GroupID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

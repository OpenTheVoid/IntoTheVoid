// Decompiled with JetBrains decompiler
// Type: Protos.SkinChangeAccessoryRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SkinChangeAccessoryRequest : 
  IMessage<SkinChangeAccessoryRequest>,
  IMessage,
  IEquatable<SkinChangeAccessoryRequest>,
  IDeepCloneable<SkinChangeAccessoryRequest>
{
  private static readonly MessageParser<SkinChangeAccessoryRequest> _parser = new MessageParser<SkinChangeAccessoryRequest>((Func<SkinChangeAccessoryRequest>) (() => new SkinChangeAccessoryRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int SkinIDFieldNumber = 2;
  private int skinID_;
  public const int AccessoryIDFieldNumber = 3;
  private int accessoryID_;
  public const int PosIndexFieldNumber = 4;
  private int posIndex_;

  [DebuggerNonUserCode]
  public static MessageParser<SkinChangeAccessoryRequest> Parser
  {
    get => SkinChangeAccessoryRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[170];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SkinChangeAccessoryRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SkinChangeAccessoryRequest()
  {
  }

  [DebuggerNonUserCode]
  public SkinChangeAccessoryRequest(SkinChangeAccessoryRequest other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.skinID_ = other.skinID_;
    this.accessoryID_ = other.accessoryID_;
    this.posIndex_ = other.posIndex_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SkinChangeAccessoryRequest Clone() => new SkinChangeAccessoryRequest(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int SkinID
  {
    get => this.skinID_;
    set => this.skinID_ = value;
  }

  [DebuggerNonUserCode]
  public int AccessoryID
  {
    get => this.accessoryID_;
    set => this.accessoryID_ = value;
  }

  [DebuggerNonUserCode]
  public int PosIndex
  {
    get => this.posIndex_;
    set => this.posIndex_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SkinChangeAccessoryRequest);

  [DebuggerNonUserCode]
  public bool Equals(SkinChangeAccessoryRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.SkinID == other.SkinID && this.AccessoryID == other.AccessoryID && this.PosIndex == other.PosIndex && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.SkinID != 0)
    {
      int num3 = hashCode1;
      num1 = this.SkinID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.AccessoryID != 0)
    {
      int num4 = hashCode1;
      num1 = this.AccessoryID;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.PosIndex != 0)
    {
      int num5 = hashCode1;
      num1 = this.PosIndex;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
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
    if (this.SkinID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SkinID);
    }
    if (this.AccessoryID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.AccessoryID);
    }
    if (this.PosIndex != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.PosIndex);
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
    if (this.SkinID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SkinID);
    if (this.AccessoryID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AccessoryID);
    if (this.PosIndex != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PosIndex);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SkinChangeAccessoryRequest other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.SkinID != 0)
      this.SkinID = other.SkinID;
    if (other.AccessoryID != 0)
      this.AccessoryID = other.AccessoryID;
    if (other.PosIndex != 0)
      this.PosIndex = other.PosIndex;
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
          this.SkinID = input.ReadInt32();
          continue;
        case 24:
          this.AccessoryID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.PosIndex = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

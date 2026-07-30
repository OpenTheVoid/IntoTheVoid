// Decompiled with JetBrains decompiler
// Type: Protos.PetLockResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PetLockResponse : 
  IMessage<PetLockResponse>,
  IMessage,
  IEquatable<PetLockResponse>,
  IDeepCloneable<PetLockResponse>
{
  private static readonly MessageParser<PetLockResponse> _parser = new MessageParser<PetLockResponse>((Func<PetLockResponse>) (() => new PetLockResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PetSeqIDFieldNumber = 1;
  private int petSeqID_;
  public const int LockFieldNumber = 2;
  private bool lock_;

  [DebuggerNonUserCode]
  public static MessageParser<PetLockResponse> Parser => PetLockResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetLockResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetLockResponse()
  {
  }

  [DebuggerNonUserCode]
  public PetLockResponse(PetLockResponse other)
    : this()
  {
    this.petSeqID_ = other.petSeqID_;
    this.lock_ = other.lock_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetLockResponse Clone() => new PetLockResponse(this);

  [DebuggerNonUserCode]
  public int PetSeqID
  {
    get => this.petSeqID_;
    set => this.petSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public bool Lock
  {
    get => this.lock_;
    set => this.lock_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetLockResponse);

  [DebuggerNonUserCode]
  public bool Equals(PetLockResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.PetSeqID == other.PetSeqID && this.Lock == other.Lock && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PetSeqID != 0)
      hashCode ^= this.PetSeqID.GetHashCode();
    if (this.Lock)
      hashCode ^= this.Lock.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.PetSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.PetSeqID);
    }
    if (this.Lock)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.Lock);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PetSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PetSeqID);
    if (this.Lock)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetLockResponse other)
  {
    if (other == null)
      return;
    if (other.PetSeqID != 0)
      this.PetSeqID = other.PetSeqID;
    if (other.Lock)
      this.Lock = other.Lock;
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
          this.PetSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Lock = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

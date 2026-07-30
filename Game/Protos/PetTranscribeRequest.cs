// Decompiled with JetBrains decompiler
// Type: Protos.PetTranscribeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PetTranscribeRequest : 
  IMessage<PetTranscribeRequest>,
  IMessage,
  IEquatable<PetTranscribeRequest>,
  IDeepCloneable<PetTranscribeRequest>
{
  private static readonly MessageParser<PetTranscribeRequest> _parser = new MessageParser<PetTranscribeRequest>((Func<PetTranscribeRequest>) (() => new PetTranscribeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PetSeqIDFieldNumber = 1;
  private int petSeqID_;

  [DebuggerNonUserCode]
  public static MessageParser<PetTranscribeRequest> Parser => PetTranscribeRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetTranscribeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetTranscribeRequest()
  {
  }

  [DebuggerNonUserCode]
  public PetTranscribeRequest(PetTranscribeRequest other)
    : this()
  {
    this.petSeqID_ = other.petSeqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetTranscribeRequest Clone() => new PetTranscribeRequest(this);

  [DebuggerNonUserCode]
  public int PetSeqID
  {
    get => this.petSeqID_;
    set => this.petSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetTranscribeRequest);

  [DebuggerNonUserCode]
  public bool Equals(PetTranscribeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.PetSeqID == other.PetSeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PetSeqID != 0)
      hashCode ^= this.PetSeqID.GetHashCode();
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetTranscribeRequest other)
  {
    if (other == null)
      return;
    if (other.PetSeqID != 0)
      this.PetSeqID = other.PetSeqID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.PetSeqID = input.ReadInt32();
    }
  }
}

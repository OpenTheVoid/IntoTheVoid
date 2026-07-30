// Decompiled with JetBrains decompiler
// Type: Protos.PutAwayTheFurnitureRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PutAwayTheFurnitureRequest : 
  IMessage<PutAwayTheFurnitureRequest>,
  IMessage,
  IEquatable<PutAwayTheFurnitureRequest>,
  IDeepCloneable<PutAwayTheFurnitureRequest>
{
  private static readonly MessageParser<PutAwayTheFurnitureRequest> _parser = new MessageParser<PutAwayTheFurnitureRequest>((Func<PutAwayTheFurnitureRequest>) (() => new PutAwayTheFurnitureRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private int type_;
  public const int SeqIDFieldNumber = 2;
  private long seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<PutAwayTheFurnitureRequest> Parser
  {
    get => PutAwayTheFurnitureRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => FurnitureReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PutAwayTheFurnitureRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public PutAwayTheFurnitureRequest()
  {
  }

  [DebuggerNonUserCode]
  public PutAwayTheFurnitureRequest(PutAwayTheFurnitureRequest other)
    : this()
  {
    this.type_ = other.type_;
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PutAwayTheFurnitureRequest Clone() => new PutAwayTheFurnitureRequest(this);

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public long SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PutAwayTheFurnitureRequest);

  [DebuggerNonUserCode]
  public bool Equals(PutAwayTheFurnitureRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Type != 0)
      hashCode ^= this.Type.GetHashCode();
    if (this.SeqID != 0L)
      hashCode ^= this.SeqID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Type);
    }
    if (this.SeqID != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.SeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Type != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this.SeqID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PutAwayTheFurnitureRequest other)
  {
    if (other == null)
      return;
    if (other.Type != 0)
      this.Type = other.Type;
    if (other.SeqID != 0L)
      this.SeqID = other.SeqID;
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
          this.Type = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SeqID = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

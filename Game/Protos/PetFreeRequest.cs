// Decompiled with JetBrains decompiler
// Type: Protos.PetFreeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PetFreeRequest : 
  IMessage<PetFreeRequest>,
  IMessage,
  IEquatable<PetFreeRequest>,
  IDeepCloneable<PetFreeRequest>
{
  private static readonly MessageParser<PetFreeRequest> _parser = new MessageParser<PetFreeRequest>((Func<PetFreeRequest>) (() => new PetFreeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PetSeqIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_petSeqIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> petSeqIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<PetFreeRequest> Parser => PetFreeRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetFreeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetFreeRequest()
  {
  }

  [DebuggerNonUserCode]
  public PetFreeRequest(PetFreeRequest other)
    : this()
  {
    this.petSeqIDs_ = other.petSeqIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetFreeRequest Clone() => new PetFreeRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> PetSeqIDs => this.petSeqIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetFreeRequest);

  [DebuggerNonUserCode]
  public bool Equals(PetFreeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.petSeqIDs_.Equals(other.petSeqIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.petSeqIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.petSeqIDs_.WriteTo(output, PetFreeRequest._repeated_petSeqIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.petSeqIDs_.CalculateSize(PetFreeRequest._repeated_petSeqIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetFreeRequest other)
  {
    if (other == null)
      return;
    this.petSeqIDs_.Add((IEnumerable<int>) other.petSeqIDs_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.petSeqIDs_.AddEntriesFrom(input, PetFreeRequest._repeated_petSeqIDs_codec);
    }
  }
}

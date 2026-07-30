// Decompiled with JetBrains decompiler
// Type: Protos.PetIncubationRequest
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

public sealed class PetIncubationRequest : 
  IMessage<PetIncubationRequest>,
  IMessage,
  IEquatable<PetIncubationRequest>,
  IDeepCloneable<PetIncubationRequest>
{
  private static readonly MessageParser<PetIncubationRequest> _parser = new MessageParser<PetIncubationRequest>((Func<PetIncubationRequest>) (() => new PetIncubationRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PetEggItemIDFieldNumber = 1;
  private int petEggItemID_;
  public const int PetSliceIDsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_petSliceIDs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> petSliceIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<PetIncubationRequest> Parser => PetIncubationRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetIncubationRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetIncubationRequest()
  {
  }

  [DebuggerNonUserCode]
  public PetIncubationRequest(PetIncubationRequest other)
    : this()
  {
    this.petEggItemID_ = other.petEggItemID_;
    this.petSliceIDs_ = other.petSliceIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetIncubationRequest Clone() => new PetIncubationRequest(this);

  [DebuggerNonUserCode]
  public int PetEggItemID
  {
    get => this.petEggItemID_;
    set => this.petEggItemID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> PetSliceIDs => this.petSliceIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetIncubationRequest);

  [DebuggerNonUserCode]
  public bool Equals(PetIncubationRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.PetEggItemID == other.PetEggItemID && this.petSliceIDs_.Equals(other.petSliceIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.PetEggItemID != 0)
      num ^= this.PetEggItemID.GetHashCode();
    int hashCode = num ^ this.petSliceIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.PetEggItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.PetEggItemID);
    }
    this.petSliceIDs_.WriteTo(output, PetIncubationRequest._repeated_petSliceIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.PetEggItemID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.PetEggItemID);
    int size = num + this.petSliceIDs_.CalculateSize(PetIncubationRequest._repeated_petSliceIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetIncubationRequest other)
  {
    if (other == null)
      return;
    if (other.PetEggItemID != 0)
      this.PetEggItemID = other.PetEggItemID;
    this.petSliceIDs_.Add((IEnumerable<int>) other.petSliceIDs_);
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
          this.PetEggItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.petSliceIDs_.AddEntriesFrom(input, PetIncubationRequest._repeated_petSliceIDs_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

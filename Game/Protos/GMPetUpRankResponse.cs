// Decompiled with JetBrains decompiler
// Type: Protos.GMPetUpRankResponse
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

public sealed class GMPetUpRankResponse : 
  IMessage<GMPetUpRankResponse>,
  IMessage,
  IEquatable<GMPetUpRankResponse>,
  IDeepCloneable<GMPetUpRankResponse>
{
  private static readonly MessageParser<GMPetUpRankResponse> _parser = new MessageParser<GMPetUpRankResponse>((Func<GMPetUpRankResponse>) (() => new GMPetUpRankResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PetItemsFieldNumber = 1;
  private static readonly FieldCodec<PetItem> _repeated_petItems_codec = FieldCodec.ForMessage<PetItem>(10U, PetItem.Parser);
  private readonly RepeatedField<PetItem> petItems_ = new RepeatedField<PetItem>();

  [DebuggerNonUserCode]
  public static MessageParser<GMPetUpRankResponse> Parser => GMPetUpRankResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[50];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GMPetUpRankResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GMPetUpRankResponse()
  {
  }

  [DebuggerNonUserCode]
  public GMPetUpRankResponse(GMPetUpRankResponse other)
    : this()
  {
    this.petItems_ = other.petItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GMPetUpRankResponse Clone() => new GMPetUpRankResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<PetItem> PetItems => this.petItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GMPetUpRankResponse);

  [DebuggerNonUserCode]
  public bool Equals(GMPetUpRankResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.petItems_.Equals(other.petItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.petItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.petItems_.WriteTo(output, GMPetUpRankResponse._repeated_petItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.petItems_.CalculateSize(GMPetUpRankResponse._repeated_petItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GMPetUpRankResponse other)
  {
    if (other == null)
      return;
    this.petItems_.Add((IEnumerable<PetItem>) other.petItems_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.petItems_.AddEntriesFrom(input, GMPetUpRankResponse._repeated_petItems_codec);
    }
  }
}

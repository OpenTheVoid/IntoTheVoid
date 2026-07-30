// Decompiled with JetBrains decompiler
// Type: Protos.PurchaseModRequest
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

public sealed class PurchaseModRequest : 
  IMessage<PurchaseModRequest>,
  IMessage,
  IEquatable<PurchaseModRequest>,
  IDeepCloneable<PurchaseModRequest>
{
  private static readonly MessageParser<PurchaseModRequest> _parser = new MessageParser<PurchaseModRequest>((Func<PurchaseModRequest>) (() => new PurchaseModRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ModSeqIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_modSeqIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> modSeqIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<PurchaseModRequest> Parser => PurchaseModRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[49];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PurchaseModRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public PurchaseModRequest()
  {
  }

  [DebuggerNonUserCode]
  public PurchaseModRequest(PurchaseModRequest other)
    : this()
  {
    this.modSeqIDs_ = other.modSeqIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PurchaseModRequest Clone() => new PurchaseModRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> ModSeqIDs => this.modSeqIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PurchaseModRequest);

  [DebuggerNonUserCode]
  public bool Equals(PurchaseModRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.modSeqIDs_.Equals(other.modSeqIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.modSeqIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.modSeqIDs_.WriteTo(output, PurchaseModRequest._repeated_modSeqIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.modSeqIDs_.CalculateSize(PurchaseModRequest._repeated_modSeqIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PurchaseModRequest other)
  {
    if (other == null)
      return;
    this.modSeqIDs_.Add((IEnumerable<int>) other.modSeqIDs_);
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
        this.modSeqIDs_.AddEntriesFrom(input, PurchaseModRequest._repeated_modSeqIDs_codec);
    }
  }
}

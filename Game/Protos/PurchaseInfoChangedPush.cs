// Decompiled with JetBrains decompiler
// Type: Protos.PurchaseInfoChangedPush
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

public sealed class PurchaseInfoChangedPush : 
  IMessage<PurchaseInfoChangedPush>,
  IMessage,
  IEquatable<PurchaseInfoChangedPush>,
  IDeepCloneable<PurchaseInfoChangedPush>
{
  private static readonly MessageParser<PurchaseInfoChangedPush> _parser = new MessageParser<PurchaseInfoChangedPush>((Func<PurchaseInfoChangedPush>) (() => new PurchaseInfoChangedPush()));
  private UnknownFieldSet _unknownFields;
  public const int IsOpenFieldNumber = 1;
  private bool isOpen_;
  public const int InteractionStateFieldNumber = 2;
  private static readonly FieldCodec<Protos.InteractionState> _repeated_interactionState_codec = FieldCodec.ForMessage<Protos.InteractionState>(18U, Protos.InteractionState.Parser);
  private readonly RepeatedField<Protos.InteractionState> interactionState_ = new RepeatedField<Protos.InteractionState>();

  [DebuggerNonUserCode]
  public static MessageParser<PurchaseInfoChangedPush> Parser => PurchaseInfoChangedPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[51];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PurchaseInfoChangedPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public PurchaseInfoChangedPush()
  {
  }

  [DebuggerNonUserCode]
  public PurchaseInfoChangedPush(PurchaseInfoChangedPush other)
    : this()
  {
    this.isOpen_ = other.isOpen_;
    this.interactionState_ = other.interactionState_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PurchaseInfoChangedPush Clone() => new PurchaseInfoChangedPush(this);

  [DebuggerNonUserCode]
  public bool IsOpen
  {
    get => this.isOpen_;
    set => this.isOpen_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<Protos.InteractionState> InteractionState => this.interactionState_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PurchaseInfoChangedPush);

  [DebuggerNonUserCode]
  public bool Equals(PurchaseInfoChangedPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.IsOpen == other.IsOpen && this.interactionState_.Equals(other.interactionState_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.IsOpen)
      num ^= this.IsOpen.GetHashCode();
    int hashCode = num ^ this.interactionState_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.IsOpen)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.IsOpen);
    }
    this.interactionState_.WriteTo(output, PurchaseInfoChangedPush._repeated_interactionState_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.IsOpen)
      num += 2;
    int size = num + this.interactionState_.CalculateSize(PurchaseInfoChangedPush._repeated_interactionState_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PurchaseInfoChangedPush other)
  {
    if (other == null)
      return;
    if (other.IsOpen)
      this.IsOpen = other.IsOpen;
    this.interactionState_.Add((IEnumerable<Protos.InteractionState>) other.interactionState_);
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
          this.IsOpen = input.ReadBool();
          continue;
        case 18:
          this.interactionState_.AddEntriesFrom(input, PurchaseInfoChangedPush._repeated_interactionState_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

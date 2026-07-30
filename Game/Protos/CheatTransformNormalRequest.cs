// Decompiled with JetBrains decompiler
// Type: Protos.CheatTransformNormalRequest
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

public sealed class CheatTransformNormalRequest : 
  IMessage<CheatTransformNormalRequest>,
  IMessage,
  IEquatable<CheatTransformNormalRequest>,
  IDeepCloneable<CheatTransformNormalRequest>
{
  private static readonly MessageParser<CheatTransformNormalRequest> _parser = new MessageParser<CheatTransformNormalRequest>((Func<CheatTransformNormalRequest>) (() => new CheatTransformNormalRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RandCountFieldNumber = 1;
  private int randCount_;
  public const int InputRareFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_inputRare_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> inputRare_ = new RepeatedField<int>();
  public const int InputPolarityFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_inputPolarity_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> inputPolarity_ = new RepeatedField<int>();
  public const int InputModTypeFieldNumber = 4;
  private static readonly FieldCodec<int> _repeated_inputModType_codec = FieldCodec.ForInt32(34U);
  private readonly RepeatedField<int> inputModType_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<CheatTransformNormalRequest> Parser
  {
    get => CheatTransformNormalRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[43];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatTransformNormalRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatTransformNormalRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatTransformNormalRequest(CheatTransformNormalRequest other)
    : this()
  {
    this.randCount_ = other.randCount_;
    this.inputRare_ = other.inputRare_.Clone();
    this.inputPolarity_ = other.inputPolarity_.Clone();
    this.inputModType_ = other.inputModType_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatTransformNormalRequest Clone() => new CheatTransformNormalRequest(this);

  [DebuggerNonUserCode]
  public int RandCount
  {
    get => this.randCount_;
    set => this.randCount_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> InputRare => this.inputRare_;

  [DebuggerNonUserCode]
  public RepeatedField<int> InputPolarity => this.inputPolarity_;

  [DebuggerNonUserCode]
  public RepeatedField<int> InputModType => this.inputModType_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatTransformNormalRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatTransformNormalRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RandCount == other.RandCount && this.inputRare_.Equals(other.inputRare_) && this.inputPolarity_.Equals(other.inputPolarity_) && this.inputModType_.Equals(other.inputModType_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.RandCount != 0)
      num ^= this.RandCount.GetHashCode();
    int hashCode = num ^ this.inputRare_.GetHashCode() ^ this.inputPolarity_.GetHashCode() ^ this.inputModType_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RandCount != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RandCount);
    }
    this.inputRare_.WriteTo(output, CheatTransformNormalRequest._repeated_inputRare_codec);
    this.inputPolarity_.WriteTo(output, CheatTransformNormalRequest._repeated_inputPolarity_codec);
    this.inputModType_.WriteTo(output, CheatTransformNormalRequest._repeated_inputModType_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.RandCount != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.RandCount);
    int size = num + this.inputRare_.CalculateSize(CheatTransformNormalRequest._repeated_inputRare_codec) + this.inputPolarity_.CalculateSize(CheatTransformNormalRequest._repeated_inputPolarity_codec) + this.inputModType_.CalculateSize(CheatTransformNormalRequest._repeated_inputModType_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatTransformNormalRequest other)
  {
    if (other == null)
      return;
    if (other.RandCount != 0)
      this.RandCount = other.RandCount;
    this.inputRare_.Add((IEnumerable<int>) other.inputRare_);
    this.inputPolarity_.Add((IEnumerable<int>) other.inputPolarity_);
    this.inputModType_.Add((IEnumerable<int>) other.inputModType_);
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
          this.RandCount = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.inputRare_.AddEntriesFrom(input, CheatTransformNormalRequest._repeated_inputRare_codec);
          continue;
        case 24:
        case 26:
          this.inputPolarity_.AddEntriesFrom(input, CheatTransformNormalRequest._repeated_inputPolarity_codec);
          continue;
        case 32 /*0x20*/:
        case 34:
          this.inputModType_.AddEntriesFrom(input, CheatTransformNormalRequest._repeated_inputModType_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

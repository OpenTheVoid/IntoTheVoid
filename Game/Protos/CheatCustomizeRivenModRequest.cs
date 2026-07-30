// Decompiled with JetBrains decompiler
// Type: Protos.CheatCustomizeRivenModRequest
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

public sealed class CheatCustomizeRivenModRequest : 
  IMessage<CheatCustomizeRivenModRequest>,
  IMessage,
  IEquatable<CheatCustomizeRivenModRequest>,
  IDeepCloneable<CheatCustomizeRivenModRequest>
{
  private static readonly MessageParser<CheatCustomizeRivenModRequest> _parser = new MessageParser<CheatCustomizeRivenModRequest>((Func<CheatCustomizeRivenModRequest>) (() => new CheatCustomizeRivenModRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDFieldNumber = 1;
  private int itemID_;
  public const int RivenTypeFieldNumber = 2;
  private int rivenType_;
  public const int PositiveAttributesFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_positiveAttributes_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> positiveAttributes_ = new RepeatedField<int>();
  public const int NegativeAttributesFieldNumber = 4;
  private static readonly FieldCodec<int> _repeated_negativeAttributes_codec = FieldCodec.ForInt32(34U);
  private readonly RepeatedField<int> negativeAttributes_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<CheatCustomizeRivenModRequest> Parser
  {
    get => CheatCustomizeRivenModRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[34];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatCustomizeRivenModRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatCustomizeRivenModRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatCustomizeRivenModRequest(CheatCustomizeRivenModRequest other)
    : this()
  {
    this.itemID_ = other.itemID_;
    this.rivenType_ = other.rivenType_;
    this.positiveAttributes_ = other.positiveAttributes_.Clone();
    this.negativeAttributes_ = other.negativeAttributes_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatCustomizeRivenModRequest Clone() => new CheatCustomizeRivenModRequest(this);

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int RivenType
  {
    get => this.rivenType_;
    set => this.rivenType_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> PositiveAttributes => this.positiveAttributes_;

  [DebuggerNonUserCode]
  public RepeatedField<int> NegativeAttributes => this.negativeAttributes_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatCustomizeRivenModRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatCustomizeRivenModRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemID == other.ItemID && this.RivenType == other.RivenType && this.positiveAttributes_.Equals(other.positiveAttributes_) && this.negativeAttributes_.Equals(other.negativeAttributes_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.ItemID != 0)
    {
      int num3 = num1;
      num2 = this.ItemID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.RivenType != 0)
    {
      int num4 = num1;
      num2 = this.RivenType;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.positiveAttributes_.GetHashCode() ^ this.negativeAttributes_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemID);
    }
    if (this.RivenType != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RivenType);
    }
    this.positiveAttributes_.WriteTo(output, CheatCustomizeRivenModRequest._repeated_positiveAttributes_codec);
    this.negativeAttributes_.WriteTo(output, CheatCustomizeRivenModRequest._repeated_negativeAttributes_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.ItemID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.RivenType != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.RivenType);
    int size = num + this.positiveAttributes_.CalculateSize(CheatCustomizeRivenModRequest._repeated_positiveAttributes_codec) + this.negativeAttributes_.CalculateSize(CheatCustomizeRivenModRequest._repeated_negativeAttributes_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatCustomizeRivenModRequest other)
  {
    if (other == null)
      return;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.RivenType != 0)
      this.RivenType = other.RivenType;
    this.positiveAttributes_.Add((IEnumerable<int>) other.positiveAttributes_);
    this.negativeAttributes_.Add((IEnumerable<int>) other.negativeAttributes_);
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
          this.ItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RivenType = input.ReadInt32();
          continue;
        case 24:
        case 26:
          this.positiveAttributes_.AddEntriesFrom(input, CheatCustomizeRivenModRequest._repeated_positiveAttributes_codec);
          continue;
        case 32 /*0x20*/:
        case 34:
          this.negativeAttributes_.AddEntriesFrom(input, CheatCustomizeRivenModRequest._repeated_negativeAttributes_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

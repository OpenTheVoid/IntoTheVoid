// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankBreakConditions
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

public sealed class RoadSRankBreakConditions : 
  IMessage<RoadSRankBreakConditions>,
  IMessage,
  IEquatable<RoadSRankBreakConditions>,
  IDeepCloneable<RoadSRankBreakConditions>
{
  private static readonly MessageParser<RoadSRankBreakConditions> _parser = new MessageParser<RoadSRankBreakConditions>((Func<RoadSRankBreakConditions>) (() => new RoadSRankBreakConditions()));
  private UnknownFieldSet _unknownFields;
  public const int ConditionsFieldNumber = 1;
  private static readonly FieldCodec<RoadSRankBreakCondition> _repeated_conditions_codec = FieldCodec.ForMessage<RoadSRankBreakCondition>(10U, RoadSRankBreakCondition.Parser);
  private readonly RepeatedField<RoadSRankBreakCondition> conditions_ = new RepeatedField<RoadSRankBreakCondition>();

  [DebuggerNonUserCode]
  public static MessageParser<RoadSRankBreakConditions> Parser => RoadSRankBreakConditions._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RoadSRankReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoadSRankBreakConditions.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoadSRankBreakConditions()
  {
  }

  [DebuggerNonUserCode]
  public RoadSRankBreakConditions(RoadSRankBreakConditions other)
    : this()
  {
    this.conditions_ = other.conditions_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoadSRankBreakConditions Clone() => new RoadSRankBreakConditions(this);

  [DebuggerNonUserCode]
  public RepeatedField<RoadSRankBreakCondition> Conditions => this.conditions_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoadSRankBreakConditions);

  [DebuggerNonUserCode]
  public bool Equals(RoadSRankBreakConditions other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.conditions_.Equals(other.conditions_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.conditions_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.conditions_.WriteTo(output, RoadSRankBreakConditions._repeated_conditions_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.conditions_.CalculateSize(RoadSRankBreakConditions._repeated_conditions_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoadSRankBreakConditions other)
  {
    if (other == null)
      return;
    this.conditions_.Add((IEnumerable<RoadSRankBreakCondition>) other.conditions_);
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
        this.conditions_.AddEntriesFrom(input, RoadSRankBreakConditions._repeated_conditions_codec);
    }
  }
}

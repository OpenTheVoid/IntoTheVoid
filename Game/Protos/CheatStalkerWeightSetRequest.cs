// Decompiled with JetBrains decompiler
// Type: Protos.CheatStalkerWeightSetRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatStalkerWeightSetRequest : 
  IMessage<CheatStalkerWeightSetRequest>,
  IMessage,
  IEquatable<CheatStalkerWeightSetRequest>,
  IDeepCloneable<CheatStalkerWeightSetRequest>
{
  private static readonly MessageParser<CheatStalkerWeightSetRequest> _parser = new MessageParser<CheatStalkerWeightSetRequest>((Func<CheatStalkerWeightSetRequest>) (() => new CheatStalkerWeightSetRequest()));
  private UnknownFieldSet _unknownFields;
  public const int WeightFieldNumber = 1;
  private float weight_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatStalkerWeightSetRequest> Parser
  {
    get => CheatStalkerWeightSetRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[20];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatStalkerWeightSetRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatStalkerWeightSetRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatStalkerWeightSetRequest(CheatStalkerWeightSetRequest other)
    : this()
  {
    this.weight_ = other.weight_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatStalkerWeightSetRequest Clone() => new CheatStalkerWeightSetRequest(this);

  [DebuggerNonUserCode]
  public float Weight
  {
    get => this.weight_;
    set => this.weight_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatStalkerWeightSetRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatStalkerWeightSetRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Weight, other.Weight) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if ((double) this.Weight != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Weight);
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if ((double) this.Weight != 0.0)
    {
      output.WriteRawTag((byte) 13);
      output.WriteFloat(this.Weight);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if ((double) this.Weight != 0.0)
      size += 5;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatStalkerWeightSetRequest other)
  {
    if (other == null)
      return;
    if ((double) other.Weight != 0.0)
      this.Weight = other.Weight;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 13U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Weight = input.ReadFloat();
    }
  }
}

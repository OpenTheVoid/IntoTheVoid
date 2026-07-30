// Decompiled with JetBrains decompiler
// Type: Protos.CheatStalkerWeightSetResponse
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

public sealed class CheatStalkerWeightSetResponse : 
  IMessage<CheatStalkerWeightSetResponse>,
  IMessage,
  IEquatable<CheatStalkerWeightSetResponse>,
  IDeepCloneable<CheatStalkerWeightSetResponse>
{
  private static readonly MessageParser<CheatStalkerWeightSetResponse> _parser = new MessageParser<CheatStalkerWeightSetResponse>((Func<CheatStalkerWeightSetResponse>) (() => new CheatStalkerWeightSetResponse()));
  private UnknownFieldSet _unknownFields;
  public const int WeightFieldNumber = 1;
  private float weight_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatStalkerWeightSetResponse> Parser
  {
    get => CheatStalkerWeightSetResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[21];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatStalkerWeightSetResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatStalkerWeightSetResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatStalkerWeightSetResponse(CheatStalkerWeightSetResponse other)
    : this()
  {
    this.weight_ = other.weight_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatStalkerWeightSetResponse Clone() => new CheatStalkerWeightSetResponse(this);

  [DebuggerNonUserCode]
  public float Weight
  {
    get => this.weight_;
    set => this.weight_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatStalkerWeightSetResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatStalkerWeightSetResponse other)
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
  public void MergeFrom(CheatStalkerWeightSetResponse other)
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

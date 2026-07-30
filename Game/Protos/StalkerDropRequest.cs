// Decompiled with JetBrains decompiler
// Type: Protos.StalkerDropRequest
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

public sealed class StalkerDropRequest : 
  IMessage<StalkerDropRequest>,
  IMessage,
  IEquatable<StalkerDropRequest>,
  IDeepCloneable<StalkerDropRequest>
{
  private static readonly MessageParser<StalkerDropRequest> _parser = new MessageParser<StalkerDropRequest>((Func<StalkerDropRequest>) (() => new StalkerDropRequest()));
  private UnknownFieldSet _unknownFields;
  public const int StalkerWeightFieldNumber = 1;
  private float stalkerWeight_;

  [DebuggerNonUserCode]
  public static MessageParser<StalkerDropRequest> Parser => StalkerDropRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[18];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StalkerDropRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public StalkerDropRequest()
  {
  }

  [DebuggerNonUserCode]
  public StalkerDropRequest(StalkerDropRequest other)
    : this()
  {
    this.stalkerWeight_ = other.stalkerWeight_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StalkerDropRequest Clone() => new StalkerDropRequest(this);

  [DebuggerNonUserCode]
  public float StalkerWeight
  {
    get => this.stalkerWeight_;
    set => this.stalkerWeight_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StalkerDropRequest);

  [DebuggerNonUserCode]
  public bool Equals(StalkerDropRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.StalkerWeight, other.StalkerWeight) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if ((double) this.StalkerWeight != 0.0)
      hashCode ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.StalkerWeight);
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if ((double) this.StalkerWeight != 0.0)
    {
      output.WriteRawTag((byte) 13);
      output.WriteFloat(this.StalkerWeight);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if ((double) this.StalkerWeight != 0.0)
      size += 5;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StalkerDropRequest other)
  {
    if (other == null)
      return;
    if ((double) other.StalkerWeight != 0.0)
      this.StalkerWeight = other.StalkerWeight;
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
        this.StalkerWeight = input.ReadFloat();
    }
  }
}

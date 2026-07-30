// Decompiled with JetBrains decompiler
// Type: Protos.FeatureResponse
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

public sealed class FeatureResponse : 
  IMessage<FeatureResponse>,
  IMessage,
  IEquatable<FeatureResponse>,
  IDeepCloneable<FeatureResponse>
{
  private static readonly MessageParser<FeatureResponse> _parser = new MessageParser<FeatureResponse>((Func<FeatureResponse>) (() => new FeatureResponse()));
  private UnknownFieldSet _unknownFields;
  public const int FeatureStatusesFieldNumber = 1;
  private static readonly MapField<int, FeatureStatus>.Codec _map_featureStatuses_codec = new MapField<int, FeatureStatus>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForEnum<FeatureStatus>(16U /*0x10*/, (Func<FeatureStatus, int>) (x => (int) x), (Func<int, FeatureStatus>) (x => (FeatureStatus) x), FeatureStatus.Lock), 10U);
  private readonly MapField<int, FeatureStatus> featureStatuses_ = new MapField<int, FeatureStatus>();

  [DebuggerNonUserCode]
  public static MessageParser<FeatureResponse> Parser => FeatureResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[132];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FeatureResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public FeatureResponse()
  {
  }

  [DebuggerNonUserCode]
  public FeatureResponse(FeatureResponse other)
    : this()
  {
    this.featureStatuses_ = other.featureStatuses_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FeatureResponse Clone() => new FeatureResponse(this);

  [DebuggerNonUserCode]
  public MapField<int, FeatureStatus> FeatureStatuses => this.featureStatuses_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FeatureResponse);

  [DebuggerNonUserCode]
  public bool Equals(FeatureResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FeatureStatuses.Equals(other.FeatureStatuses) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.FeatureStatuses.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.featureStatuses_.WriteTo(output, FeatureResponse._map_featureStatuses_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.featureStatuses_.CalculateSize(FeatureResponse._map_featureStatuses_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FeatureResponse other)
  {
    if (other == null)
      return;
    this.featureStatuses_.Add((IDictionary<int, FeatureStatus>) other.featureStatuses_);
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
        this.featureStatuses_.AddEntriesFrom(input, FeatureResponse._map_featureStatuses_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.FeatureChangePush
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

public sealed class FeatureChangePush : 
  IMessage<FeatureChangePush>,
  IMessage,
  IEquatable<FeatureChangePush>,
  IDeepCloneable<FeatureChangePush>
{
  private static readonly MessageParser<FeatureChangePush> _parser = new MessageParser<FeatureChangePush>((Func<FeatureChangePush>) (() => new FeatureChangePush()));
  private UnknownFieldSet _unknownFields;
  public const int FeatureUpdateFieldNumber = 1;
  private static readonly MapField<int, FeatureStatus>.Codec _map_featureUpdate_codec = new MapField<int, FeatureStatus>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForEnum<FeatureStatus>(16U /*0x10*/, (Func<FeatureStatus, int>) (x => (int) x), (Func<int, FeatureStatus>) (x => (FeatureStatus) x), FeatureStatus.Lock), 10U);
  private readonly MapField<int, FeatureStatus> featureUpdate_ = new MapField<int, FeatureStatus>();

  [DebuggerNonUserCode]
  public static MessageParser<FeatureChangePush> Parser => FeatureChangePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[133];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FeatureChangePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public FeatureChangePush()
  {
  }

  [DebuggerNonUserCode]
  public FeatureChangePush(FeatureChangePush other)
    : this()
  {
    this.featureUpdate_ = other.featureUpdate_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FeatureChangePush Clone() => new FeatureChangePush(this);

  [DebuggerNonUserCode]
  public MapField<int, FeatureStatus> FeatureUpdate => this.featureUpdate_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FeatureChangePush);

  [DebuggerNonUserCode]
  public bool Equals(FeatureChangePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FeatureUpdate.Equals(other.FeatureUpdate) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.FeatureUpdate.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.featureUpdate_.WriteTo(output, FeatureChangePush._map_featureUpdate_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.featureUpdate_.CalculateSize(FeatureChangePush._map_featureUpdate_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FeatureChangePush other)
  {
    if (other == null)
      return;
    this.featureUpdate_.Add((IDictionary<int, FeatureStatus>) other.featureUpdate_);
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
        this.featureUpdate_.AddEntriesFrom(input, FeatureChangePush._map_featureUpdate_codec);
    }
  }
}

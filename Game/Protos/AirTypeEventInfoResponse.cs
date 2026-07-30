// Decompiled with JetBrains decompiler
// Type: Protos.AirTypeEventInfoResponse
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

public sealed class AirTypeEventInfoResponse : 
  IMessage<AirTypeEventInfoResponse>,
  IMessage,
  IEquatable<AirTypeEventInfoResponse>,
  IDeepCloneable<AirTypeEventInfoResponse>
{
  private static readonly MessageParser<AirTypeEventInfoResponse> _parser = new MessageParser<AirTypeEventInfoResponse>((Func<AirTypeEventInfoResponse>) (() => new AirTypeEventInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AirTpeInfosFieldNumber = 1;
  private static readonly FieldCodec<AirTypeEventInfo> _repeated_airTpeInfos_codec = FieldCodec.ForMessage<AirTypeEventInfo>(10U, AirTypeEventInfo.Parser);
  private readonly RepeatedField<AirTypeEventInfo> airTpeInfos_ = new RepeatedField<AirTypeEventInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<AirTypeEventInfoResponse> Parser => AirTypeEventInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[44];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AirTypeEventInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public AirTypeEventInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public AirTypeEventInfoResponse(AirTypeEventInfoResponse other)
    : this()
  {
    this.airTpeInfos_ = other.airTpeInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AirTypeEventInfoResponse Clone() => new AirTypeEventInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<AirTypeEventInfo> AirTpeInfos => this.airTpeInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AirTypeEventInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(AirTypeEventInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.airTpeInfos_.Equals(other.airTpeInfos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.airTpeInfos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.airTpeInfos_.WriteTo(output, AirTypeEventInfoResponse._repeated_airTpeInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.airTpeInfos_.CalculateSize(AirTypeEventInfoResponse._repeated_airTpeInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AirTypeEventInfoResponse other)
  {
    if (other == null)
      return;
    this.airTpeInfos_.Add((IEnumerable<AirTypeEventInfo>) other.airTpeInfos_);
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
        this.airTpeInfos_.AddEntriesFrom(input, AirTypeEventInfoResponse._repeated_airTpeInfos_codec);
    }
  }
}

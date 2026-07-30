// Decompiled with JetBrains decompiler
// Type: Protos.CityExplorationInfoResponse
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

public sealed class CityExplorationInfoResponse : 
  IMessage<CityExplorationInfoResponse>,
  IMessage,
  IEquatable<CityExplorationInfoResponse>,
  IDeepCloneable<CityExplorationInfoResponse>
{
  private static readonly MessageParser<CityExplorationInfoResponse> _parser = new MessageParser<CityExplorationInfoResponse>((Func<CityExplorationInfoResponse>) (() => new CityExplorationInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CityExplorationInfosFieldNumber = 1;
  private static readonly FieldCodec<CityExplorationInfo> _repeated_cityExplorationInfos_codec = FieldCodec.ForMessage<CityExplorationInfo>(10U, CityExplorationInfo.Parser);
  private readonly RepeatedField<CityExplorationInfo> cityExplorationInfos_ = new RepeatedField<CityExplorationInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<CityExplorationInfoResponse> Parser
  {
    get => CityExplorationInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ExplorationReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CityExplorationInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CityExplorationInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public CityExplorationInfoResponse(CityExplorationInfoResponse other)
    : this()
  {
    this.cityExplorationInfos_ = other.cityExplorationInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CityExplorationInfoResponse Clone() => new CityExplorationInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<CityExplorationInfo> CityExplorationInfos => this.cityExplorationInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CityExplorationInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(CityExplorationInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.cityExplorationInfos_.Equals(other.cityExplorationInfos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.cityExplorationInfos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.cityExplorationInfos_.WriteTo(output, CityExplorationInfoResponse._repeated_cityExplorationInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.cityExplorationInfos_.CalculateSize(CityExplorationInfoResponse._repeated_cityExplorationInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CityExplorationInfoResponse other)
  {
    if (other == null)
      return;
    this.cityExplorationInfos_.Add((IEnumerable<CityExplorationInfo>) other.cityExplorationInfos_);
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
        this.cityExplorationInfos_.AddEntriesFrom(input, CityExplorationInfoResponse._repeated_cityExplorationInfos_codec);
    }
  }
}

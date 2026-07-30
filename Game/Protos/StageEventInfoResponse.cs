// Decompiled with JetBrains decompiler
// Type: Protos.StageEventInfoResponse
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

public sealed class StageEventInfoResponse : 
  IMessage<StageEventInfoResponse>,
  IMessage,
  IEquatable<StageEventInfoResponse>,
  IDeepCloneable<StageEventInfoResponse>
{
  private static readonly MessageParser<StageEventInfoResponse> _parser = new MessageParser<StageEventInfoResponse>((Func<StageEventInfoResponse>) (() => new StageEventInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InfosFieldNumber = 1;
  private static readonly FieldCodec<MultiStageEventInfo> _repeated_infos_codec = FieldCodec.ForMessage<MultiStageEventInfo>(10U, MultiStageEventInfo.Parser);
  private readonly RepeatedField<MultiStageEventInfo> infos_ = new RepeatedField<MultiStageEventInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<StageEventInfoResponse> Parser => StageEventInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[54];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StageEventInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public StageEventInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public StageEventInfoResponse(StageEventInfoResponse other)
    : this()
  {
    this.infos_ = other.infos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StageEventInfoResponse Clone() => new StageEventInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<MultiStageEventInfo> Infos => this.infos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StageEventInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(StageEventInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.infos_.Equals(other.infos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.infos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.infos_.WriteTo(output, StageEventInfoResponse._repeated_infos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.infos_.CalculateSize(StageEventInfoResponse._repeated_infos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StageEventInfoResponse other)
  {
    if (other == null)
      return;
    this.infos_.Add((IEnumerable<MultiStageEventInfo>) other.infos_);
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
        this.infos_.AddEntriesFrom(input, StageEventInfoResponse._repeated_infos_codec);
    }
  }
}

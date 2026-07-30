// Decompiled with JetBrains decompiler
// Type: Protos.ConveneMissionCompleteRequest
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

public sealed class ConveneMissionCompleteRequest : 
  IMessage<ConveneMissionCompleteRequest>,
  IMessage,
  IEquatable<ConveneMissionCompleteRequest>,
  IDeepCloneable<ConveneMissionCompleteRequest>
{
  private static readonly MessageParser<ConveneMissionCompleteRequest> _parser = new MessageParser<ConveneMissionCompleteRequest>((Func<ConveneMissionCompleteRequest>) (() => new ConveneMissionCompleteRequest()));
  private UnknownFieldSet _unknownFields;
  public const int MissionIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_missionIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> missionIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<ConveneMissionCompleteRequest> Parser
  {
    get => ConveneMissionCompleteRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ConveneMissionCompleteRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ConveneMissionCompleteRequest()
  {
  }

  [DebuggerNonUserCode]
  public ConveneMissionCompleteRequest(ConveneMissionCompleteRequest other)
    : this()
  {
    this.missionIDs_ = other.missionIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ConveneMissionCompleteRequest Clone() => new ConveneMissionCompleteRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> MissionIDs => this.missionIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ConveneMissionCompleteRequest);

  [DebuggerNonUserCode]
  public bool Equals(ConveneMissionCompleteRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.missionIDs_.Equals(other.missionIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.missionIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.missionIDs_.WriteTo(output, ConveneMissionCompleteRequest._repeated_missionIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.missionIDs_.CalculateSize(ConveneMissionCompleteRequest._repeated_missionIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ConveneMissionCompleteRequest other)
  {
    if (other == null)
      return;
    this.missionIDs_.Add((IEnumerable<int>) other.missionIDs_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.missionIDs_.AddEntriesFrom(input, ConveneMissionCompleteRequest._repeated_missionIDs_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.StageMissionRewardRequest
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

public sealed class StageMissionRewardRequest : 
  IMessage<StageMissionRewardRequest>,
  IMessage,
  IEquatable<StageMissionRewardRequest>,
  IDeepCloneable<StageMissionRewardRequest>
{
  private static readonly MessageParser<StageMissionRewardRequest> _parser = new MessageParser<StageMissionRewardRequest>((Func<StageMissionRewardRequest>) (() => new StageMissionRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int MissionIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_missionIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> missionIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<StageMissionRewardRequest> Parser
  {
    get => StageMissionRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[55];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StageMissionRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public StageMissionRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public StageMissionRewardRequest(StageMissionRewardRequest other)
    : this()
  {
    this.missionIDs_ = other.missionIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StageMissionRewardRequest Clone() => new StageMissionRewardRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> MissionIDs => this.missionIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StageMissionRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(StageMissionRewardRequest other)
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
    this.missionIDs_.WriteTo(output, StageMissionRewardRequest._repeated_missionIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.missionIDs_.CalculateSize(StageMissionRewardRequest._repeated_missionIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StageMissionRewardRequest other)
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
        this.missionIDs_.AddEntriesFrom(input, StageMissionRewardRequest._repeated_missionIDs_codec);
    }
  }
}

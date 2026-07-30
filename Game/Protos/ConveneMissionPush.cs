// Decompiled with JetBrains decompiler
// Type: Protos.ConveneMissionPush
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

public sealed class ConveneMissionPush : 
  IMessage<ConveneMissionPush>,
  IMessage,
  IEquatable<ConveneMissionPush>,
  IDeepCloneable<ConveneMissionPush>
{
  private static readonly MessageParser<ConveneMissionPush> _parser = new MessageParser<ConveneMissionPush>((Func<ConveneMissionPush>) (() => new ConveneMissionPush()));
  private UnknownFieldSet _unknownFields;
  public const int MissionDataFieldNumber = 1;
  private static readonly FieldCodec<Protos.MissionData> _repeated_missionData_codec = FieldCodec.ForMessage<Protos.MissionData>(10U, Protos.MissionData.Parser);
  private readonly RepeatedField<Protos.MissionData> missionData_ = new RepeatedField<Protos.MissionData>();

  [DebuggerNonUserCode]
  public static MessageParser<ConveneMissionPush> Parser => ConveneMissionPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ConveneMissionPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public ConveneMissionPush()
  {
  }

  [DebuggerNonUserCode]
  public ConveneMissionPush(ConveneMissionPush other)
    : this()
  {
    this.missionData_ = other.missionData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ConveneMissionPush Clone() => new ConveneMissionPush(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.MissionData> MissionData => this.missionData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ConveneMissionPush);

  [DebuggerNonUserCode]
  public bool Equals(ConveneMissionPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.missionData_.Equals(other.missionData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.missionData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.missionData_.WriteTo(output, ConveneMissionPush._repeated_missionData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.missionData_.CalculateSize(ConveneMissionPush._repeated_missionData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ConveneMissionPush other)
  {
    if (other == null)
      return;
    this.missionData_.Add((IEnumerable<Protos.MissionData>) other.missionData_);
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
        this.missionData_.AddEntriesFrom(input, ConveneMissionPush._repeated_missionData_codec);
    }
  }
}

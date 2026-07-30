// Decompiled with JetBrains decompiler
// Type: Protos.BackMissionDataPush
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

public sealed class BackMissionDataPush : 
  IMessage<BackMissionDataPush>,
  IMessage,
  IEquatable<BackMissionDataPush>,
  IDeepCloneable<BackMissionDataPush>
{
  private static readonly MessageParser<BackMissionDataPush> _parser = new MessageParser<BackMissionDataPush>((Func<BackMissionDataPush>) (() => new BackMissionDataPush()));
  private UnknownFieldSet _unknownFields;
  public const int MissionDataFieldNumber = 1;
  private static readonly FieldCodec<Protos.MissionData> _repeated_missionData_codec = FieldCodec.ForMessage<Protos.MissionData>(10U, Protos.MissionData.Parser);
  private readonly RepeatedField<Protos.MissionData> missionData_ = new RepeatedField<Protos.MissionData>();

  [DebuggerNonUserCode]
  public static MessageParser<BackMissionDataPush> Parser => BackMissionDataPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackMissionDataPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackMissionDataPush()
  {
  }

  [DebuggerNonUserCode]
  public BackMissionDataPush(BackMissionDataPush other)
    : this()
  {
    this.missionData_ = other.missionData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackMissionDataPush Clone() => new BackMissionDataPush(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.MissionData> MissionData => this.missionData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackMissionDataPush);

  [DebuggerNonUserCode]
  public bool Equals(BackMissionDataPush other)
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
    this.missionData_.WriteTo(output, BackMissionDataPush._repeated_missionData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.missionData_.CalculateSize(BackMissionDataPush._repeated_missionData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackMissionDataPush other)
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
        this.missionData_.AddEntriesFrom(input, BackMissionDataPush._repeated_missionData_codec);
    }
  }
}

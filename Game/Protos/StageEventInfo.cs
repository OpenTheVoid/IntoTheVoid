// Decompiled with JetBrains decompiler
// Type: Protos.StageEventInfo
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

public sealed class StageEventInfo : 
  IMessage<StageEventInfo>,
  IMessage,
  IEquatable<StageEventInfo>,
  IDeepCloneable<StageEventInfo>
{
  private static readonly MessageParser<StageEventInfo> _parser = new MessageParser<StageEventInfo>((Func<StageEventInfo>) (() => new StageEventInfo()));
  private UnknownFieldSet _unknownFields;
  public const int StagesFieldNumber = 1;
  private static readonly FieldCodec<SingleStageInfo> _repeated_stages_codec = FieldCodec.ForMessage<SingleStageInfo>(10U, SingleStageInfo.Parser);
  private readonly RepeatedField<SingleStageInfo> stages_ = new RepeatedField<SingleStageInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<StageEventInfo> Parser => StageEventInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[38];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StageEventInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public StageEventInfo()
  {
  }

  [DebuggerNonUserCode]
  public StageEventInfo(StageEventInfo other)
    : this()
  {
    this.stages_ = other.stages_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StageEventInfo Clone() => new StageEventInfo(this);

  [DebuggerNonUserCode]
  public RepeatedField<SingleStageInfo> Stages => this.stages_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StageEventInfo);

  [DebuggerNonUserCode]
  public bool Equals(StageEventInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.stages_.Equals(other.stages_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.stages_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.stages_.WriteTo(output, StageEventInfo._repeated_stages_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.stages_.CalculateSize(StageEventInfo._repeated_stages_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StageEventInfo other)
  {
    if (other == null)
      return;
    this.stages_.Add((IEnumerable<SingleStageInfo>) other.stages_);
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
        this.stages_.AddEntriesFrom(input, StageEventInfo._repeated_stages_codec);
    }
  }
}

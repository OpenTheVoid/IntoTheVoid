// Decompiled with JetBrains decompiler
// Type: Protos.ActivationTaskCompleteRequest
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

public sealed class ActivationTaskCompleteRequest : 
  IMessage<ActivationTaskCompleteRequest>,
  IMessage,
  IEquatable<ActivationTaskCompleteRequest>,
  IDeepCloneable<ActivationTaskCompleteRequest>
{
  private static readonly MessageParser<ActivationTaskCompleteRequest> _parser = new MessageParser<ActivationTaskCompleteRequest>((Func<ActivationTaskCompleteRequest>) (() => new ActivationTaskCompleteRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TaskIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_taskIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> taskIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<ActivationTaskCompleteRequest> Parser
  {
    get => ActivationTaskCompleteRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[166];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ActivationTaskCompleteRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ActivationTaskCompleteRequest()
  {
  }

  [DebuggerNonUserCode]
  public ActivationTaskCompleteRequest(ActivationTaskCompleteRequest other)
    : this()
  {
    this.taskIDs_ = other.taskIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ActivationTaskCompleteRequest Clone() => new ActivationTaskCompleteRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> TaskIDs => this.taskIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ActivationTaskCompleteRequest);

  [DebuggerNonUserCode]
  public bool Equals(ActivationTaskCompleteRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.taskIDs_.Equals(other.taskIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.taskIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.taskIDs_.WriteTo(output, ActivationTaskCompleteRequest._repeated_taskIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.taskIDs_.CalculateSize(ActivationTaskCompleteRequest._repeated_taskIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ActivationTaskCompleteRequest other)
  {
    if (other == null)
      return;
    this.taskIDs_.Add((IEnumerable<int>) other.taskIDs_);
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
        this.taskIDs_.AddEntriesFrom(input, ActivationTaskCompleteRequest._repeated_taskIDs_codec);
    }
  }
}

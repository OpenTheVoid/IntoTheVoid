// Decompiled with JetBrains decompiler
// Type: Protos.ActivationTaskCompleteResponse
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

public sealed class ActivationTaskCompleteResponse : 
  IMessage<ActivationTaskCompleteResponse>,
  IMessage,
  IEquatable<ActivationTaskCompleteResponse>,
  IDeepCloneable<ActivationTaskCompleteResponse>
{
  private static readonly MessageParser<ActivationTaskCompleteResponse> _parser = new MessageParser<ActivationTaskCompleteResponse>((Func<ActivationTaskCompleteResponse>) (() => new ActivationTaskCompleteResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TaskIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_taskIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> taskIDs_ = new RepeatedField<int>();
  public const int ActivationPointsFieldNumber = 2;
  private int activationPoints_;

  [DebuggerNonUserCode]
  public static MessageParser<ActivationTaskCompleteResponse> Parser
  {
    get => ActivationTaskCompleteResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[167];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ActivationTaskCompleteResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ActivationTaskCompleteResponse()
  {
  }

  [DebuggerNonUserCode]
  public ActivationTaskCompleteResponse(ActivationTaskCompleteResponse other)
    : this()
  {
    this.taskIDs_ = other.taskIDs_.Clone();
    this.activationPoints_ = other.activationPoints_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ActivationTaskCompleteResponse Clone() => new ActivationTaskCompleteResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> TaskIDs => this.taskIDs_;

  [DebuggerNonUserCode]
  public int ActivationPoints
  {
    get => this.activationPoints_;
    set => this.activationPoints_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ActivationTaskCompleteResponse);

  [DebuggerNonUserCode]
  public bool Equals(ActivationTaskCompleteResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.taskIDs_.Equals(other.taskIDs_) && this.ActivationPoints == other.ActivationPoints && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.taskIDs_.GetHashCode();
    if (this.ActivationPoints != 0)
      hashCode ^= this.ActivationPoints.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.taskIDs_.WriteTo(output, ActivationTaskCompleteResponse._repeated_taskIDs_codec);
    if (this.ActivationPoints != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ActivationPoints);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.taskIDs_.CalculateSize(ActivationTaskCompleteResponse._repeated_taskIDs_codec);
    if (this.ActivationPoints != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ActivationPoints);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ActivationTaskCompleteResponse other)
  {
    if (other == null)
      return;
    this.taskIDs_.Add((IEnumerable<int>) other.taskIDs_);
    if (other.ActivationPoints != 0)
      this.ActivationPoints = other.ActivationPoints;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
        case 10:
          this.taskIDs_.AddEntriesFrom(input, ActivationTaskCompleteResponse._repeated_taskIDs_codec);
          continue;
        case 16 /*0x10*/:
          this.ActivationPoints = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

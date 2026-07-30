// Decompiled with JetBrains decompiler
// Type: Protos.ExaminationReadyTimestampResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ExaminationReadyTimestampResponse : 
  IMessage<ExaminationReadyTimestampResponse>,
  IMessage,
  IEquatable<ExaminationReadyTimestampResponse>,
  IDeepCloneable<ExaminationReadyTimestampResponse>
{
  private static readonly MessageParser<ExaminationReadyTimestampResponse> _parser = new MessageParser<ExaminationReadyTimestampResponse>((Func<ExaminationReadyTimestampResponse>) (() => new ExaminationReadyTimestampResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ReadyTimestampFieldNumber = 1;
  private long readyTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<ExaminationReadyTimestampResponse> Parser
  {
    get => ExaminationReadyTimestampResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[66];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ExaminationReadyTimestampResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ExaminationReadyTimestampResponse()
  {
  }

  [DebuggerNonUserCode]
  public ExaminationReadyTimestampResponse(ExaminationReadyTimestampResponse other)
    : this()
  {
    this.readyTimestamp_ = other.readyTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ExaminationReadyTimestampResponse Clone() => new ExaminationReadyTimestampResponse(this);

  [DebuggerNonUserCode]
  public long ReadyTimestamp
  {
    get => this.readyTimestamp_;
    set => this.readyTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as ExaminationReadyTimestampResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(ExaminationReadyTimestampResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ReadyTimestamp == other.ReadyTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ReadyTimestamp != 0L)
      hashCode ^= this.ReadyTimestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ReadyTimestamp != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.ReadyTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ReadyTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ReadyTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ExaminationReadyTimestampResponse other)
  {
    if (other == null)
      return;
    if (other.ReadyTimestamp != 0L)
      this.ReadyTimestamp = other.ReadyTimestamp;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.ReadyTimestamp = input.ReadInt64();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.LogPushRequest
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

public sealed class LogPushRequest : 
  IMessage<LogPushRequest>,
  IMessage,
  IEquatable<LogPushRequest>,
  IDeepCloneable<LogPushRequest>
{
  private static readonly MessageParser<LogPushRequest> _parser = new MessageParser<LogPushRequest>((Func<LogPushRequest>) (() => new LogPushRequest()));
  private UnknownFieldSet _unknownFields;
  public const int LogFieldNumber = 1;
  private static readonly FieldCodec<Generic10ArgsLog> _repeated_log_codec = FieldCodec.ForMessage<Generic10ArgsLog>(10U, Generic10ArgsLog.Parser);
  private readonly RepeatedField<Generic10ArgsLog> log_ = new RepeatedField<Generic10ArgsLog>();

  [DebuggerNonUserCode]
  public static MessageParser<LogPushRequest> Parser => LogPushRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => LogReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LogPushRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public LogPushRequest()
  {
  }

  [DebuggerNonUserCode]
  public LogPushRequest(LogPushRequest other)
    : this()
  {
    this.log_ = other.log_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LogPushRequest Clone() => new LogPushRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<Generic10ArgsLog> Log => this.log_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LogPushRequest);

  [DebuggerNonUserCode]
  public bool Equals(LogPushRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.log_.Equals(other.log_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.log_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.log_.WriteTo(output, LogPushRequest._repeated_log_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.log_.CalculateSize(LogPushRequest._repeated_log_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LogPushRequest other)
  {
    if (other == null)
      return;
    this.log_.Add((IEnumerable<Generic10ArgsLog>) other.log_);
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
        this.log_.AddEntriesFrom(input, LogPushRequest._repeated_log_codec);
    }
  }
}

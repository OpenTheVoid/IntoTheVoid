// Decompiled with JetBrains decompiler
// Type: Protos.TimestampSyncPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class TimestampSyncPush : 
  IMessage<TimestampSyncPush>,
  IMessage,
  IEquatable<TimestampSyncPush>,
  IDeepCloneable<TimestampSyncPush>
{
  private static readonly MessageParser<TimestampSyncPush> _parser = new MessageParser<TimestampSyncPush>((Func<TimestampSyncPush>) (() => new TimestampSyncPush()));
  private UnknownFieldSet _unknownFields;
  public const int TimestampFieldNumber = 1;
  private long timestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<TimestampSyncPush> Parser => TimestampSyncPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GlobalReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TimestampSyncPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public TimestampSyncPush()
  {
  }

  [DebuggerNonUserCode]
  public TimestampSyncPush(TimestampSyncPush other)
    : this()
  {
    this.timestamp_ = other.timestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TimestampSyncPush Clone() => new TimestampSyncPush(this);

  [DebuggerNonUserCode]
  public long Timestamp
  {
    get => this.timestamp_;
    set => this.timestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TimestampSyncPush);

  [DebuggerNonUserCode]
  public bool Equals(TimestampSyncPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Timestamp == other.Timestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Timestamp != 0L)
      hashCode ^= this.Timestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Timestamp != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.Timestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Timestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Timestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TimestampSyncPush other)
  {
    if (other == null)
      return;
    if (other.Timestamp != 0L)
      this.Timestamp = other.Timestamp;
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
        this.Timestamp = input.ReadInt64();
    }
  }
}

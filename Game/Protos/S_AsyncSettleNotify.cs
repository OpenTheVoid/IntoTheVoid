// Decompiled with JetBrains decompiler
// Type: Protos.S_AsyncSettleNotify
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

public sealed class S_AsyncSettleNotify : 
  IMessage<S_AsyncSettleNotify>,
  IMessage,
  IEquatable<S_AsyncSettleNotify>,
  IDeepCloneable<S_AsyncSettleNotify>
{
  private static readonly MessageParser<S_AsyncSettleNotify> _parser = new MessageParser<S_AsyncSettleNotify>((Func<S_AsyncSettleNotify>) (() => new S_AsyncSettleNotify()));
  private UnknownFieldSet _unknownFields;
  public const int PlayersInAreaFieldNumber = 1;
  private static readonly FieldCodec<string> _repeated_playersInArea_codec = FieldCodec.ForString(10U);
  private readonly RepeatedField<string> playersInArea_ = new RepeatedField<string>();
  public const int PlayersOutAreaFieldNumber = 2;
  private static readonly FieldCodec<string> _repeated_playersOutArea_codec = FieldCodec.ForString(18U);
  private readonly RepeatedField<string> playersOutArea_ = new RepeatedField<string>();
  public const int WillSettleTimeStampFieldNumber = 3;
  private long willSettleTimeStamp_;

  [DebuggerNonUserCode]
  public static MessageParser<S_AsyncSettleNotify> Parser => S_AsyncSettleNotify._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[61];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_AsyncSettleNotify.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_AsyncSettleNotify()
  {
  }

  [DebuggerNonUserCode]
  public S_AsyncSettleNotify(S_AsyncSettleNotify other)
    : this()
  {
    this.playersInArea_ = other.playersInArea_.Clone();
    this.playersOutArea_ = other.playersOutArea_.Clone();
    this.willSettleTimeStamp_ = other.willSettleTimeStamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_AsyncSettleNotify Clone() => new S_AsyncSettleNotify(this);

  [DebuggerNonUserCode]
  public RepeatedField<string> PlayersInArea => this.playersInArea_;

  [DebuggerNonUserCode]
  public RepeatedField<string> PlayersOutArea => this.playersOutArea_;

  [DebuggerNonUserCode]
  public long WillSettleTimeStamp
  {
    get => this.willSettleTimeStamp_;
    set => this.willSettleTimeStamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_AsyncSettleNotify);

  [DebuggerNonUserCode]
  public bool Equals(S_AsyncSettleNotify other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.playersInArea_.Equals(other.playersInArea_) && this.playersOutArea_.Equals(other.playersOutArea_) && this.WillSettleTimeStamp == other.WillSettleTimeStamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.playersInArea_.GetHashCode() ^ this.playersOutArea_.GetHashCode();
    if (this.WillSettleTimeStamp != 0L)
      hashCode ^= this.WillSettleTimeStamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.playersInArea_.WriteTo(output, S_AsyncSettleNotify._repeated_playersInArea_codec);
    this.playersOutArea_.WriteTo(output, S_AsyncSettleNotify._repeated_playersOutArea_codec);
    if (this.WillSettleTimeStamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.WillSettleTimeStamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.playersInArea_.CalculateSize(S_AsyncSettleNotify._repeated_playersInArea_codec) + this.playersOutArea_.CalculateSize(S_AsyncSettleNotify._repeated_playersOutArea_codec);
    if (this.WillSettleTimeStamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.WillSettleTimeStamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_AsyncSettleNotify other)
  {
    if (other == null)
      return;
    this.playersInArea_.Add((IEnumerable<string>) other.playersInArea_);
    this.playersOutArea_.Add((IEnumerable<string>) other.playersOutArea_);
    if (other.WillSettleTimeStamp != 0L)
      this.WillSettleTimeStamp = other.WillSettleTimeStamp;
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
        case 10:
          this.playersInArea_.AddEntriesFrom(input, S_AsyncSettleNotify._repeated_playersInArea_codec);
          continue;
        case 18:
          this.playersOutArea_.AddEntriesFrom(input, S_AsyncSettleNotify._repeated_playersOutArea_codec);
          continue;
        case 24:
          this.WillSettleTimeStamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

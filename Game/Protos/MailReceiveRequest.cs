// Decompiled with JetBrains decompiler
// Type: Protos.MailReceiveRequest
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

public sealed class MailReceiveRequest : 
  IMessage<MailReceiveRequest>,
  IMessage,
  IEquatable<MailReceiveRequest>,
  IDeepCloneable<MailReceiveRequest>
{
  private static readonly MessageParser<MailReceiveRequest> _parser = new MessageParser<MailReceiveRequest>((Func<MailReceiveRequest>) (() => new MailReceiveRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IsReceiveAllFieldNumber = 1;
  private bool isReceiveAll_;
  public const int SeqIDsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_seqIDs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> seqIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<MailReceiveRequest> Parser => MailReceiveRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MailReceiveRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public MailReceiveRequest()
  {
  }

  [DebuggerNonUserCode]
  public MailReceiveRequest(MailReceiveRequest other)
    : this()
  {
    this.isReceiveAll_ = other.isReceiveAll_;
    this.seqIDs_ = other.seqIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MailReceiveRequest Clone() => new MailReceiveRequest(this);

  [DebuggerNonUserCode]
  public bool IsReceiveAll
  {
    get => this.isReceiveAll_;
    set => this.isReceiveAll_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> SeqIDs => this.seqIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MailReceiveRequest);

  [DebuggerNonUserCode]
  public bool Equals(MailReceiveRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.IsReceiveAll == other.IsReceiveAll && this.seqIDs_.Equals(other.seqIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.IsReceiveAll)
      num ^= this.IsReceiveAll.GetHashCode();
    int hashCode = num ^ this.seqIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.IsReceiveAll)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.IsReceiveAll);
    }
    this.seqIDs_.WriteTo(output, MailReceiveRequest._repeated_seqIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.IsReceiveAll)
      num += 2;
    int size = num + this.seqIDs_.CalculateSize(MailReceiveRequest._repeated_seqIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MailReceiveRequest other)
  {
    if (other == null)
      return;
    if (other.IsReceiveAll)
      this.IsReceiveAll = other.IsReceiveAll;
    this.seqIDs_.Add((IEnumerable<int>) other.seqIDs_);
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
          this.IsReceiveAll = input.ReadBool();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.seqIDs_.AddEntriesFrom(input, MailReceiveRequest._repeated_seqIDs_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

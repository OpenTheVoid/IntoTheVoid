// Decompiled with JetBrains decompiler
// Type: Protos.MailDeleteResponse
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

public sealed class MailDeleteResponse : 
  IMessage<MailDeleteResponse>,
  IMessage,
  IEquatable<MailDeleteResponse>,
  IDeepCloneable<MailDeleteResponse>
{
  private static readonly MessageParser<MailDeleteResponse> _parser = new MessageParser<MailDeleteResponse>((Func<MailDeleteResponse>) (() => new MailDeleteResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_seqIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> seqIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<MailDeleteResponse> Parser => MailDeleteResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[13];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MailDeleteResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MailDeleteResponse()
  {
  }

  [DebuggerNonUserCode]
  public MailDeleteResponse(MailDeleteResponse other)
    : this()
  {
    this.seqIDs_ = other.seqIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MailDeleteResponse Clone() => new MailDeleteResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> SeqIDs => this.seqIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MailDeleteResponse);

  [DebuggerNonUserCode]
  public bool Equals(MailDeleteResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.seqIDs_.Equals(other.seqIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.seqIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.seqIDs_.WriteTo(output, MailDeleteResponse._repeated_seqIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.seqIDs_.CalculateSize(MailDeleteResponse._repeated_seqIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MailDeleteResponse other)
  {
    if (other == null)
      return;
    this.seqIDs_.Add((IEnumerable<int>) other.seqIDs_);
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
        this.seqIDs_.AddEntriesFrom(input, MailDeleteResponse._repeated_seqIDs_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.MailReadResponse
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

public sealed class MailReadResponse : 
  IMessage<MailReadResponse>,
  IMessage,
  IEquatable<MailReadResponse>,
  IDeepCloneable<MailReadResponse>
{
  private static readonly MessageParser<MailReadResponse> _parser = new MessageParser<MailReadResponse>((Func<MailReadResponse>) (() => new MailReadResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MailStateEntityFieldNumber = 1;
  private static readonly FieldCodec<Protos.MailStateEntity> _repeated_mailStateEntity_codec = FieldCodec.ForMessage<Protos.MailStateEntity>(10U, Protos.MailStateEntity.Parser);
  private readonly RepeatedField<Protos.MailStateEntity> mailStateEntity_ = new RepeatedField<Protos.MailStateEntity>();

  [DebuggerNonUserCode]
  public static MessageParser<MailReadResponse> Parser => MailReadResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MailReadResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MailReadResponse()
  {
  }

  [DebuggerNonUserCode]
  public MailReadResponse(MailReadResponse other)
    : this()
  {
    this.mailStateEntity_ = other.mailStateEntity_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MailReadResponse Clone() => new MailReadResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.MailStateEntity> MailStateEntity => this.mailStateEntity_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MailReadResponse);

  [DebuggerNonUserCode]
  public bool Equals(MailReadResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.mailStateEntity_.Equals(other.mailStateEntity_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.mailStateEntity_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.mailStateEntity_.WriteTo(output, MailReadResponse._repeated_mailStateEntity_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.mailStateEntity_.CalculateSize(MailReadResponse._repeated_mailStateEntity_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MailReadResponse other)
  {
    if (other == null)
      return;
    this.mailStateEntity_.Add((IEnumerable<Protos.MailStateEntity>) other.mailStateEntity_);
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
        this.mailStateEntity_.AddEntriesFrom(input, MailReadResponse._repeated_mailStateEntity_codec);
    }
  }
}

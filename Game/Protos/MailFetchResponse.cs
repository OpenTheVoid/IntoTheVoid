// Decompiled with JetBrains decompiler
// Type: Protos.MailFetchResponse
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

public sealed class MailFetchResponse : 
  IMessage<MailFetchResponse>,
  IMessage,
  IEquatable<MailFetchResponse>,
  IDeepCloneable<MailFetchResponse>
{
  private static readonly MessageParser<MailFetchResponse> _parser = new MessageParser<MailFetchResponse>((Func<MailFetchResponse>) (() => new MailFetchResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MailEntitiesFieldNumber = 1;
  private static readonly FieldCodec<MailEntity> _repeated_mailEntities_codec = FieldCodec.ForMessage<MailEntity>(10U, MailEntity.Parser);
  private readonly RepeatedField<MailEntity> mailEntities_ = new RepeatedField<MailEntity>();

  [DebuggerNonUserCode]
  public static MessageParser<MailFetchResponse> Parser => MailFetchResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MailFetchResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MailFetchResponse()
  {
  }

  [DebuggerNonUserCode]
  public MailFetchResponse(MailFetchResponse other)
    : this()
  {
    this.mailEntities_ = other.mailEntities_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MailFetchResponse Clone() => new MailFetchResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<MailEntity> MailEntities => this.mailEntities_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MailFetchResponse);

  [DebuggerNonUserCode]
  public bool Equals(MailFetchResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.mailEntities_.Equals(other.mailEntities_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.mailEntities_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.mailEntities_.WriteTo(output, MailFetchResponse._repeated_mailEntities_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.mailEntities_.CalculateSize(MailFetchResponse._repeated_mailEntities_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MailFetchResponse other)
  {
    if (other == null)
      return;
    this.mailEntities_.Add((IEnumerable<MailEntity>) other.mailEntities_);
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
        this.mailEntities_.AddEntriesFrom(input, MailFetchResponse._repeated_mailEntities_codec);
    }
  }
}

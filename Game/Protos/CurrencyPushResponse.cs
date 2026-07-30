// Decompiled with JetBrains decompiler
// Type: Protos.CurrencyPushResponse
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

public sealed class CurrencyPushResponse : 
  IMessage<CurrencyPushResponse>,
  IMessage,
  IEquatable<CurrencyPushResponse>,
  IDeepCloneable<CurrencyPushResponse>
{
  private static readonly MessageParser<CurrencyPushResponse> _parser = new MessageParser<CurrencyPushResponse>((Func<CurrencyPushResponse>) (() => new CurrencyPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CurrencyEntityFieldNumber = 1;
  private static readonly FieldCodec<Protos.CurrencyEntity> _repeated_currencyEntity_codec = FieldCodec.ForMessage<Protos.CurrencyEntity>(10U, Protos.CurrencyEntity.Parser);
  private readonly RepeatedField<Protos.CurrencyEntity> currencyEntity_ = new RepeatedField<Protos.CurrencyEntity>();

  [DebuggerNonUserCode]
  public static MessageParser<CurrencyPushResponse> Parser => CurrencyPushResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[16 /*0x10*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CurrencyPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CurrencyPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public CurrencyPushResponse(CurrencyPushResponse other)
    : this()
  {
    this.currencyEntity_ = other.currencyEntity_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CurrencyPushResponse Clone() => new CurrencyPushResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.CurrencyEntity> CurrencyEntity => this.currencyEntity_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CurrencyPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(CurrencyPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.currencyEntity_.Equals(other.currencyEntity_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.currencyEntity_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.currencyEntity_.WriteTo(output, CurrencyPushResponse._repeated_currencyEntity_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.currencyEntity_.CalculateSize(CurrencyPushResponse._repeated_currencyEntity_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CurrencyPushResponse other)
  {
    if (other == null)
      return;
    this.currencyEntity_.Add((IEnumerable<Protos.CurrencyEntity>) other.currencyEntity_);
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
        this.currencyEntity_.AddEntriesFrom(input, CurrencyPushResponse._repeated_currencyEntity_codec);
    }
  }
}

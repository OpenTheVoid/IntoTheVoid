// Decompiled with JetBrains decompiler
// Type: Protos.CheatUnlockCityRequest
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

public sealed class CheatUnlockCityRequest : 
  IMessage<CheatUnlockCityRequest>,
  IMessage,
  IEquatable<CheatUnlockCityRequest>,
  IDeepCloneable<CheatUnlockCityRequest>
{
  private static readonly MessageParser<CheatUnlockCityRequest> _parser = new MessageParser<CheatUnlockCityRequest>((Func<CheatUnlockCityRequest>) (() => new CheatUnlockCityRequest()));
  private UnknownFieldSet _unknownFields;
  public const int CityIDFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_cityID_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> cityID_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<CheatUnlockCityRequest> Parser => CheatUnlockCityRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[14];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatUnlockCityRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatUnlockCityRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatUnlockCityRequest(CheatUnlockCityRequest other)
    : this()
  {
    this.cityID_ = other.cityID_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatUnlockCityRequest Clone() => new CheatUnlockCityRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> CityID => this.cityID_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatUnlockCityRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatUnlockCityRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.cityID_.Equals(other.cityID_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.cityID_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.cityID_.WriteTo(output, CheatUnlockCityRequest._repeated_cityID_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.cityID_.CalculateSize(CheatUnlockCityRequest._repeated_cityID_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatUnlockCityRequest other)
  {
    if (other == null)
      return;
    this.cityID_.Add((IEnumerable<int>) other.cityID_);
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
        this.cityID_.AddEntriesFrom(input, CheatUnlockCityRequest._repeated_cityID_codec);
    }
  }
}

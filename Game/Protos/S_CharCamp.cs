// Decompiled with JetBrains decompiler
// Type: Protos.S_CharCamp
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

public sealed class S_CharCamp : 
  IMessage<S_CharCamp>,
  IMessage,
  IEquatable<S_CharCamp>,
  IDeepCloneable<S_CharCamp>
{
  private static readonly MessageParser<S_CharCamp> _parser = new MessageParser<S_CharCamp>((Func<S_CharCamp>) (() => new S_CharCamp()));
  private UnknownFieldSet _unknownFields;
  public const int CampFieldNumber = 1;
  private static readonly MapField<int, int>.Codec _map_camp_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<int, int> camp_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<S_CharCamp> Parser => S_CharCamp._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[35];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_CharCamp.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_CharCamp()
  {
  }

  [DebuggerNonUserCode]
  public S_CharCamp(S_CharCamp other)
    : this()
  {
    this.camp_ = other.camp_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_CharCamp Clone() => new S_CharCamp(this);

  [DebuggerNonUserCode]
  public MapField<int, int> Camp => this.camp_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_CharCamp);

  [DebuggerNonUserCode]
  public bool Equals(S_CharCamp other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Camp.Equals(other.Camp) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.Camp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.camp_.WriteTo(output, S_CharCamp._map_camp_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.camp_.CalculateSize(S_CharCamp._map_camp_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_CharCamp other)
  {
    if (other == null)
      return;
    this.camp_.Add((IDictionary<int, int>) other.camp_);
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
        this.camp_.AddEntriesFrom(input, S_CharCamp._map_camp_codec);
    }
  }
}

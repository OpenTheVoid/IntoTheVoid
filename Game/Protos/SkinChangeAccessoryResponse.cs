// Decompiled with JetBrains decompiler
// Type: Protos.SkinChangeAccessoryResponse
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

public sealed class SkinChangeAccessoryResponse : 
  IMessage<SkinChangeAccessoryResponse>,
  IMessage,
  IEquatable<SkinChangeAccessoryResponse>,
  IDeepCloneable<SkinChangeAccessoryResponse>
{
  private static readonly MessageParser<SkinChangeAccessoryResponse> _parser = new MessageParser<SkinChangeAccessoryResponse>((Func<SkinChangeAccessoryResponse>) (() => new SkinChangeAccessoryResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int SkinIDFieldNumber = 2;
  private int skinID_;
  public const int AccessoryFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_accessory_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> accessory_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<SkinChangeAccessoryResponse> Parser
  {
    get => SkinChangeAccessoryResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[171];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SkinChangeAccessoryResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SkinChangeAccessoryResponse()
  {
  }

  [DebuggerNonUserCode]
  public SkinChangeAccessoryResponse(SkinChangeAccessoryResponse other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.skinID_ = other.skinID_;
    this.accessory_ = other.accessory_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SkinChangeAccessoryResponse Clone() => new SkinChangeAccessoryResponse(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int SkinID
  {
    get => this.skinID_;
    set => this.skinID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> Accessory => this.accessory_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SkinChangeAccessoryResponse);

  [DebuggerNonUserCode]
  public bool Equals(SkinChangeAccessoryResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.SkinID == other.SkinID && this.Accessory.Equals(other.Accessory) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.SeqID != 0)
    {
      int num3 = num1;
      num2 = this.SeqID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.SkinID != 0)
    {
      int num4 = num1;
      num2 = this.SkinID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.Accessory.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.SkinID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SkinID);
    }
    this.accessory_.WriteTo(output, SkinChangeAccessoryResponse._map_accessory_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.SkinID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SkinID);
    int size = num + this.accessory_.CalculateSize(SkinChangeAccessoryResponse._map_accessory_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SkinChangeAccessoryResponse other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.SkinID != 0)
      this.SkinID = other.SkinID;
    this.accessory_.Add((IDictionary<int, int>) other.accessory_);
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
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SkinID = input.ReadInt32();
          continue;
        case 26:
          this.accessory_.AddEntriesFrom(input, SkinChangeAccessoryResponse._map_accessory_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

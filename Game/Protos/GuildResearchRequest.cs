// Decompiled with JetBrains decompiler
// Type: Protos.GuildResearchRequest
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

public sealed class GuildResearchRequest : 
  IMessage<GuildResearchRequest>,
  IMessage,
  IEquatable<GuildResearchRequest>,
  IDeepCloneable<GuildResearchRequest>
{
  private static readonly MessageParser<GuildResearchRequest> _parser = new MessageParser<GuildResearchRequest>((Func<GuildResearchRequest>) (() => new GuildResearchRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private int id_;
  public const int TypeFieldNumber = 2;
  private int type_;
  public const int ItemNumFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_itemNum_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> itemNum_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<GuildResearchRequest> Parser => GuildResearchRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[55];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildResearchRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildResearchRequest()
  {
  }

  [DebuggerNonUserCode]
  public GuildResearchRequest(GuildResearchRequest other)
    : this()
  {
    this.id_ = other.id_;
    this.type_ = other.type_;
    this.itemNum_ = other.itemNum_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildResearchRequest Clone() => new GuildResearchRequest(this);

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> ItemNum => this.itemNum_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildResearchRequest);

  [DebuggerNonUserCode]
  public bool Equals(GuildResearchRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.Type == other.Type && this.ItemNum.Equals(other.ItemNum) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.Id != 0)
    {
      int num3 = num1;
      num2 = this.Id;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.Type != 0)
    {
      int num4 = num1;
      num2 = this.Type;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.ItemNum.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Id != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Id);
    }
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Type);
    }
    this.itemNum_.WriteTo(output, GuildResearchRequest._map_itemNum_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Id != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Id);
    if (this.Type != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    int size = num + this.itemNum_.CalculateSize(GuildResearchRequest._map_itemNum_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildResearchRequest other)
  {
    if (other == null)
      return;
    if (other.Id != 0)
      this.Id = other.Id;
    if (other.Type != 0)
      this.Type = other.Type;
    this.itemNum_.Add((IDictionary<int, int>) other.itemNum_);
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
          this.Id = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Type = input.ReadInt32();
          continue;
        case 26:
          this.itemNum_.AddEntriesFrom(input, GuildResearchRequest._map_itemNum_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

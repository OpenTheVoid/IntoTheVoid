// Decompiled with JetBrains decompiler
// Type: Protos.GuildFurnitureBuildRequest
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

public sealed class GuildFurnitureBuildRequest : 
  IMessage<GuildFurnitureBuildRequest>,
  IMessage,
  IEquatable<GuildFurnitureBuildRequest>,
  IDeepCloneable<GuildFurnitureBuildRequest>
{
  private static readonly MessageParser<GuildFurnitureBuildRequest> _parser = new MessageParser<GuildFurnitureBuildRequest>((Func<GuildFurnitureBuildRequest>) (() => new GuildFurnitureBuildRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private long seqID_;
  public const int TypeFieldNumber = 2;
  private int type_;
  public const int ItemNumFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_itemNum_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> itemNum_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<GuildFurnitureBuildRequest> Parser
  {
    get => GuildFurnitureBuildRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[62];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildFurnitureBuildRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildRequest()
  {
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildRequest(GuildFurnitureBuildRequest other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.type_ = other.type_;
    this.itemNum_ = other.itemNum_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildRequest Clone() => new GuildFurnitureBuildRequest(this);

  [DebuggerNonUserCode]
  public long SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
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
  public override bool Equals(object other) => this.Equals(other as GuildFurnitureBuildRequest);

  [DebuggerNonUserCode]
  public bool Equals(GuildFurnitureBuildRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.Type == other.Type && this.ItemNum.Equals(other.ItemNum) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.SeqID != 0L)
      num ^= this.SeqID.GetHashCode();
    if (this.Type != 0)
      num ^= this.Type.GetHashCode();
    int hashCode = num ^ this.ItemNum.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.SeqID);
    }
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Type);
    }
    this.itemNum_.WriteTo(output, GuildFurnitureBuildRequest._map_itemNum_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SeqID != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.SeqID);
    if (this.Type != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    int size = num + this.itemNum_.CalculateSize(GuildFurnitureBuildRequest._map_itemNum_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildFurnitureBuildRequest other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0L)
      this.SeqID = other.SeqID;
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
          this.SeqID = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.Type = input.ReadInt32();
          continue;
        case 26:
          this.itemNum_.AddEntriesFrom(input, GuildFurnitureBuildRequest._map_itemNum_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

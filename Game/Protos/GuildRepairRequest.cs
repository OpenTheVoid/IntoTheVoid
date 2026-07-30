// Decompiled with JetBrains decompiler
// Type: Protos.GuildRepairRequest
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

public sealed class GuildRepairRequest : 
  IMessage<GuildRepairRequest>,
  IMessage,
  IEquatable<GuildRepairRequest>,
  IDeepCloneable<GuildRepairRequest>
{
  private static readonly MessageParser<GuildRepairRequest> _parser = new MessageParser<GuildRepairRequest>((Func<GuildRepairRequest>) (() => new GuildRepairRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private int id_;
  public const int TypeFieldNumber = 2;
  private GuildRepairType type_;
  public const int ItemNumFieldNumber = 3;
  private static readonly MapField<int, long>.Codec _map_itemNum_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt64(16U /*0x10*/, 0L), 26U);
  private readonly MapField<int, long> itemNum_ = new MapField<int, long>();

  [DebuggerNonUserCode]
  public static MessageParser<GuildRepairRequest> Parser => GuildRepairRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[35];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildRepairRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildRepairRequest()
  {
  }

  [DebuggerNonUserCode]
  public GuildRepairRequest(GuildRepairRequest other)
    : this()
  {
    this.id_ = other.id_;
    this.type_ = other.type_;
    this.itemNum_ = other.itemNum_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildRepairRequest Clone() => new GuildRepairRequest(this);

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public GuildRepairType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, long> ItemNum => this.itemNum_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildRepairRequest);

  [DebuggerNonUserCode]
  public bool Equals(GuildRepairRequest other)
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
    int num = 1;
    if (this.Id != 0)
      num ^= this.Id.GetHashCode();
    if (this.Type != GuildRepairType.RepairCommit)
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
    if (this.Id != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Id);
    }
    if (this.Type != GuildRepairType.RepairCommit)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Type);
    }
    this.itemNum_.WriteTo(output, GuildRepairRequest._map_itemNum_codec);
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
    if (this.Type != GuildRepairType.RepairCommit)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    int size = num + this.itemNum_.CalculateSize(GuildRepairRequest._map_itemNum_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildRepairRequest other)
  {
    if (other == null)
      return;
    if (other.Id != 0)
      this.Id = other.Id;
    if (other.Type != GuildRepairType.RepairCommit)
      this.Type = other.Type;
    this.itemNum_.Add((IDictionary<int, long>) other.itemNum_);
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
          this.Type = (GuildRepairType) input.ReadEnum();
          continue;
        case 26:
          this.itemNum_.AddEntriesFrom(input, GuildRepairRequest._map_itemNum_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

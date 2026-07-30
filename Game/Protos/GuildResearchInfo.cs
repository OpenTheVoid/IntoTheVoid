// Decompiled with JetBrains decompiler
// Type: Protos.GuildResearchInfo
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

public sealed class GuildResearchInfo : 
  IMessage<GuildResearchInfo>,
  IMessage,
  IEquatable<GuildResearchInfo>,
  IDeepCloneable<GuildResearchInfo>
{
  private static readonly MessageParser<GuildResearchInfo> _parser = new MessageParser<GuildResearchInfo>((Func<GuildResearchInfo>) (() => new GuildResearchInfo()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private int id_;
  public const int EndTimeFieldNumber = 2;
  private long endTime_;
  public const int ItemNumFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_itemNum_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> itemNum_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<GuildResearchInfo> Parser => GuildResearchInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[59];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildResearchInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildResearchInfo()
  {
  }

  [DebuggerNonUserCode]
  public GuildResearchInfo(GuildResearchInfo other)
    : this()
  {
    this.id_ = other.id_;
    this.endTime_ = other.endTime_;
    this.itemNum_ = other.itemNum_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildResearchInfo Clone() => new GuildResearchInfo(this);

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public long EndTime
  {
    get => this.endTime_;
    set => this.endTime_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> ItemNum => this.itemNum_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildResearchInfo);

  [DebuggerNonUserCode]
  public bool Equals(GuildResearchInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.EndTime == other.EndTime && this.ItemNum.Equals(other.ItemNum) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Id != 0)
      num ^= this.Id.GetHashCode();
    if (this.EndTime != 0L)
      num ^= this.EndTime.GetHashCode();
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
    if (this.EndTime != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.EndTime);
    }
    this.itemNum_.WriteTo(output, GuildResearchInfo._map_itemNum_codec);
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
    if (this.EndTime != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.EndTime);
    int size = num + this.itemNum_.CalculateSize(GuildResearchInfo._map_itemNum_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildResearchInfo other)
  {
    if (other == null)
      return;
    if (other.Id != 0)
      this.Id = other.Id;
    if (other.EndTime != 0L)
      this.EndTime = other.EndTime;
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
          this.EndTime = input.ReadInt64();
          continue;
        case 26:
          this.itemNum_.AddEntriesFrom(input, GuildResearchInfo._map_itemNum_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

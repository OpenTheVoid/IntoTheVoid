// Decompiled with JetBrains decompiler
// Type: Protos.GuildRepairInfo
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

public sealed class GuildRepairInfo : 
  IMessage<GuildRepairInfo>,
  IMessage,
  IEquatable<GuildRepairInfo>,
  IDeepCloneable<GuildRepairInfo>
{
  private static readonly MessageParser<GuildRepairInfo> _parser = new MessageParser<GuildRepairInfo>((Func<GuildRepairInfo>) (() => new GuildRepairInfo()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private int id_;
  public const int ItemNumFieldNumber = 2;
  private static readonly MapField<int, long>.Codec _map_itemNum_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt64(16U /*0x10*/, 0L), 18U);
  private readonly MapField<int, long> itemNum_ = new MapField<int, long>();
  public const int RepairedTimeFieldNumber = 3;
  private long repairedTime_;
  public const int LevelFieldNumber = 4;
  private int level_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildRepairInfo> Parser => GuildRepairInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildRepairInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildRepairInfo()
  {
  }

  [DebuggerNonUserCode]
  public GuildRepairInfo(GuildRepairInfo other)
    : this()
  {
    this.id_ = other.id_;
    this.itemNum_ = other.itemNum_.Clone();
    this.repairedTime_ = other.repairedTime_;
    this.level_ = other.level_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildRepairInfo Clone() => new GuildRepairInfo(this);

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, long> ItemNum => this.itemNum_;

  [DebuggerNonUserCode]
  public long RepairedTime
  {
    get => this.repairedTime_;
    set => this.repairedTime_ = value;
  }

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildRepairInfo);

  [DebuggerNonUserCode]
  public bool Equals(GuildRepairInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.ItemNum.Equals(other.ItemNum) && this.RepairedTime == other.RepairedTime && this.Level == other.Level && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    int hashCode1 = num1 ^ this.ItemNum.GetHashCode();
    if (this.RepairedTime != 0L)
      hashCode1 ^= this.RepairedTime.GetHashCode();
    if (this.Level != 0)
    {
      int num4 = hashCode1;
      num2 = this.Level;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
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
    this.itemNum_.WriteTo(output, GuildRepairInfo._map_itemNum_codec);
    if (this.RepairedTime != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.RepairedTime);
    }
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Level);
    }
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
    int size = num + this.itemNum_.CalculateSize(GuildRepairInfo._map_itemNum_codec);
    if (this.RepairedTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.RepairedTime);
    if (this.Level != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildRepairInfo other)
  {
    if (other == null)
      return;
    if (other.Id != 0)
      this.Id = other.Id;
    this.itemNum_.Add((IDictionary<int, long>) other.itemNum_);
    if (other.RepairedTime != 0L)
      this.RepairedTime = other.RepairedTime;
    if (other.Level != 0)
      this.Level = other.Level;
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
        case 18:
          this.itemNum_.AddEntriesFrom(input, GuildRepairInfo._map_itemNum_codec);
          continue;
        case 24:
          this.RepairedTime = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
          this.Level = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

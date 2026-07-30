// Decompiled with JetBrains decompiler
// Type: Protos.FrameS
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

public sealed class FrameS : IMessage<FrameS>, IMessage, IEquatable<FrameS>, IDeepCloneable<FrameS>
{
  private static readonly MessageParser<FrameS> _parser = new MessageParser<FrameS>((Func<FrameS>) (() => new FrameS()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int RankFieldNumber = 3;
  private int rank_;
  public const int ModsFieldNumber = 4;
  private static readonly MapField<int, Mod>.Codec _map_mods_codec = new MapField<int, Mod>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<Mod>(18U, Mod.Parser), 34U);
  private readonly MapField<int, Mod> mods_ = new MapField<int, Mod>();
  public const int SkinInfoFieldNumber = 5;
  private SkinItemInfo skinInfo_;
  public const int SkillMapFieldNumber = 6;
  private static readonly MapField<int, int>.Codec _map_skillMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 50U);
  private readonly MapField<int, int> skillMap_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<FrameS> Parser => FrameS._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[74];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FrameS.Descriptor;
  }

  [DebuggerNonUserCode]
  public FrameS()
  {
  }

  [DebuggerNonUserCode]
  public FrameS(FrameS other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.itemID_ = other.itemID_;
    this.rank_ = other.rank_;
    this.mods_ = other.mods_.Clone();
    this.skinInfo_ = other.skinInfo_ != null ? other.skinInfo_.Clone() : (SkinItemInfo) null;
    this.skillMap_ = other.skillMap_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FrameS Clone() => new FrameS(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, Mod> Mods => this.mods_;

  [DebuggerNonUserCode]
  public SkinItemInfo SkinInfo
  {
    get => this.skinInfo_;
    set => this.skinInfo_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> SkillMap => this.skillMap_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FrameS);

  [DebuggerNonUserCode]
  public bool Equals(FrameS other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.ItemID == other.ItemID && this.Rank == other.Rank && this.Mods.Equals(other.Mods) && object.Equals((object) this.SkinInfo, (object) other.SkinInfo) && this.SkillMap.Equals(other.SkillMap) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.ItemID != 0)
    {
      int num4 = num1;
      num2 = this.ItemID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.Rank != 0)
    {
      int num5 = num1;
      num2 = this.Rank;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    int num6 = num1 ^ this.Mods.GetHashCode();
    if (this.skinInfo_ != null)
      num6 ^= this.SkinInfo.GetHashCode();
    int hashCode1 = num6 ^ this.SkillMap.GetHashCode();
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
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemID);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Rank);
    }
    this.mods_.WriteTo(output, FrameS._map_mods_codec);
    if (this.skinInfo_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.SkinInfo);
    }
    this.skillMap_.WriteTo(output, FrameS._map_skillMap_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num1 = 0;
    if (this.SeqID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.ItemID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.Rank != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    int num2 = num1 + this.mods_.CalculateSize(FrameS._map_mods_codec);
    if (this.skinInfo_ != null)
      num2 += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.SkinInfo);
    int size = num2 + this.skillMap_.CalculateSize(FrameS._map_skillMap_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FrameS other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    this.mods_.Add((IDictionary<int, Mod>) other.mods_);
    if (other.skinInfo_ != null)
    {
      if (this.skinInfo_ == null)
        this.SkinInfo = new SkinItemInfo();
      this.SkinInfo.MergeFrom(other.SkinInfo);
    }
    this.skillMap_.Add((IDictionary<int, int>) other.skillMap_);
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
          this.ItemID = input.ReadInt32();
          continue;
        case 24:
          this.Rank = input.ReadInt32();
          continue;
        case 34:
          this.mods_.AddEntriesFrom(input, FrameS._map_mods_codec);
          continue;
        case 42:
          if (this.skinInfo_ == null)
            this.SkinInfo = new SkinItemInfo();
          input.ReadMessage((IMessage) this.SkinInfo);
          continue;
        case 50:
          this.skillMap_.AddEntriesFrom(input, FrameS._map_skillMap_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

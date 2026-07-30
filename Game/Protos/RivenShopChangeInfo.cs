// Decompiled with JetBrains decompiler
// Type: Protos.RivenShopChangeInfo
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

public sealed class RivenShopChangeInfo : 
  IMessage<RivenShopChangeInfo>,
  IMessage,
  IEquatable<RivenShopChangeInfo>,
  IDeepCloneable<RivenShopChangeInfo>
{
  private static readonly MessageParser<RivenShopChangeInfo> _parser = new MessageParser<RivenShopChangeInfo>((Func<RivenShopChangeInfo>) (() => new RivenShopChangeInfo()));
  private UnknownFieldSet _unknownFields;
  public const int IsOpeningFieldNumber = 1;
  private bool isOpening_;
  public const int CurrentSeasonFieldNumber = 2;
  private int currentSeason_;
  public const int ThisSeasonProductFieldNumber = 3;
  private static readonly FieldCodec<ProductsInfo> _repeated_thisSeasonProduct_codec = FieldCodec.ForMessage<ProductsInfo>(26U, ProductsInfo.Parser);
  private readonly RepeatedField<ProductsInfo> thisSeasonProduct_ = new RepeatedField<ProductsInfo>();
  public const int NextSeasonProductFieldNumber = 4;
  private static readonly FieldCodec<ProductsInfo> _repeated_nextSeasonProduct_codec = FieldCodec.ForMessage<ProductsInfo>(34U, ProductsInfo.Parser);
  private readonly RepeatedField<ProductsInfo> nextSeasonProduct_ = new RepeatedField<ProductsInfo>();
  public const int StartTimestampFieldNumber = 5;
  private long startTimestamp_;
  public const int EndTimestampFieldNumber = 6;
  private long endTimestamp_;
  public const int IsNewRefreshCheckedFieldNumber = 7;
  private bool isNewRefreshChecked_;

  [DebuggerNonUserCode]
  public static MessageParser<RivenShopChangeInfo> Parser => RivenShopChangeInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[30];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RivenShopChangeInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public RivenShopChangeInfo()
  {
  }

  [DebuggerNonUserCode]
  public RivenShopChangeInfo(RivenShopChangeInfo other)
    : this()
  {
    this.isOpening_ = other.isOpening_;
    this.currentSeason_ = other.currentSeason_;
    this.thisSeasonProduct_ = other.thisSeasonProduct_.Clone();
    this.nextSeasonProduct_ = other.nextSeasonProduct_.Clone();
    this.startTimestamp_ = other.startTimestamp_;
    this.endTimestamp_ = other.endTimestamp_;
    this.isNewRefreshChecked_ = other.isNewRefreshChecked_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RivenShopChangeInfo Clone() => new RivenShopChangeInfo(this);

  [DebuggerNonUserCode]
  public bool IsOpening
  {
    get => this.isOpening_;
    set => this.isOpening_ = value;
  }

  [DebuggerNonUserCode]
  public int CurrentSeason
  {
    get => this.currentSeason_;
    set => this.currentSeason_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ProductsInfo> ThisSeasonProduct => this.thisSeasonProduct_;

  [DebuggerNonUserCode]
  public RepeatedField<ProductsInfo> NextSeasonProduct => this.nextSeasonProduct_;

  [DebuggerNonUserCode]
  public long StartTimestamp
  {
    get => this.startTimestamp_;
    set => this.startTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public long EndTimestamp
  {
    get => this.endTimestamp_;
    set => this.endTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsNewRefreshChecked
  {
    get => this.isNewRefreshChecked_;
    set => this.isNewRefreshChecked_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RivenShopChangeInfo);

  [DebuggerNonUserCode]
  public bool Equals(RivenShopChangeInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.IsOpening == other.IsOpening && this.CurrentSeason == other.CurrentSeason && this.thisSeasonProduct_.Equals(other.thisSeasonProduct_) && this.nextSeasonProduct_.Equals(other.nextSeasonProduct_) && this.StartTimestamp == other.StartTimestamp && this.EndTimestamp == other.EndTimestamp && this.IsNewRefreshChecked == other.IsNewRefreshChecked && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    bool flag;
    if (this.IsOpening)
    {
      int num2 = num1;
      flag = this.IsOpening;
      int hashCode = flag.GetHashCode();
      num1 = num2 ^ hashCode;
    }
    if (this.CurrentSeason != 0)
      num1 ^= this.CurrentSeason.GetHashCode();
    int hashCode1 = num1 ^ this.thisSeasonProduct_.GetHashCode() ^ this.nextSeasonProduct_.GetHashCode();
    long num3;
    if (this.StartTimestamp != 0L)
    {
      int num4 = hashCode1;
      num3 = this.StartTimestamp;
      int hashCode2 = num3.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.EndTimestamp != 0L)
    {
      int num5 = hashCode1;
      num3 = this.EndTimestamp;
      int hashCode3 = num3.GetHashCode();
      hashCode1 = num5 ^ hashCode3;
    }
    if (this.IsNewRefreshChecked)
    {
      int num6 = hashCode1;
      flag = this.IsNewRefreshChecked;
      int hashCode4 = flag.GetHashCode();
      hashCode1 = num6 ^ hashCode4;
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
    if (this.IsOpening)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.IsOpening);
    }
    if (this.CurrentSeason != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CurrentSeason);
    }
    this.thisSeasonProduct_.WriteTo(output, RivenShopChangeInfo._repeated_thisSeasonProduct_codec);
    this.nextSeasonProduct_.WriteTo(output, RivenShopChangeInfo._repeated_nextSeasonProduct_codec);
    if (this.StartTimestamp != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.StartTimestamp);
    }
    if (this.EndTimestamp != 0L)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt64(this.EndTimestamp);
    }
    if (this.IsNewRefreshChecked)
    {
      output.WriteRawTag((byte) 56);
      output.WriteBool(this.IsNewRefreshChecked);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.IsOpening)
      num += 2;
    if (this.CurrentSeason != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentSeason);
    int size = num + this.thisSeasonProduct_.CalculateSize(RivenShopChangeInfo._repeated_thisSeasonProduct_codec) + this.nextSeasonProduct_.CalculateSize(RivenShopChangeInfo._repeated_nextSeasonProduct_codec);
    if (this.StartTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.StartTimestamp);
    if (this.EndTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.EndTimestamp);
    if (this.IsNewRefreshChecked)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RivenShopChangeInfo other)
  {
    if (other == null)
      return;
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
    if (other.CurrentSeason != 0)
      this.CurrentSeason = other.CurrentSeason;
    this.thisSeasonProduct_.Add((IEnumerable<ProductsInfo>) other.thisSeasonProduct_);
    this.nextSeasonProduct_.Add((IEnumerable<ProductsInfo>) other.nextSeasonProduct_);
    if (other.StartTimestamp != 0L)
      this.StartTimestamp = other.StartTimestamp;
    if (other.EndTimestamp != 0L)
      this.EndTimestamp = other.EndTimestamp;
    if (other.IsNewRefreshChecked)
      this.IsNewRefreshChecked = other.IsNewRefreshChecked;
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
          this.IsOpening = input.ReadBool();
          continue;
        case 16 /*0x10*/:
          this.CurrentSeason = input.ReadInt32();
          continue;
        case 26:
          this.thisSeasonProduct_.AddEntriesFrom(input, RivenShopChangeInfo._repeated_thisSeasonProduct_codec);
          continue;
        case 34:
          this.nextSeasonProduct_.AddEntriesFrom(input, RivenShopChangeInfo._repeated_nextSeasonProduct_codec);
          continue;
        case 40:
          this.StartTimestamp = input.ReadInt64();
          continue;
        case 48 /*0x30*/:
          this.EndTimestamp = input.ReadInt64();
          continue;
        case 56:
          this.IsNewRefreshChecked = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

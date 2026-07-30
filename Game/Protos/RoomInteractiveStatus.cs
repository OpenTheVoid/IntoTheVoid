// Decompiled with JetBrains decompiler
// Type: Protos.RoomInteractiveStatus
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

public sealed class RoomInteractiveStatus : 
  IMessage<RoomInteractiveStatus>,
  IMessage,
  IEquatable<RoomInteractiveStatus>,
  IDeepCloneable<RoomInteractiveStatus>
{
  private static readonly MessageParser<RoomInteractiveStatus> _parser = new MessageParser<RoomInteractiveStatus>((Func<RoomInteractiveStatus>) (() => new RoomInteractiveStatus()));
  private UnknownFieldSet _unknownFields;
  public const int ExcelIDFieldNumber = 1;
  private int excelID_;
  public const int ParamFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_param_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> param_ = new RepeatedField<int>();
  public const int TimeFieldNumber = 3;
  private long time_;

  [DebuggerNonUserCode]
  public static MessageParser<RoomInteractiveStatus> Parser => RoomInteractiveStatus._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[103];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoomInteractiveStatus.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoomInteractiveStatus()
  {
  }

  [DebuggerNonUserCode]
  public RoomInteractiveStatus(RoomInteractiveStatus other)
    : this()
  {
    this.excelID_ = other.excelID_;
    this.param_ = other.param_.Clone();
    this.time_ = other.time_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoomInteractiveStatus Clone() => new RoomInteractiveStatus(this);

  [DebuggerNonUserCode]
  public int ExcelID
  {
    get => this.excelID_;
    set => this.excelID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> Param => this.param_;

  [DebuggerNonUserCode]
  public long Time
  {
    get => this.time_;
    set => this.time_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoomInteractiveStatus);

  [DebuggerNonUserCode]
  public bool Equals(RoomInteractiveStatus other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ExcelID == other.ExcelID && this.param_.Equals(other.param_) && this.Time == other.Time && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.ExcelID != 0)
      num ^= this.ExcelID.GetHashCode();
    int hashCode = num ^ this.param_.GetHashCode();
    if (this.Time != 0L)
      hashCode ^= this.Time.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ExcelID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ExcelID);
    }
    this.param_.WriteTo(output, RoomInteractiveStatus._repeated_param_codec);
    if (this.Time != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.Time);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.ExcelID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ExcelID);
    int size = num + this.param_.CalculateSize(RoomInteractiveStatus._repeated_param_codec);
    if (this.Time != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Time);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoomInteractiveStatus other)
  {
    if (other == null)
      return;
    if (other.ExcelID != 0)
      this.ExcelID = other.ExcelID;
    this.param_.Add((IEnumerable<int>) other.param_);
    if (other.Time != 0L)
      this.Time = other.Time;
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
          this.ExcelID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.param_.AddEntriesFrom(input, RoomInteractiveStatus._repeated_param_codec);
          continue;
        case 24:
          this.Time = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

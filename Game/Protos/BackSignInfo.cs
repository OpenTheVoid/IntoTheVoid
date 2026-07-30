// Decompiled with JetBrains decompiler
// Type: Protos.BackSignInfo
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

public sealed class BackSignInfo : 
  IMessage<BackSignInfo>,
  IMessage,
  IEquatable<BackSignInfo>,
  IDeepCloneable<BackSignInfo>
{
  private static readonly MessageParser<BackSignInfo> _parser = new MessageParser<BackSignInfo>((Func<BackSignInfo>) (() => new BackSignInfo()));
  private UnknownFieldSet _unknownFields;
  public const int CheckDayFieldNumber = 1;
  private int checkDay_;
  public const int PickedDaysFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_pickedDays_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> pickedDays_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<BackSignInfo> Parser => BackSignInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => BackReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BackSignInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public BackSignInfo()
  {
  }

  [DebuggerNonUserCode]
  public BackSignInfo(BackSignInfo other)
    : this()
  {
    this.checkDay_ = other.checkDay_;
    this.pickedDays_ = other.pickedDays_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BackSignInfo Clone() => new BackSignInfo(this);

  [DebuggerNonUserCode]
  public int CheckDay
  {
    get => this.checkDay_;
    set => this.checkDay_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> PickedDays => this.pickedDays_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BackSignInfo);

  [DebuggerNonUserCode]
  public bool Equals(BackSignInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CheckDay == other.CheckDay && this.pickedDays_.Equals(other.pickedDays_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.CheckDay != 0)
      num ^= this.CheckDay.GetHashCode();
    int hashCode = num ^ this.pickedDays_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CheckDay != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CheckDay);
    }
    this.pickedDays_.WriteTo(output, BackSignInfo._repeated_pickedDays_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CheckDay != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CheckDay);
    int size = num + this.pickedDays_.CalculateSize(BackSignInfo._repeated_pickedDays_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BackSignInfo other)
  {
    if (other == null)
      return;
    if (other.CheckDay != 0)
      this.CheckDay = other.CheckDay;
    this.pickedDays_.Add((IEnumerable<int>) other.pickedDays_);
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
          this.CheckDay = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.pickedDays_.AddEntriesFrom(input, BackSignInfo._repeated_pickedDays_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

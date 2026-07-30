// Decompiled with JetBrains decompiler
// Type: Protos.SevenDaysCheckInfoResponse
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

public sealed class SevenDaysCheckInfoResponse : 
  IMessage<SevenDaysCheckInfoResponse>,
  IMessage,
  IEquatable<SevenDaysCheckInfoResponse>,
  IDeepCloneable<SevenDaysCheckInfoResponse>
{
  private static readonly MessageParser<SevenDaysCheckInfoResponse> _parser = new MessageParser<SevenDaysCheckInfoResponse>((Func<SevenDaysCheckInfoResponse>) (() => new SevenDaysCheckInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CheckedDaysFieldNumber = 1;
  private int checkedDays_;
  public const int RewardedDaysFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_rewardedDays_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> rewardedDays_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<SevenDaysCheckInfoResponse> Parser
  {
    get => SevenDaysCheckInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SevenDaysCheckInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SevenDaysCheckInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public SevenDaysCheckInfoResponse(SevenDaysCheckInfoResponse other)
    : this()
  {
    this.checkedDays_ = other.checkedDays_;
    this.rewardedDays_ = other.rewardedDays_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SevenDaysCheckInfoResponse Clone() => new SevenDaysCheckInfoResponse(this);

  [DebuggerNonUserCode]
  public int CheckedDays
  {
    get => this.checkedDays_;
    set => this.checkedDays_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedDays => this.rewardedDays_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SevenDaysCheckInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(SevenDaysCheckInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CheckedDays == other.CheckedDays && this.rewardedDays_.Equals(other.rewardedDays_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.CheckedDays != 0)
      num ^= this.CheckedDays.GetHashCode();
    int hashCode = num ^ this.rewardedDays_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CheckedDays != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CheckedDays);
    }
    this.rewardedDays_.WriteTo(output, SevenDaysCheckInfoResponse._repeated_rewardedDays_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CheckedDays != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CheckedDays);
    int size = num + this.rewardedDays_.CalculateSize(SevenDaysCheckInfoResponse._repeated_rewardedDays_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SevenDaysCheckInfoResponse other)
  {
    if (other == null)
      return;
    if (other.CheckedDays != 0)
      this.CheckedDays = other.CheckedDays;
    this.rewardedDays_.Add((IEnumerable<int>) other.rewardedDays_);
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
          this.CheckedDays = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.rewardedDays_.AddEntriesFrom(input, SevenDaysCheckInfoResponse._repeated_rewardedDays_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

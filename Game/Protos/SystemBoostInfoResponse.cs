// Decompiled with JetBrains decompiler
// Type: Protos.SystemBoostInfoResponse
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

public sealed class SystemBoostInfoResponse : 
  IMessage<SystemBoostInfoResponse>,
  IMessage,
  IEquatable<SystemBoostInfoResponse>,
  IDeepCloneable<SystemBoostInfoResponse>
{
  private static readonly MessageParser<SystemBoostInfoResponse> _parser = new MessageParser<SystemBoostInfoResponse>((Func<SystemBoostInfoResponse>) (() => new SystemBoostInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int IsOpeningFieldNumber = 2;
  private bool isOpening_;
  public const int StartTimestampFieldNumber = 3;
  private long startTimestamp_;
  public const int EndTimestampFieldNumber = 4;
  private long endTimestamp_;
  public const int BoostsFieldNumber = 5;
  private static readonly FieldCodec<BoostType> _repeated_boosts_codec = FieldCodec.ForMessage<BoostType>(42U, BoostType.Parser);
  private readonly RepeatedField<BoostType> boosts_ = new RepeatedField<BoostType>();
  public const int IsNewRefreshCheckedFieldNumber = 6;
  private bool isNewRefreshChecked_;

  [DebuggerNonUserCode]
  public static MessageParser<SystemBoostInfoResponse> Parser => SystemBoostInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[84];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SystemBoostInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SystemBoostInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public SystemBoostInfoResponse(SystemBoostInfoResponse other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.isOpening_ = other.isOpening_;
    this.startTimestamp_ = other.startTimestamp_;
    this.endTimestamp_ = other.endTimestamp_;
    this.boosts_ = other.boosts_.Clone();
    this.isNewRefreshChecked_ = other.isNewRefreshChecked_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SystemBoostInfoResponse Clone() => new SystemBoostInfoResponse(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsOpening
  {
    get => this.isOpening_;
    set => this.isOpening_ = value;
  }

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
  public RepeatedField<BoostType> Boosts => this.boosts_;

  [DebuggerNonUserCode]
  public bool IsNewRefreshChecked
  {
    get => this.isNewRefreshChecked_;
    set => this.isNewRefreshChecked_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SystemBoostInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(SystemBoostInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.IsOpening == other.IsOpening && this.StartTimestamp == other.StartTimestamp && this.EndTimestamp == other.EndTimestamp && this.boosts_.Equals(other.boosts_) && this.IsNewRefreshChecked == other.IsNewRefreshChecked && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.EventID != 0)
      num1 ^= this.EventID.GetHashCode();
    bool flag;
    if (this.IsOpening)
    {
      int num2 = num1;
      flag = this.IsOpening;
      int hashCode = flag.GetHashCode();
      num1 = num2 ^ hashCode;
    }
    long num3;
    if (this.StartTimestamp != 0L)
    {
      int num4 = num1;
      num3 = this.StartTimestamp;
      int hashCode = num3.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.EndTimestamp != 0L)
    {
      int num5 = num1;
      num3 = this.EndTimestamp;
      int hashCode = num3.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.boosts_.GetHashCode();
    if (this.IsNewRefreshChecked)
    {
      int num6 = hashCode1;
      flag = this.IsNewRefreshChecked;
      int hashCode2 = flag.GetHashCode();
      hashCode1 = num6 ^ hashCode2;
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
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    if (this.IsOpening)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.IsOpening);
    }
    if (this.StartTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.StartTimestamp);
    }
    if (this.EndTimestamp != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.EndTimestamp);
    }
    this.boosts_.WriteTo(output, SystemBoostInfoResponse._repeated_boosts_codec);
    if (this.IsNewRefreshChecked)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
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
    if (this.EventID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    if (this.IsOpening)
      num += 2;
    if (this.StartTimestamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.StartTimestamp);
    if (this.EndTimestamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.EndTimestamp);
    int size = num + this.boosts_.CalculateSize(SystemBoostInfoResponse._repeated_boosts_codec);
    if (this.IsNewRefreshChecked)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SystemBoostInfoResponse other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
    if (other.StartTimestamp != 0L)
      this.StartTimestamp = other.StartTimestamp;
    if (other.EndTimestamp != 0L)
      this.EndTimestamp = other.EndTimestamp;
    this.boosts_.Add((IEnumerable<BoostType>) other.boosts_);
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
          this.EventID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.IsOpening = input.ReadBool();
          continue;
        case 24:
          this.StartTimestamp = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
          this.EndTimestamp = input.ReadInt64();
          continue;
        case 42:
          this.boosts_.AddEntriesFrom(input, SystemBoostInfoResponse._repeated_boosts_codec);
          continue;
        case 48 /*0x30*/:
          this.IsNewRefreshChecked = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

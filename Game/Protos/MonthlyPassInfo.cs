// Decompiled with JetBrains decompiler
// Type: Protos.MonthlyPassInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MonthlyPassInfo : 
  IMessage<MonthlyPassInfo>,
  IMessage,
  IEquatable<MonthlyPassInfo>,
  IDeepCloneable<MonthlyPassInfo>
{
  private static readonly MessageParser<MonthlyPassInfo> _parser = new MessageParser<MonthlyPassInfo>((Func<MonthlyPassInfo>) (() => new MonthlyPassInfo()));
  private UnknownFieldSet _unknownFields;
  public const int MonthlyPassRemainDaysFieldNumber = 1;
  private int monthlyPassRemainDays_;
  public const int LastCheckTimeFieldNumber = 2;
  private long lastCheckTime_;

  [DebuggerNonUserCode]
  public static MessageParser<MonthlyPassInfo> Parser => MonthlyPassInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MonthlyPassInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public MonthlyPassInfo()
  {
  }

  [DebuggerNonUserCode]
  public MonthlyPassInfo(MonthlyPassInfo other)
    : this()
  {
    this.monthlyPassRemainDays_ = other.monthlyPassRemainDays_;
    this.lastCheckTime_ = other.lastCheckTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MonthlyPassInfo Clone() => new MonthlyPassInfo(this);

  [DebuggerNonUserCode]
  public int MonthlyPassRemainDays
  {
    get => this.monthlyPassRemainDays_;
    set => this.monthlyPassRemainDays_ = value;
  }

  [DebuggerNonUserCode]
  public long LastCheckTime
  {
    get => this.lastCheckTime_;
    set => this.lastCheckTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MonthlyPassInfo);

  [DebuggerNonUserCode]
  public bool Equals(MonthlyPassInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MonthlyPassRemainDays == other.MonthlyPassRemainDays && this.LastCheckTime == other.LastCheckTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.MonthlyPassRemainDays != 0)
      hashCode ^= this.MonthlyPassRemainDays.GetHashCode();
    if (this.LastCheckTime != 0L)
      hashCode ^= this.LastCheckTime.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.MonthlyPassRemainDays != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.MonthlyPassRemainDays);
    }
    if (this.LastCheckTime != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.LastCheckTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MonthlyPassRemainDays != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MonthlyPassRemainDays);
    if (this.LastCheckTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.LastCheckTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MonthlyPassInfo other)
  {
    if (other == null)
      return;
    if (other.MonthlyPassRemainDays != 0)
      this.MonthlyPassRemainDays = other.MonthlyPassRemainDays;
    if (other.LastCheckTime != 0L)
      this.LastCheckTime = other.LastCheckTime;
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
          this.MonthlyPassRemainDays = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.LastCheckTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

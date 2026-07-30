// Decompiled with JetBrains decompiler
// Type: Protos.MonthPassInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MonthPassInfo : 
  IMessage<MonthPassInfo>,
  IMessage,
  IEquatable<MonthPassInfo>,
  IDeepCloneable<MonthPassInfo>
{
  private static readonly MessageParser<MonthPassInfo> _parser = new MessageParser<MonthPassInfo>((Func<MonthPassInfo>) (() => new MonthPassInfo()));
  private UnknownFieldSet _unknownFields;
  public const int MonthPassItemIDFieldNumber = 1;
  private int monthPassItemID_;
  public const int ExpireTimestampFieldNumber = 2;
  private long expireTimestamp_;
  public const int CheckedTimestampFieldNumber = 3;
  private long checkedTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<MonthPassInfo> Parser => MonthPassInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MonthPassInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public MonthPassInfo()
  {
  }

  [DebuggerNonUserCode]
  public MonthPassInfo(MonthPassInfo other)
    : this()
  {
    this.monthPassItemID_ = other.monthPassItemID_;
    this.expireTimestamp_ = other.expireTimestamp_;
    this.checkedTimestamp_ = other.checkedTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MonthPassInfo Clone() => new MonthPassInfo(this);

  [DebuggerNonUserCode]
  public int MonthPassItemID
  {
    get => this.monthPassItemID_;
    set => this.monthPassItemID_ = value;
  }

  [DebuggerNonUserCode]
  public long ExpireTimestamp
  {
    get => this.expireTimestamp_;
    set => this.expireTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public long CheckedTimestamp
  {
    get => this.checkedTimestamp_;
    set => this.checkedTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MonthPassInfo);

  [DebuggerNonUserCode]
  public bool Equals(MonthPassInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MonthPassItemID == other.MonthPassItemID && this.ExpireTimestamp == other.ExpireTimestamp && this.CheckedTimestamp == other.CheckedTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.MonthPassItemID != 0)
      hashCode1 ^= this.MonthPassItemID.GetHashCode();
    long num1;
    if (this.ExpireTimestamp != 0L)
    {
      int num2 = hashCode1;
      num1 = this.ExpireTimestamp;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.CheckedTimestamp != 0L)
    {
      int num3 = hashCode1;
      num1 = this.CheckedTimestamp;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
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
    if (this.MonthPassItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.MonthPassItemID);
    }
    if (this.ExpireTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.ExpireTimestamp);
    }
    if (this.CheckedTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.CheckedTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MonthPassItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MonthPassItemID);
    if (this.ExpireTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ExpireTimestamp);
    if (this.CheckedTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.CheckedTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MonthPassInfo other)
  {
    if (other == null)
      return;
    if (other.MonthPassItemID != 0)
      this.MonthPassItemID = other.MonthPassItemID;
    if (other.ExpireTimestamp != 0L)
      this.ExpireTimestamp = other.ExpireTimestamp;
    if (other.CheckedTimestamp != 0L)
      this.CheckedTimestamp = other.CheckedTimestamp;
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
          this.MonthPassItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ExpireTimestamp = input.ReadInt64();
          continue;
        case 24:
          this.CheckedTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

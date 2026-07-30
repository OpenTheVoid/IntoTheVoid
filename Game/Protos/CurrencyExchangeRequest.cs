// Decompiled with JetBrains decompiler
// Type: Protos.CurrencyExchangeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CurrencyExchangeRequest : 
  IMessage<CurrencyExchangeRequest>,
  IMessage,
  IEquatable<CurrencyExchangeRequest>,
  IDeepCloneable<CurrencyExchangeRequest>
{
  private static readonly MessageParser<CurrencyExchangeRequest> _parser = new MessageParser<CurrencyExchangeRequest>((Func<CurrencyExchangeRequest>) (() => new CurrencyExchangeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TransIDFieldNumber = 1;
  private int transID_;
  public const int AmountFieldNumber = 2;
  private int amount_;
  public const int MileInfoFieldNumber = 3;
  private SingleMilestoneInfo mileInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<CurrencyExchangeRequest> Parser => CurrencyExchangeRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[207];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CurrencyExchangeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CurrencyExchangeRequest()
  {
  }

  [DebuggerNonUserCode]
  public CurrencyExchangeRequest(CurrencyExchangeRequest other)
    : this()
  {
    this.transID_ = other.transID_;
    this.amount_ = other.amount_;
    this.mileInfo_ = other.mileInfo_ != null ? other.mileInfo_.Clone() : (SingleMilestoneInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CurrencyExchangeRequest Clone() => new CurrencyExchangeRequest(this);

  [DebuggerNonUserCode]
  public int TransID
  {
    get => this.transID_;
    set => this.transID_ = value;
  }

  [DebuggerNonUserCode]
  public int Amount
  {
    get => this.amount_;
    set => this.amount_ = value;
  }

  [DebuggerNonUserCode]
  public SingleMilestoneInfo MileInfo
  {
    get => this.mileInfo_;
    set => this.mileInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CurrencyExchangeRequest);

  [DebuggerNonUserCode]
  public bool Equals(CurrencyExchangeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TransID == other.TransID && this.Amount == other.Amount && object.Equals((object) this.MileInfo, (object) other.MileInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.TransID != 0)
    {
      int num2 = hashCode1;
      num1 = this.TransID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Amount != 0)
    {
      int num3 = hashCode1;
      num1 = this.Amount;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.mileInfo_ != null)
      hashCode1 ^= this.MileInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TransID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.TransID);
    }
    if (this.Amount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Amount);
    }
    if (this.mileInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.MileInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TransID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TransID);
    if (this.Amount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Amount);
    if (this.mileInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.MileInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CurrencyExchangeRequest other)
  {
    if (other == null)
      return;
    if (other.TransID != 0)
      this.TransID = other.TransID;
    if (other.Amount != 0)
      this.Amount = other.Amount;
    if (other.mileInfo_ != null)
    {
      if (this.mileInfo_ == null)
        this.MileInfo = new SingleMilestoneInfo();
      this.MileInfo.MergeFrom(other.MileInfo);
    }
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
          this.TransID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Amount = input.ReadInt32();
          continue;
        case 26:
          if (this.mileInfo_ == null)
            this.MileInfo = new SingleMilestoneInfo();
          input.ReadMessage((IMessage) this.MileInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

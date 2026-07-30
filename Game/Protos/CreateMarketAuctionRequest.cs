// Decompiled with JetBrains decompiler
// Type: Protos.CreateMarketAuctionRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CreateMarketAuctionRequest : 
  IMessage<CreateMarketAuctionRequest>,
  IMessage,
  IEquatable<CreateMarketAuctionRequest>,
  IDeepCloneable<CreateMarketAuctionRequest>
{
  private static readonly MessageParser<CreateMarketAuctionRequest> _parser = new MessageParser<CreateMarketAuctionRequest>((Func<CreateMarketAuctionRequest>) (() => new CreateMarketAuctionRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDFieldNumber = 1;
  private int itemID_;
  public const int SeqIDFieldNumber = 2;
  private int seqID_;
  public const int StartingPriceFieldNumber = 3;
  private int startingPrice_;
  public const int BuyoutPriceFieldNumber = 4;
  private int buyoutPrice_;

  [DebuggerNonUserCode]
  public static MessageParser<CreateMarketAuctionRequest> Parser
  {
    get => CreateMarketAuctionRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[20];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CreateMarketAuctionRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CreateMarketAuctionRequest()
  {
  }

  [DebuggerNonUserCode]
  public CreateMarketAuctionRequest(CreateMarketAuctionRequest other)
    : this()
  {
    this.itemID_ = other.itemID_;
    this.seqID_ = other.seqID_;
    this.startingPrice_ = other.startingPrice_;
    this.buyoutPrice_ = other.buyoutPrice_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CreateMarketAuctionRequest Clone() => new CreateMarketAuctionRequest(this);

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int StartingPrice
  {
    get => this.startingPrice_;
    set => this.startingPrice_ = value;
  }

  [DebuggerNonUserCode]
  public int BuyoutPrice
  {
    get => this.buyoutPrice_;
    set => this.buyoutPrice_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CreateMarketAuctionRequest);

  [DebuggerNonUserCode]
  public bool Equals(CreateMarketAuctionRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemID == other.ItemID && this.SeqID == other.SeqID && this.StartingPrice == other.StartingPrice && this.BuyoutPrice == other.BuyoutPrice && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ItemID != 0)
    {
      int num2 = hashCode1;
      num1 = this.ItemID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.SeqID != 0)
    {
      int num3 = hashCode1;
      num1 = this.SeqID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.StartingPrice != 0)
    {
      int num4 = hashCode1;
      num1 = this.StartingPrice;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.BuyoutPrice != 0)
    {
      int num5 = hashCode1;
      num1 = this.BuyoutPrice;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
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
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemID);
    }
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SeqID);
    }
    if (this.StartingPrice != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.StartingPrice);
    }
    if (this.BuyoutPrice != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.BuyoutPrice);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.StartingPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StartingPrice);
    if (this.BuyoutPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BuyoutPrice);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CreateMarketAuctionRequest other)
  {
    if (other == null)
      return;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.StartingPrice != 0)
      this.StartingPrice = other.StartingPrice;
    if (other.BuyoutPrice != 0)
      this.BuyoutPrice = other.BuyoutPrice;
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
          this.ItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SeqID = input.ReadInt32();
          continue;
        case 24:
          this.StartingPrice = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.BuyoutPrice = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

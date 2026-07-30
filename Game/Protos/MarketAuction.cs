// Decompiled with JetBrains decompiler
// Type: Protos.MarketAuction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MarketAuction : 
  IMessage<MarketAuction>,
  IMessage,
  IEquatable<MarketAuction>,
  IDeepCloneable<MarketAuction>
{
  private static readonly MessageParser<MarketAuction> _parser = new MessageParser<MarketAuction>((Func<MarketAuction>) (() => new MarketAuction()));
  private UnknownFieldSet _unknownFields;
  public const int IDFieldNumber = 1;
  private long iD_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int StartingPriceFieldNumber = 3;
  private int startingPrice_;
  public const int BuyoutPriceFieldNumber = 4;
  private int buyoutPrice_;
  public const int TopPriceFieldNumber = 5;
  private int topPrice_;
  public const int ShownAtFieldNumber = 6;
  private long shownAt_;
  public const int ModPackItemFieldNumber = 7;
  private ModPackItem modPackItem_;
  public const int FinishedAtFieldNumber = 8;
  private long finishedAt_;
  public const int BidPriceFieldNumber = 9;
  private int bidPrice_;
  public const int PetSliceItemFieldNumber = 10;
  private PetSliceItem petSliceItem_;

  [DebuggerNonUserCode]
  public static MessageParser<MarketAuction> Parser => MarketAuction._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[19];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketAuction.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketAuction()
  {
  }

  [DebuggerNonUserCode]
  public MarketAuction(MarketAuction other)
    : this()
  {
    this.iD_ = other.iD_;
    this.itemID_ = other.itemID_;
    this.startingPrice_ = other.startingPrice_;
    this.buyoutPrice_ = other.buyoutPrice_;
    this.topPrice_ = other.topPrice_;
    this.shownAt_ = other.shownAt_;
    this.modPackItem_ = other.modPackItem_ != null ? other.modPackItem_.Clone() : (ModPackItem) null;
    this.finishedAt_ = other.finishedAt_;
    this.bidPrice_ = other.bidPrice_;
    this.petSliceItem_ = other.petSliceItem_ != null ? other.petSliceItem_.Clone() : (PetSliceItem) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketAuction Clone() => new MarketAuction(this);

  [DebuggerNonUserCode]
  public long ID
  {
    get => this.iD_;
    set => this.iD_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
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
  public int TopPrice
  {
    get => this.topPrice_;
    set => this.topPrice_ = value;
  }

  [DebuggerNonUserCode]
  public long ShownAt
  {
    get => this.shownAt_;
    set => this.shownAt_ = value;
  }

  [DebuggerNonUserCode]
  public ModPackItem ModPackItem
  {
    get => this.modPackItem_;
    set => this.modPackItem_ = value;
  }

  [DebuggerNonUserCode]
  public long FinishedAt
  {
    get => this.finishedAt_;
    set => this.finishedAt_ = value;
  }

  [DebuggerNonUserCode]
  public int BidPrice
  {
    get => this.bidPrice_;
    set => this.bidPrice_ = value;
  }

  [DebuggerNonUserCode]
  public PetSliceItem PetSliceItem
  {
    get => this.petSliceItem_;
    set => this.petSliceItem_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketAuction);

  [DebuggerNonUserCode]
  public bool Equals(MarketAuction other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ID == other.ID && this.ItemID == other.ItemID && this.StartingPrice == other.StartingPrice && this.BuyoutPrice == other.BuyoutPrice && this.TopPrice == other.TopPrice && this.ShownAt == other.ShownAt && object.Equals((object) this.ModPackItem, (object) other.ModPackItem) && this.FinishedAt == other.FinishedAt && this.BidPrice == other.BidPrice && object.Equals((object) this.PetSliceItem, (object) other.PetSliceItem) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    long num1;
    if (this.ID != 0L)
    {
      int num2 = hashCode1;
      num1 = this.ID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    int num3;
    if (this.ItemID != 0)
    {
      int num4 = hashCode1;
      num3 = this.ItemID;
      int hashCode3 = num3.GetHashCode();
      hashCode1 = num4 ^ hashCode3;
    }
    if (this.StartingPrice != 0)
    {
      int num5 = hashCode1;
      num3 = this.StartingPrice;
      int hashCode4 = num3.GetHashCode();
      hashCode1 = num5 ^ hashCode4;
    }
    if (this.BuyoutPrice != 0)
    {
      int num6 = hashCode1;
      num3 = this.BuyoutPrice;
      int hashCode5 = num3.GetHashCode();
      hashCode1 = num6 ^ hashCode5;
    }
    if (this.TopPrice != 0)
    {
      int num7 = hashCode1;
      num3 = this.TopPrice;
      int hashCode6 = num3.GetHashCode();
      hashCode1 = num7 ^ hashCode6;
    }
    if (this.ShownAt != 0L)
    {
      int num8 = hashCode1;
      num1 = this.ShownAt;
      int hashCode7 = num1.GetHashCode();
      hashCode1 = num8 ^ hashCode7;
    }
    if (this.modPackItem_ != null)
      hashCode1 ^= this.ModPackItem.GetHashCode();
    if (this.FinishedAt != 0L)
    {
      int num9 = hashCode1;
      num1 = this.FinishedAt;
      int hashCode8 = num1.GetHashCode();
      hashCode1 = num9 ^ hashCode8;
    }
    if (this.BidPrice != 0)
    {
      int num10 = hashCode1;
      num3 = this.BidPrice;
      int hashCode9 = num3.GetHashCode();
      hashCode1 = num10 ^ hashCode9;
    }
    if (this.petSliceItem_ != null)
      hashCode1 ^= this.PetSliceItem.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ID != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.ID);
    }
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemID);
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
    if (this.TopPrice != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.TopPrice);
    }
    if (this.ShownAt != 0L)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt64(this.ShownAt);
    }
    if (this.modPackItem_ != null)
    {
      output.WriteRawTag((byte) 58);
      output.WriteMessage((IMessage) this.ModPackItem);
    }
    if (this.FinishedAt != 0L)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt64(this.FinishedAt);
    }
    if (this.BidPrice != 0)
    {
      output.WriteRawTag((byte) 72);
      output.WriteInt32(this.BidPrice);
    }
    if (this.petSliceItem_ != null)
    {
      output.WriteRawTag((byte) 82);
      output.WriteMessage((IMessage) this.PetSliceItem);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ID);
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.StartingPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StartingPrice);
    if (this.BuyoutPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BuyoutPrice);
    if (this.TopPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TopPrice);
    if (this.ShownAt != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ShownAt);
    if (this.modPackItem_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ModPackItem);
    if (this.FinishedAt != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.FinishedAt);
    if (this.BidPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BidPrice);
    if (this.petSliceItem_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PetSliceItem);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketAuction other)
  {
    if (other == null)
      return;
    if (other.ID != 0L)
      this.ID = other.ID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.StartingPrice != 0)
      this.StartingPrice = other.StartingPrice;
    if (other.BuyoutPrice != 0)
      this.BuyoutPrice = other.BuyoutPrice;
    if (other.TopPrice != 0)
      this.TopPrice = other.TopPrice;
    if (other.ShownAt != 0L)
      this.ShownAt = other.ShownAt;
    if (other.modPackItem_ != null)
    {
      if (this.modPackItem_ == null)
        this.ModPackItem = new ModPackItem();
      this.ModPackItem.MergeFrom(other.ModPackItem);
    }
    if (other.FinishedAt != 0L)
      this.FinishedAt = other.FinishedAt;
    if (other.BidPrice != 0)
      this.BidPrice = other.BidPrice;
    if (other.petSliceItem_ != null)
    {
      if (this.petSliceItem_ == null)
        this.PetSliceItem = new PetSliceItem();
      this.PetSliceItem.MergeFrom(other.PetSliceItem);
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
          this.ID = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.ItemID = input.ReadInt32();
          continue;
        case 24:
          this.StartingPrice = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.BuyoutPrice = input.ReadInt32();
          continue;
        case 40:
          this.TopPrice = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.ShownAt = input.ReadInt64();
          continue;
        case 58:
          if (this.modPackItem_ == null)
            this.ModPackItem = new ModPackItem();
          input.ReadMessage((IMessage) this.ModPackItem);
          continue;
        case 64 /*0x40*/:
          this.FinishedAt = input.ReadInt64();
          continue;
        case 72:
          this.BidPrice = input.ReadInt32();
          continue;
        case 82:
          if (this.petSliceItem_ == null)
            this.PetSliceItem = new PetSliceItem();
          input.ReadMessage((IMessage) this.PetSliceItem);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

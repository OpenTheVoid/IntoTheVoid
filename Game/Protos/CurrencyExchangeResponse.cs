// Decompiled with JetBrains decompiler
// Type: Protos.CurrencyExchangeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CurrencyExchangeResponse : 
  IMessage<CurrencyExchangeResponse>,
  IMessage,
  IEquatable<CurrencyExchangeResponse>,
  IDeepCloneable<CurrencyExchangeResponse>
{
  private static readonly MessageParser<CurrencyExchangeResponse> _parser = new MessageParser<CurrencyExchangeResponse>((Func<CurrencyExchangeResponse>) (() => new CurrencyExchangeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemsFieldNumber = 1;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int MileInfoFieldNumber = 3;
  private SingleMilestoneInfo mileInfo_;
  public const int EventIDFieldNumber = 4;
  private int eventID_;

  [DebuggerNonUserCode]
  public static MessageParser<CurrencyExchangeResponse> Parser => CurrencyExchangeResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameReflection.Descriptor.MessageTypes[208 /*0xD0*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CurrencyExchangeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CurrencyExchangeResponse()
  {
  }

  [DebuggerNonUserCode]
  public CurrencyExchangeResponse(CurrencyExchangeResponse other)
    : this()
  {
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.mileInfo_ = other.mileInfo_ != null ? other.mileInfo_.Clone() : (SingleMilestoneInfo) null;
    this.eventID_ = other.eventID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CurrencyExchangeResponse Clone() => new CurrencyExchangeResponse(this);

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public SingleMilestoneInfo MileInfo
  {
    get => this.mileInfo_;
    set => this.mileInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CurrencyExchangeResponse);

  [DebuggerNonUserCode]
  public bool Equals(CurrencyExchangeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this.MileInfo, (object) other.MileInfo) && this.EventID == other.EventID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.items_ != null)
      hashCode ^= this.Items.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.mileInfo_ != null)
      hashCode ^= this.MileInfo.GetHashCode();
    if (this.EventID != 0)
      hashCode ^= this.EventID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.mileInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.MileInfo);
    }
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.EventID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.items_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.mileInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.MileInfo);
    if (this.EventID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CurrencyExchangeResponse other)
  {
    if (other == null)
      return;
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.mileInfo_ != null)
    {
      if (this.mileInfo_ == null)
        this.MileInfo = new SingleMilestoneInfo();
      this.MileInfo.MergeFrom(other.MileInfo);
    }
    if (other.EventID != 0)
      this.EventID = other.EventID;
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
        case 10:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 26:
          if (this.mileInfo_ == null)
            this.MileInfo = new SingleMilestoneInfo();
          input.ReadMessage((IMessage) this.MileInfo);
          continue;
        case 32 /*0x20*/:
          this.EventID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

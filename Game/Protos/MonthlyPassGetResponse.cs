// Decompiled with JetBrains decompiler
// Type: Protos.MonthlyPassGetResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MonthlyPassGetResponse : 
  IMessage<MonthlyPassGetResponse>,
  IMessage,
  IEquatable<MonthlyPassGetResponse>,
  IDeepCloneable<MonthlyPassGetResponse>
{
  private static readonly MessageParser<MonthlyPassGetResponse> _parser = new MessageParser<MonthlyPassGetResponse>((Func<MonthlyPassGetResponse>) (() => new MonthlyPassGetResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MonthlyPassRemainDaysFieldNumber = 1;
  private int monthlyPassRemainDays_;
  public const int LastCheckTimeFieldNumber = 2;
  private long lastCheckTime_;
  public const int ItemsFieldNumber = 3;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<MonthlyPassGetResponse> Parser => MonthlyPassGetResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[28];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MonthlyPassGetResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MonthlyPassGetResponse()
  {
  }

  [DebuggerNonUserCode]
  public MonthlyPassGetResponse(MonthlyPassGetResponse other)
    : this()
  {
    this.monthlyPassRemainDays_ = other.monthlyPassRemainDays_;
    this.lastCheckTime_ = other.lastCheckTime_;
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MonthlyPassGetResponse Clone() => new MonthlyPassGetResponse(this);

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
  public override bool Equals(object other) => this.Equals(other as MonthlyPassGetResponse);

  [DebuggerNonUserCode]
  public bool Equals(MonthlyPassGetResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MonthlyPassRemainDays == other.MonthlyPassRemainDays && this.LastCheckTime == other.LastCheckTime && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.MonthlyPassRemainDays != 0)
      hashCode ^= this.MonthlyPassRemainDays.GetHashCode();
    if (this.LastCheckTime != 0L)
      hashCode ^= this.LastCheckTime.GetHashCode();
    if (this.items_ != null)
      hashCode ^= this.Items.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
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
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.UpdateInfo);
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
    if (this.items_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MonthlyPassGetResponse other)
  {
    if (other == null)
      return;
    if (other.MonthlyPassRemainDays != 0)
      this.MonthlyPassRemainDays = other.MonthlyPassRemainDays;
    if (other.LastCheckTime != 0L)
      this.LastCheckTime = other.LastCheckTime;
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
        case 26:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 34:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

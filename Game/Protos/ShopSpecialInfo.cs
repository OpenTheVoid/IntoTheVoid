// Decompiled with JetBrains decompiler
// Type: Protos.ShopSpecialInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ShopSpecialInfo : 
  IMessage<ShopSpecialInfo>,
  IMessage,
  IEquatable<ShopSpecialInfo>,
  IDeepCloneable<ShopSpecialInfo>
{
  private static readonly MessageParser<ShopSpecialInfo> _parser = new MessageParser<ShopSpecialInfo>((Func<ShopSpecialInfo>) (() => new ShopSpecialInfo()));
  private UnknownFieldSet _unknownFields;
  public const int RechargeInfoFieldNumber = 1;
  private PlayerRechargeInfo rechargeInfo_;
  public const int MonthlyPassInfoFieldNumber = 2;
  private MonthlyPassInfo monthlyPassInfo_;
  public const int GrowthRebateInfoFieldNumber = 3;
  private GrowthRebateInfo growthRebateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ShopSpecialInfo> Parser => ShopSpecialInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShopSpecialInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShopSpecialInfo()
  {
  }

  [DebuggerNonUserCode]
  public ShopSpecialInfo(ShopSpecialInfo other)
    : this()
  {
    this.rechargeInfo_ = other.rechargeInfo_ != null ? other.rechargeInfo_.Clone() : (PlayerRechargeInfo) null;
    this.monthlyPassInfo_ = other.monthlyPassInfo_ != null ? other.monthlyPassInfo_.Clone() : (MonthlyPassInfo) null;
    this.growthRebateInfo_ = other.growthRebateInfo_ != null ? other.growthRebateInfo_.Clone() : (GrowthRebateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShopSpecialInfo Clone() => new ShopSpecialInfo(this);

  [DebuggerNonUserCode]
  public PlayerRechargeInfo RechargeInfo
  {
    get => this.rechargeInfo_;
    set => this.rechargeInfo_ = value;
  }

  [DebuggerNonUserCode]
  public MonthlyPassInfo MonthlyPassInfo
  {
    get => this.monthlyPassInfo_;
    set => this.monthlyPassInfo_ = value;
  }

  [DebuggerNonUserCode]
  public GrowthRebateInfo GrowthRebateInfo
  {
    get => this.growthRebateInfo_;
    set => this.growthRebateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShopSpecialInfo);

  [DebuggerNonUserCode]
  public bool Equals(ShopSpecialInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.RechargeInfo, (object) other.RechargeInfo) && object.Equals((object) this.MonthlyPassInfo, (object) other.MonthlyPassInfo) && object.Equals((object) this.GrowthRebateInfo, (object) other.GrowthRebateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.rechargeInfo_ != null)
      hashCode ^= this.RechargeInfo.GetHashCode();
    if (this.monthlyPassInfo_ != null)
      hashCode ^= this.MonthlyPassInfo.GetHashCode();
    if (this.growthRebateInfo_ != null)
      hashCode ^= this.GrowthRebateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.rechargeInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.RechargeInfo);
    }
    if (this.monthlyPassInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.MonthlyPassInfo);
    }
    if (this.growthRebateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.GrowthRebateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.rechargeInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.RechargeInfo);
    if (this.monthlyPassInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.MonthlyPassInfo);
    if (this.growthRebateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.GrowthRebateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ShopSpecialInfo other)
  {
    if (other == null)
      return;
    if (other.rechargeInfo_ != null)
    {
      if (this.rechargeInfo_ == null)
        this.RechargeInfo = new PlayerRechargeInfo();
      this.RechargeInfo.MergeFrom(other.RechargeInfo);
    }
    if (other.monthlyPassInfo_ != null)
    {
      if (this.monthlyPassInfo_ == null)
        this.MonthlyPassInfo = new MonthlyPassInfo();
      this.MonthlyPassInfo.MergeFrom(other.MonthlyPassInfo);
    }
    if (other.growthRebateInfo_ != null)
    {
      if (this.growthRebateInfo_ == null)
        this.GrowthRebateInfo = new GrowthRebateInfo();
      this.GrowthRebateInfo.MergeFrom(other.GrowthRebateInfo);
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
        case 10:
          if (this.rechargeInfo_ == null)
            this.RechargeInfo = new PlayerRechargeInfo();
          input.ReadMessage((IMessage) this.RechargeInfo);
          continue;
        case 18:
          if (this.monthlyPassInfo_ == null)
            this.MonthlyPassInfo = new MonthlyPassInfo();
          input.ReadMessage((IMessage) this.MonthlyPassInfo);
          continue;
        case 26:
          if (this.growthRebateInfo_ == null)
            this.GrowthRebateInfo = new GrowthRebateInfo();
          input.ReadMessage((IMessage) this.GrowthRebateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

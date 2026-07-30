// Decompiled with JetBrains decompiler
// Type: Protos.ProductionDeviceUpgradeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProductionDeviceUpgradeResponse : 
  IMessage<ProductionDeviceUpgradeResponse>,
  IMessage,
  IEquatable<ProductionDeviceUpgradeResponse>,
  IDeepCloneable<ProductionDeviceUpgradeResponse>
{
  private static readonly MessageParser<ProductionDeviceUpgradeResponse> _parser = new MessageParser<ProductionDeviceUpgradeResponse>((Func<ProductionDeviceUpgradeResponse>) (() => new ProductionDeviceUpgradeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpgradeTypeFieldNumber = 2;
  private int upgradeType_;
  public const int InfoFieldNumber = 3;
  private ProductionDevice info_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductionDeviceUpgradeResponse> Parser
  {
    get => ProductionDeviceUpgradeResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProductionReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductionDeviceUpgradeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductionDeviceUpgradeResponse()
  {
  }

  [DebuggerNonUserCode]
  public ProductionDeviceUpgradeResponse(ProductionDeviceUpgradeResponse other)
    : this()
  {
    this.upgradeType_ = other.upgradeType_;
    this.info_ = other.info_ != null ? other.info_.Clone() : (ProductionDevice) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductionDeviceUpgradeResponse Clone() => new ProductionDeviceUpgradeResponse(this);

  [DebuggerNonUserCode]
  public int UpgradeType
  {
    get => this.upgradeType_;
    set => this.upgradeType_ = value;
  }

  [DebuggerNonUserCode]
  public ProductionDevice Info
  {
    get => this.info_;
    set => this.info_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as ProductionDeviceUpgradeResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(ProductionDeviceUpgradeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.UpgradeType == other.UpgradeType && object.Equals((object) this.Info, (object) other.Info) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UpgradeType != 0)
      hashCode ^= this.UpgradeType.GetHashCode();
    if (this.info_ != null)
      hashCode ^= this.Info.GetHashCode();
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
    if (this.UpgradeType != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.UpgradeType);
    }
    if (this.info_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Info);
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
    if (this.UpgradeType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.UpgradeType);
    if (this.info_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Info);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductionDeviceUpgradeResponse other)
  {
    if (other == null)
      return;
    if (other.UpgradeType != 0)
      this.UpgradeType = other.UpgradeType;
    if (other.info_ != null)
    {
      if (this.info_ == null)
        this.Info = new ProductionDevice();
      this.Info.MergeFrom(other.Info);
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
        case 16 /*0x10*/:
          this.UpgradeType = input.ReadInt32();
          continue;
        case 26:
          if (this.info_ == null)
            this.Info = new ProductionDevice();
          input.ReadMessage((IMessage) this.Info);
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

// Decompiled with JetBrains decompiler
// Type: Protos.ProductionDeviceUpgradeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProductionDeviceUpgradeRequest : 
  IMessage<ProductionDeviceUpgradeRequest>,
  IMessage,
  IEquatable<ProductionDeviceUpgradeRequest>,
  IDeepCloneable<ProductionDeviceUpgradeRequest>
{
  private static readonly MessageParser<ProductionDeviceUpgradeRequest> _parser = new MessageParser<ProductionDeviceUpgradeRequest>((Func<ProductionDeviceUpgradeRequest>) (() => new ProductionDeviceUpgradeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private long id_;
  public const int UpgradeTypeFieldNumber = 2;
  private int upgradeType_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductionDeviceUpgradeRequest> Parser
  {
    get => ProductionDeviceUpgradeRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProductionReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductionDeviceUpgradeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductionDeviceUpgradeRequest()
  {
  }

  [DebuggerNonUserCode]
  public ProductionDeviceUpgradeRequest(ProductionDeviceUpgradeRequest other)
    : this()
  {
    this.id_ = other.id_;
    this.upgradeType_ = other.upgradeType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductionDeviceUpgradeRequest Clone() => new ProductionDeviceUpgradeRequest(this);

  [DebuggerNonUserCode]
  public long Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public int UpgradeType
  {
    get => this.upgradeType_;
    set => this.upgradeType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProductionDeviceUpgradeRequest);

  [DebuggerNonUserCode]
  public bool Equals(ProductionDeviceUpgradeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.UpgradeType == other.UpgradeType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Id != 0L)
      hashCode ^= this.Id.GetHashCode();
    if (this.UpgradeType != 0)
      hashCode ^= this.UpgradeType.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Id != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.Id);
    }
    if (this.UpgradeType != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.UpgradeType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Id != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Id);
    if (this.UpgradeType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.UpgradeType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductionDeviceUpgradeRequest other)
  {
    if (other == null)
      return;
    if (other.Id != 0L)
      this.Id = other.Id;
    if (other.UpgradeType != 0)
      this.UpgradeType = other.UpgradeType;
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
          this.Id = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.UpgradeType = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

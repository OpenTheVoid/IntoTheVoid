// Decompiled with JetBrains decompiler
// Type: Protos.ProductionItemChangeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProductionItemChangeResponse : 
  IMessage<ProductionItemChangeResponse>,
  IMessage,
  IEquatable<ProductionItemChangeResponse>,
  IDeepCloneable<ProductionItemChangeResponse>
{
  private static readonly MessageParser<ProductionItemChangeResponse> _parser = new MessageParser<ProductionItemChangeResponse>((Func<ProductionItemChangeResponse>) (() => new ProductionItemChangeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int DeviceInfoFieldNumber = 1;
  private ProductionDevice deviceInfo_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductionItemChangeResponse> Parser
  {
    get => ProductionItemChangeResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProductionReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductionItemChangeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductionItemChangeResponse()
  {
  }

  [DebuggerNonUserCode]
  public ProductionItemChangeResponse(ProductionItemChangeResponse other)
    : this()
  {
    this.deviceInfo_ = other.deviceInfo_ != null ? other.deviceInfo_.Clone() : (ProductionDevice) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductionItemChangeResponse Clone() => new ProductionItemChangeResponse(this);

  [DebuggerNonUserCode]
  public ProductionDevice DeviceInfo
  {
    get => this.deviceInfo_;
    set => this.deviceInfo_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProductionItemChangeResponse);

  [DebuggerNonUserCode]
  public bool Equals(ProductionItemChangeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.DeviceInfo, (object) other.DeviceInfo) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.deviceInfo_ != null)
      hashCode ^= this.DeviceInfo.GetHashCode();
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
    if (this.deviceInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.DeviceInfo);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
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
    if (this.deviceInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.DeviceInfo);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductionItemChangeResponse other)
  {
    if (other == null)
      return;
    if (other.deviceInfo_ != null)
    {
      if (this.deviceInfo_ == null)
        this.DeviceInfo = new ProductionDevice();
      this.DeviceInfo.MergeFrom(other.DeviceInfo);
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
        case 10:
          if (this.deviceInfo_ == null)
            this.DeviceInfo = new ProductionDevice();
          input.ReadMessage((IMessage) this.DeviceInfo);
          continue;
        case 18:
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

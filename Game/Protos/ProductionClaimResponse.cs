// Decompiled with JetBrains decompiler
// Type: Protos.ProductionClaimResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProductionClaimResponse : 
  IMessage<ProductionClaimResponse>,
  IMessage,
  IEquatable<ProductionClaimResponse>,
  IDeepCloneable<ProductionClaimResponse>
{
  private static readonly MessageParser<ProductionClaimResponse> _parser = new MessageParser<ProductionClaimResponse>((Func<ProductionClaimResponse>) (() => new ProductionClaimResponse()));
  private UnknownFieldSet _unknownFields;
  public const int DeviceInfoListFieldNumber = 1;
  private static readonly FieldCodec<ProductionDevice> _repeated_deviceInfoList_codec = FieldCodec.ForMessage<ProductionDevice>(10U, ProductionDevice.Parser);
  private readonly RepeatedField<ProductionDevice> deviceInfoList_ = new RepeatedField<ProductionDevice>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductionClaimResponse> Parser => ProductionClaimResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProductionReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductionClaimResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductionClaimResponse()
  {
  }

  [DebuggerNonUserCode]
  public ProductionClaimResponse(ProductionClaimResponse other)
    : this()
  {
    this.deviceInfoList_ = other.deviceInfoList_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductionClaimResponse Clone() => new ProductionClaimResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ProductionDevice> DeviceInfoList => this.deviceInfoList_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProductionClaimResponse);

  [DebuggerNonUserCode]
  public bool Equals(ProductionClaimResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.deviceInfoList_.Equals(other.deviceInfoList_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.deviceInfoList_.GetHashCode();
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
    this.deviceInfoList_.WriteTo(output, ProductionClaimResponse._repeated_deviceInfoList_codec);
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
    int size = 0 + this.deviceInfoList_.CalculateSize(ProductionClaimResponse._repeated_deviceInfoList_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductionClaimResponse other)
  {
    if (other == null)
      return;
    this.deviceInfoList_.Add((IEnumerable<ProductionDevice>) other.deviceInfoList_);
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
          this.deviceInfoList_.AddEntriesFrom(input, ProductionClaimResponse._repeated_deviceInfoList_codec);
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

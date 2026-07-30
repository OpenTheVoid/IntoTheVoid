// Decompiled with JetBrains decompiler
// Type: Protos.ProductionInfoMsgPush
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

public sealed class ProductionInfoMsgPush : 
  IMessage<ProductionInfoMsgPush>,
  IMessage,
  IEquatable<ProductionInfoMsgPush>,
  IDeepCloneable<ProductionInfoMsgPush>
{
  private static readonly MessageParser<ProductionInfoMsgPush> _parser = new MessageParser<ProductionInfoMsgPush>((Func<ProductionInfoMsgPush>) (() => new ProductionInfoMsgPush()));
  private UnknownFieldSet _unknownFields;
  public const int LevelFieldNumber = 1;
  private int level_;
  public const int UpdateDeviceListFieldNumber = 2;
  private static readonly FieldCodec<ProductionDevice> _repeated_updateDeviceList_codec = FieldCodec.ForMessage<ProductionDevice>(18U, ProductionDevice.Parser);
  private readonly RepeatedField<ProductionDevice> updateDeviceList_ = new RepeatedField<ProductionDevice>();
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductionInfoMsgPush> Parser => ProductionInfoMsgPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProductionReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductionInfoMsgPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductionInfoMsgPush()
  {
  }

  [DebuggerNonUserCode]
  public ProductionInfoMsgPush(ProductionInfoMsgPush other)
    : this()
  {
    this.level_ = other.level_;
    this.updateDeviceList_ = other.updateDeviceList_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductionInfoMsgPush Clone() => new ProductionInfoMsgPush(this);

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ProductionDevice> UpdateDeviceList => this.updateDeviceList_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProductionInfoMsgPush);

  [DebuggerNonUserCode]
  public bool Equals(ProductionInfoMsgPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Level == other.Level && this.updateDeviceList_.Equals(other.updateDeviceList_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Level != 0)
      num ^= this.Level.GetHashCode();
    int hashCode = num ^ this.updateDeviceList_.GetHashCode();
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
    if (this.Level != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Level);
    }
    this.updateDeviceList_.WriteTo(output, ProductionInfoMsgPush._repeated_updateDeviceList_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Level != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Level);
    int size = num + this.updateDeviceList_.CalculateSize(ProductionInfoMsgPush._repeated_updateDeviceList_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductionInfoMsgPush other)
  {
    if (other == null)
      return;
    if (other.Level != 0)
      this.Level = other.Level;
    this.updateDeviceList_.Add((IEnumerable<ProductionDevice>) other.updateDeviceList_);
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
          this.Level = input.ReadInt32();
          continue;
        case 18:
          this.updateDeviceList_.AddEntriesFrom(input, ProductionInfoMsgPush._repeated_updateDeviceList_codec);
          continue;
        case 26:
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

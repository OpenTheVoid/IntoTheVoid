// Decompiled with JetBrains decompiler
// Type: Protos.GetProductionInfoResponse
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

public sealed class GetProductionInfoResponse : 
  IMessage<GetProductionInfoResponse>,
  IMessage,
  IEquatable<GetProductionInfoResponse>,
  IDeepCloneable<GetProductionInfoResponse>
{
  private static readonly MessageParser<GetProductionInfoResponse> _parser = new MessageParser<GetProductionInfoResponse>((Func<GetProductionInfoResponse>) (() => new GetProductionInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int LevelFieldNumber = 1;
  private int level_;
  public const int DeviceListFieldNumber = 2;
  private static readonly FieldCodec<ProductionDevice> _repeated_deviceList_codec = FieldCodec.ForMessage<ProductionDevice>(18U, ProductionDevice.Parser);
  private readonly RepeatedField<ProductionDevice> deviceList_ = new RepeatedField<ProductionDevice>();

  [DebuggerNonUserCode]
  public static MessageParser<GetProductionInfoResponse> Parser
  {
    get => GetProductionInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProductionReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetProductionInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetProductionInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetProductionInfoResponse(GetProductionInfoResponse other)
    : this()
  {
    this.level_ = other.level_;
    this.deviceList_ = other.deviceList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetProductionInfoResponse Clone() => new GetProductionInfoResponse(this);

  [DebuggerNonUserCode]
  public int Level
  {
    get => this.level_;
    set => this.level_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ProductionDevice> DeviceList => this.deviceList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetProductionInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetProductionInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Level == other.Level && this.deviceList_.Equals(other.deviceList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.Level != 0)
      num ^= this.Level.GetHashCode();
    int hashCode = num ^ this.deviceList_.GetHashCode();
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
    this.deviceList_.WriteTo(output, GetProductionInfoResponse._repeated_deviceList_codec);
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
    int size = num + this.deviceList_.CalculateSize(GetProductionInfoResponse._repeated_deviceList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetProductionInfoResponse other)
  {
    if (other == null)
      return;
    if (other.Level != 0)
      this.Level = other.Level;
    this.deviceList_.Add((IEnumerable<ProductionDevice>) other.deviceList_);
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
          this.deviceList_.AddEntriesFrom(input, GetProductionInfoResponse._repeated_deviceList_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

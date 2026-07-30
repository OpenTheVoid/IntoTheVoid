// Decompiled with JetBrains decompiler
// Type: Protos.LoginDeviceInfoResponse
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

public sealed class LoginDeviceInfoResponse : 
  IMessage<LoginDeviceInfoResponse>,
  IMessage,
  IEquatable<LoginDeviceInfoResponse>,
  IDeepCloneable<LoginDeviceInfoResponse>
{
  private static readonly MessageParser<LoginDeviceInfoResponse> _parser = new MessageParser<LoginDeviceInfoResponse>((Func<LoginDeviceInfoResponse>) (() => new LoginDeviceInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int DeviceInfoFieldNumber = 1;
  private static readonly MapField<int, int>.Codec _map_deviceInfo_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<int, int> deviceInfo_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<LoginDeviceInfoResponse> Parser => LoginDeviceInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[100];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LoginDeviceInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public LoginDeviceInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public LoginDeviceInfoResponse(LoginDeviceInfoResponse other)
    : this()
  {
    this.deviceInfo_ = other.deviceInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LoginDeviceInfoResponse Clone() => new LoginDeviceInfoResponse(this);

  [DebuggerNonUserCode]
  public MapField<int, int> DeviceInfo => this.deviceInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LoginDeviceInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(LoginDeviceInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.DeviceInfo.Equals(other.DeviceInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.DeviceInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.deviceInfo_.WriteTo(output, LoginDeviceInfoResponse._map_deviceInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.deviceInfo_.CalculateSize(LoginDeviceInfoResponse._map_deviceInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LoginDeviceInfoResponse other)
  {
    if (other == null)
      return;
    this.deviceInfo_.Add((IDictionary<int, int>) other.deviceInfo_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.deviceInfo_.AddEntriesFrom(input, LoginDeviceInfoResponse._map_deviceInfo_codec);
    }
  }
}

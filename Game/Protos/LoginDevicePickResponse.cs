// Decompiled with JetBrains decompiler
// Type: Protos.LoginDevicePickResponse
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

public sealed class LoginDevicePickResponse : 
  IMessage<LoginDevicePickResponse>,
  IMessage,
  IEquatable<LoginDevicePickResponse>,
  IDeepCloneable<LoginDevicePickResponse>
{
  private static readonly MessageParser<LoginDevicePickResponse> _parser = new MessageParser<LoginDevicePickResponse>((Func<LoginDevicePickResponse>) (() => new LoginDevicePickResponse()));
  private UnknownFieldSet _unknownFields;
  public const int DeviceInfoFieldNumber = 1;
  private static readonly MapField<int, int>.Codec _map_deviceInfo_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<int, int> deviceInfo_ = new MapField<int, int>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<LoginDevicePickResponse> Parser => LoginDevicePickResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[102];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LoginDevicePickResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public LoginDevicePickResponse()
  {
  }

  [DebuggerNonUserCode]
  public LoginDevicePickResponse(LoginDevicePickResponse other)
    : this()
  {
    this.deviceInfo_ = other.deviceInfo_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LoginDevicePickResponse Clone() => new LoginDevicePickResponse(this);

  [DebuggerNonUserCode]
  public MapField<int, int> DeviceInfo => this.deviceInfo_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LoginDevicePickResponse);

  [DebuggerNonUserCode]
  public bool Equals(LoginDevicePickResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.DeviceInfo.Equals(other.DeviceInfo) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.DeviceInfo.GetHashCode();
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
    this.deviceInfo_.WriteTo(output, LoginDevicePickResponse._map_deviceInfo_codec);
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
    int size = 0 + this.deviceInfo_.CalculateSize(LoginDevicePickResponse._map_deviceInfo_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LoginDevicePickResponse other)
  {
    if (other == null)
      return;
    this.deviceInfo_.Add((IDictionary<int, int>) other.deviceInfo_);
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
          this.deviceInfo_.AddEntriesFrom(input, LoginDevicePickResponse._map_deviceInfo_codec);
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

// Decompiled with JetBrains decompiler
// Type: Protos.LoginDevicePickRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class LoginDevicePickRequest : 
  IMessage<LoginDevicePickRequest>,
  IMessage,
  IEquatable<LoginDevicePickRequest>,
  IDeepCloneable<LoginDevicePickRequest>
{
  private static readonly MessageParser<LoginDevicePickRequest> _parser = new MessageParser<LoginDevicePickRequest>((Func<LoginDevicePickRequest>) (() => new LoginDevicePickRequest()));
  private UnknownFieldSet _unknownFields;
  public const int DeviceFieldNumber = 1;
  private int device_;

  [DebuggerNonUserCode]
  public static MessageParser<LoginDevicePickRequest> Parser => LoginDevicePickRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[101];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LoginDevicePickRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public LoginDevicePickRequest()
  {
  }

  [DebuggerNonUserCode]
  public LoginDevicePickRequest(LoginDevicePickRequest other)
    : this()
  {
    this.device_ = other.device_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LoginDevicePickRequest Clone() => new LoginDevicePickRequest(this);

  [DebuggerNonUserCode]
  public int Device
  {
    get => this.device_;
    set => this.device_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LoginDevicePickRequest);

  [DebuggerNonUserCode]
  public bool Equals(LoginDevicePickRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Device == other.Device && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Device != 0)
      hashCode ^= this.Device.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Device != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Device);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Device != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Device);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LoginDevicePickRequest other)
  {
    if (other == null)
      return;
    if (other.Device != 0)
      this.Device = other.Device;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Device = input.ReadInt32();
    }
  }
}

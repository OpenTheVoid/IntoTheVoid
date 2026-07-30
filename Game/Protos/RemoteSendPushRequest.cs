// Decompiled with JetBrains decompiler
// Type: Protos.RemoteSendPushRequest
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

public sealed class RemoteSendPushRequest : 
  IMessage<RemoteSendPushRequest>,
  IMessage,
  IEquatable<RemoteSendPushRequest>,
  IDeepCloneable<RemoteSendPushRequest>
{
  private static readonly MessageParser<RemoteSendPushRequest> _parser = new MessageParser<RemoteSendPushRequest>((Func<RemoteSendPushRequest>) (() => new RemoteSendPushRequest()));
  private UnknownFieldSet _unknownFields;
  public const int GroupNameFieldNumber = 1;
  private string groupName_ = "";
  public const int TargetIDsFieldNumber = 2;
  private static readonly FieldCodec<string> _repeated_targetIDs_codec = FieldCodec.ForString(18U);
  private readonly RepeatedField<string> targetIDs_ = new RepeatedField<string>();
  public const int RouteFieldNumber = 3;
  private string route_ = "";
  public const int DataFieldNumber = 4;
  private ByteString data_ = ByteString.Empty;

  [DebuggerNonUserCode]
  public static MessageParser<RemoteSendPushRequest> Parser => RemoteSendPushRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GlobalReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RemoteSendPushRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RemoteSendPushRequest()
  {
  }

  [DebuggerNonUserCode]
  public RemoteSendPushRequest(RemoteSendPushRequest other)
    : this()
  {
    this.groupName_ = other.groupName_;
    this.targetIDs_ = other.targetIDs_.Clone();
    this.route_ = other.route_;
    this.data_ = other.data_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RemoteSendPushRequest Clone() => new RemoteSendPushRequest(this);

  [DebuggerNonUserCode]
  public string GroupName
  {
    get => this.groupName_;
    set => this.groupName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public RepeatedField<string> TargetIDs => this.targetIDs_;

  [DebuggerNonUserCode]
  public string Route
  {
    get => this.route_;
    set => this.route_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public ByteString Data
  {
    get => this.data_;
    set => this.data_ = ProtoPreconditions.CheckNotNull<ByteString>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RemoteSendPushRequest);

  [DebuggerNonUserCode]
  public bool Equals(RemoteSendPushRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.GroupName != other.GroupName) && this.targetIDs_.Equals(other.targetIDs_) && !(this.Route != other.Route) && !((this.Data != other.Data)) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.GroupName.Length != 0)
      num ^= this.GroupName.GetHashCode();
    int hashCode = num ^ this.targetIDs_.GetHashCode();
    if (this.Route.Length != 0)
      hashCode ^= this.Route.GetHashCode();
    if (this.Data.Length != 0)
      hashCode ^= this.Data.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.GroupName.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.GroupName);
    }
    this.targetIDs_.WriteTo(output, RemoteSendPushRequest._repeated_targetIDs_codec);
    if (this.Route.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Route);
    }
    if (this.Data.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteBytes(this.Data);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.GroupName.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.GroupName);
    int size = num + this.targetIDs_.CalculateSize(RemoteSendPushRequest._repeated_targetIDs_codec);
    if (this.Route.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Route);
    if (this.Data.Length != 0)
      size += 1 + CodedOutputStream.ComputeBytesSize(this.Data);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RemoteSendPushRequest other)
  {
    if (other == null)
      return;
    if (other.GroupName.Length != 0)
      this.GroupName = other.GroupName;
    this.targetIDs_.Add((IEnumerable<string>) other.targetIDs_);
    if (other.Route.Length != 0)
      this.Route = other.Route;
    if (other.Data.Length != 0)
      this.Data = other.Data;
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
          this.GroupName = input.ReadString();
          continue;
        case 18:
          this.targetIDs_.AddEntriesFrom(input, RemoteSendPushRequest._repeated_targetIDs_codec);
          continue;
        case 26:
          this.Route = input.ReadString();
          continue;
        case 34:
          this.Data = input.ReadBytes();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

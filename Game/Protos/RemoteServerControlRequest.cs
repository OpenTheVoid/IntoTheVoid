// Decompiled with JetBrains decompiler
// Type: Protos.RemoteServerControlRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RemoteServerControlRequest : 
  IMessage<RemoteServerControlRequest>,
  IMessage,
  IEquatable<RemoteServerControlRequest>,
  IDeepCloneable<RemoteServerControlRequest>
{
  private static readonly MessageParser<RemoteServerControlRequest> _parser = new MessageParser<RemoteServerControlRequest>((Func<RemoteServerControlRequest>) (() => new RemoteServerControlRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ActionFieldNumber = 1;
  private int action_;
  public const int ParamsFieldNumber = 2;
  private string params_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<RemoteServerControlRequest> Parser
  {
    get => RemoteServerControlRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GlobalReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RemoteServerControlRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RemoteServerControlRequest()
  {
  }

  [DebuggerNonUserCode]
  public RemoteServerControlRequest(RemoteServerControlRequest other)
    : this()
  {
    this.action_ = other.action_;
    this.params_ = other.params_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RemoteServerControlRequest Clone() => new RemoteServerControlRequest(this);

  [DebuggerNonUserCode]
  public int Action
  {
    get => this.action_;
    set => this.action_ = value;
  }

  [DebuggerNonUserCode]
  public string Params
  {
    get => this.params_;
    set => this.params_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RemoteServerControlRequest);

  [DebuggerNonUserCode]
  public bool Equals(RemoteServerControlRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Action == other.Action && !(this.Params != other.Params) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Action != 0)
      hashCode ^= this.Action.GetHashCode();
    if (this.Params.Length != 0)
      hashCode ^= this.Params.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Action != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Action);
    }
    if (this.Params.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Params);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Action != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Action);
    if (this.Params.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Params);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RemoteServerControlRequest other)
  {
    if (other == null)
      return;
    if (other.Action != 0)
      this.Action = other.Action;
    if (other.Params.Length != 0)
      this.Params = other.Params;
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
          this.Action = input.ReadInt32();
          continue;
        case 18:
          this.Params = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

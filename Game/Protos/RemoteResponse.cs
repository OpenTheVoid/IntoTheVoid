// Decompiled with JetBrains decompiler
// Type: Protos.RemoteResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RemoteResponse : 
  IMessage<RemoteResponse>,
  IMessage,
  IEquatable<RemoteResponse>,
  IDeepCloneable<RemoteResponse>
{
  private static readonly MessageParser<RemoteResponse> _parser = new MessageParser<RemoteResponse>((Func<RemoteResponse>) (() => new RemoteResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CodeFieldNumber = 1;
  private int code_;
  public const int MsgFieldNumber = 2;
  private string msg_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<RemoteResponse> Parser => RemoteResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GlobalReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RemoteResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RemoteResponse()
  {
  }

  [DebuggerNonUserCode]
  public RemoteResponse(RemoteResponse other)
    : this()
  {
    this.code_ = other.code_;
    this.msg_ = other.msg_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RemoteResponse Clone() => new RemoteResponse(this);

  [DebuggerNonUserCode]
  public int Code
  {
    get => this.code_;
    set => this.code_ = value;
  }

  [DebuggerNonUserCode]
  public string Msg
  {
    get => this.msg_;
    set => this.msg_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RemoteResponse);

  [DebuggerNonUserCode]
  public bool Equals(RemoteResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Code == other.Code && !(this.Msg != other.Msg) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Code != 0)
      hashCode ^= this.Code.GetHashCode();
    if (this.Msg.Length != 0)
      hashCode ^= this.Msg.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Code != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Code);
    }
    if (this.Msg.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Msg);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Code != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Code);
    if (this.Msg.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Msg);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RemoteResponse other)
  {
    if (other == null)
      return;
    if (other.Code != 0)
      this.Code = other.Code;
    if (other.Msg.Length != 0)
      this.Msg = other.Msg;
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
          this.Code = input.ReadInt32();
          continue;
        case 18:
          this.Msg = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

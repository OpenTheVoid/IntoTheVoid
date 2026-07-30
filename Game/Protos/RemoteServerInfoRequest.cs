// Decompiled with JetBrains decompiler
// Type: Protos.RemoteServerInfoRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RemoteServerInfoRequest : 
  IMessage<RemoteServerInfoRequest>,
  IMessage,
  IEquatable<RemoteServerInfoRequest>,
  IDeepCloneable<RemoteServerInfoRequest>
{
  private static readonly MessageParser<RemoteServerInfoRequest> _parser = new MessageParser<RemoteServerInfoRequest>((Func<RemoteServerInfoRequest>) (() => new RemoteServerInfoRequest()));
  private UnknownFieldSet _unknownFields;
  public const int IDFieldNumber = 1;
  private string iD_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<RemoteServerInfoRequest> Parser => RemoteServerInfoRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GlobalReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RemoteServerInfoRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RemoteServerInfoRequest()
  {
  }

  [DebuggerNonUserCode]
  public RemoteServerInfoRequest(RemoteServerInfoRequest other)
    : this()
  {
    this.iD_ = other.iD_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RemoteServerInfoRequest Clone() => new RemoteServerInfoRequest(this);

  [DebuggerNonUserCode]
  public string ID
  {
    get => this.iD_;
    set => this.iD_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RemoteServerInfoRequest);

  [DebuggerNonUserCode]
  public bool Equals(RemoteServerInfoRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.ID != other.ID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ID.Length != 0)
      hashCode ^= this.ID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.ID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RemoteServerInfoRequest other)
  {
    if (other == null)
      return;
    if (other.ID.Length != 0)
      this.ID = other.ID;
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
        this.ID = input.ReadString();
    }
  }
}

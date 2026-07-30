// Decompiled with JetBrains decompiler
// Type: Protos.RedPointCheckRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RedPointCheckRequest : 
  IMessage<RedPointCheckRequest>,
  IMessage,
  IEquatable<RedPointCheckRequest>,
  IDeepCloneable<RedPointCheckRequest>
{
  private static readonly MessageParser<RedPointCheckRequest> _parser = new MessageParser<RedPointCheckRequest>((Func<RedPointCheckRequest>) (() => new RedPointCheckRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RedPointTagFieldNumber = 1;
  private string redPointTag_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<RedPointCheckRequest> Parser => RedPointCheckRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RedPointReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RedPointCheckRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RedPointCheckRequest()
  {
  }

  [DebuggerNonUserCode]
  public RedPointCheckRequest(RedPointCheckRequest other)
    : this()
  {
    this.redPointTag_ = other.redPointTag_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RedPointCheckRequest Clone() => new RedPointCheckRequest(this);

  [DebuggerNonUserCode]
  public string RedPointTag
  {
    get => this.redPointTag_;
    set => this.redPointTag_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RedPointCheckRequest);

  [DebuggerNonUserCode]
  public bool Equals(RedPointCheckRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.RedPointTag != other.RedPointTag) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RedPointTag.Length != 0)
      hashCode ^= this.RedPointTag.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RedPointTag.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.RedPointTag);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RedPointTag.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.RedPointTag);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RedPointCheckRequest other)
  {
    if (other == null)
      return;
    if (other.RedPointTag.Length != 0)
      this.RedPointTag = other.RedPointTag;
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
        this.RedPointTag = input.ReadString();
    }
  }
}

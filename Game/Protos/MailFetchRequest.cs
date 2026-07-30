// Decompiled with JetBrains decompiler
// Type: Protos.MailFetchRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MailFetchRequest : 
  IMessage<MailFetchRequest>,
  IMessage,
  IEquatable<MailFetchRequest>,
  IDeepCloneable<MailFetchRequest>
{
  private static readonly MessageParser<MailFetchRequest> _parser = new MessageParser<MailFetchRequest>((Func<MailFetchRequest>) (() => new MailFetchRequest()));
  private UnknownFieldSet _unknownFields;
  public const int LastPullSeqIDFieldNumber = 1;
  private int lastPullSeqID_;

  [DebuggerNonUserCode]
  public static MessageParser<MailFetchRequest> Parser => MailFetchRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MailFetchRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public MailFetchRequest()
  {
  }

  [DebuggerNonUserCode]
  public MailFetchRequest(MailFetchRequest other)
    : this()
  {
    this.lastPullSeqID_ = other.lastPullSeqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MailFetchRequest Clone() => new MailFetchRequest(this);

  [DebuggerNonUserCode]
  public int LastPullSeqID
  {
    get => this.lastPullSeqID_;
    set => this.lastPullSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MailFetchRequest);

  [DebuggerNonUserCode]
  public bool Equals(MailFetchRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LastPullSeqID == other.LastPullSeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.LastPullSeqID != 0)
      hashCode ^= this.LastPullSeqID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LastPullSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.LastPullSeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.LastPullSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LastPullSeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MailFetchRequest other)
  {
    if (other == null)
      return;
    if (other.LastPullSeqID != 0)
      this.LastPullSeqID = other.LastPullSeqID;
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
        this.LastPullSeqID = input.ReadInt32();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.DeleteRecentChatPlayerRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class DeleteRecentChatPlayerRequest : 
  IMessage<DeleteRecentChatPlayerRequest>,
  IMessage,
  IEquatable<DeleteRecentChatPlayerRequest>,
  IDeepCloneable<DeleteRecentChatPlayerRequest>
{
  private static readonly MessageParser<DeleteRecentChatPlayerRequest> _parser = new MessageParser<DeleteRecentChatPlayerRequest>((Func<DeleteRecentChatPlayerRequest>) (() => new DeleteRecentChatPlayerRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TargetIDFieldNumber = 1;
  private int targetID_;

  [DebuggerNonUserCode]
  public static MessageParser<DeleteRecentChatPlayerRequest> Parser
  {
    get => DeleteRecentChatPlayerRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => DeleteRecentChatPlayerRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public DeleteRecentChatPlayerRequest()
  {
  }

  [DebuggerNonUserCode]
  public DeleteRecentChatPlayerRequest(DeleteRecentChatPlayerRequest other)
    : this()
  {
    this.targetID_ = other.targetID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public DeleteRecentChatPlayerRequest Clone() => new DeleteRecentChatPlayerRequest(this);

  [DebuggerNonUserCode]
  public int TargetID
  {
    get => this.targetID_;
    set => this.targetID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as DeleteRecentChatPlayerRequest);

  [DebuggerNonUserCode]
  public bool Equals(DeleteRecentChatPlayerRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TargetID == other.TargetID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.TargetID != 0)
      hashCode ^= this.TargetID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TargetID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.TargetID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TargetID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TargetID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(DeleteRecentChatPlayerRequest other)
  {
    if (other == null)
      return;
    if (other.TargetID != 0)
      this.TargetID = other.TargetID;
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
        this.TargetID = input.ReadInt32();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.GetHistoryMessageRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetHistoryMessageRequest : 
  IMessage<GetHistoryMessageRequest>,
  IMessage,
  IEquatable<GetHistoryMessageRequest>,
  IDeepCloneable<GetHistoryMessageRequest>
{
  private static readonly MessageParser<GetHistoryMessageRequest> _parser = new MessageParser<GetHistoryMessageRequest>((Func<GetHistoryMessageRequest>) (() => new GetHistoryMessageRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RoomIDFieldNumber = 1;
  private string roomID_ = "";
  public const int LimitFieldNumber = 2;
  private int limit_;
  public const int MessageIDFieldNumber = 3;
  private long messageID_;

  [DebuggerNonUserCode]
  public static MessageParser<GetHistoryMessageRequest> Parser => GetHistoryMessageRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetHistoryMessageRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetHistoryMessageRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetHistoryMessageRequest(GetHistoryMessageRequest other)
    : this()
  {
    this.roomID_ = other.roomID_;
    this.limit_ = other.limit_;
    this.messageID_ = other.messageID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetHistoryMessageRequest Clone() => new GetHistoryMessageRequest(this);

  [DebuggerNonUserCode]
  public string RoomID
  {
    get => this.roomID_;
    set => this.roomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Limit
  {
    get => this.limit_;
    set => this.limit_ = value;
  }

  [DebuggerNonUserCode]
  public long MessageID
  {
    get => this.messageID_;
    set => this.messageID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetHistoryMessageRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetHistoryMessageRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.RoomID != other.RoomID) && this.Limit == other.Limit && this.MessageID == other.MessageID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RoomID.Length != 0)
      hashCode ^= this.RoomID.GetHashCode();
    if (this.Limit != 0)
      hashCode ^= this.Limit.GetHashCode();
    if (this.MessageID != 0L)
      hashCode ^= this.MessageID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RoomID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.RoomID);
    }
    if (this.Limit != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Limit);
    }
    if (this.MessageID != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.MessageID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RoomID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.RoomID);
    if (this.Limit != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Limit);
    if (this.MessageID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.MessageID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetHistoryMessageRequest other)
  {
    if (other == null)
      return;
    if (other.RoomID.Length != 0)
      this.RoomID = other.RoomID;
    if (other.Limit != 0)
      this.Limit = other.Limit;
    if (other.MessageID != 0L)
      this.MessageID = other.MessageID;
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
          this.RoomID = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.Limit = input.ReadInt32();
          continue;
        case 24:
          this.MessageID = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.EventChooseMileTypeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EventChooseMileTypeRequest : 
  IMessage<EventChooseMileTypeRequest>,
  IMessage,
  IEquatable<EventChooseMileTypeRequest>,
  IDeepCloneable<EventChooseMileTypeRequest>
{
  private static readonly MessageParser<EventChooseMileTypeRequest> _parser = new MessageParser<EventChooseMileTypeRequest>((Func<EventChooseMileTypeRequest>) (() => new EventChooseMileTypeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int MileTypeFieldNumber = 1;
  private int mileType_;

  [DebuggerNonUserCode]
  public static MessageParser<EventChooseMileTypeRequest> Parser
  {
    get => EventChooseMileTypeRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => EventReflection.Descriptor.MessageTypes[63 /*0x3F*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventChooseMileTypeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventChooseMileTypeRequest()
  {
  }

  [DebuggerNonUserCode]
  public EventChooseMileTypeRequest(EventChooseMileTypeRequest other)
    : this()
  {
    this.mileType_ = other.mileType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventChooseMileTypeRequest Clone() => new EventChooseMileTypeRequest(this);

  [DebuggerNonUserCode]
  public int MileType
  {
    get => this.mileType_;
    set => this.mileType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventChooseMileTypeRequest);

  [DebuggerNonUserCode]
  public bool Equals(EventChooseMileTypeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MileType == other.MileType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.MileType != 0)
      hashCode ^= this.MileType.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.MileType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.MileType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MileType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MileType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventChooseMileTypeRequest other)
  {
    if (other == null)
      return;
    if (other.MileType != 0)
      this.MileType = other.MileType;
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
        this.MileType = input.ReadInt32();
    }
  }
}

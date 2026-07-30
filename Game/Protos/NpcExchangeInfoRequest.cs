// Decompiled with JetBrains decompiler
// Type: Protos.NpcExchangeInfoRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class NpcExchangeInfoRequest : 
  IMessage<NpcExchangeInfoRequest>,
  IMessage,
  IEquatable<NpcExchangeInfoRequest>,
  IDeepCloneable<NpcExchangeInfoRequest>
{
  private static readonly MessageParser<NpcExchangeInfoRequest> _parser = new MessageParser<NpcExchangeInfoRequest>((Func<NpcExchangeInfoRequest>) (() => new NpcExchangeInfoRequest()));
  private UnknownFieldSet _unknownFields;
  public const int NpcExchangeIDFieldNumber = 1;
  private int npcExchangeID_;

  [DebuggerNonUserCode]
  public static MessageParser<NpcExchangeInfoRequest> Parser => NpcExchangeInfoRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[153];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NpcExchangeInfoRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public NpcExchangeInfoRequest()
  {
  }

  [DebuggerNonUserCode]
  public NpcExchangeInfoRequest(NpcExchangeInfoRequest other)
    : this()
  {
    this.npcExchangeID_ = other.npcExchangeID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NpcExchangeInfoRequest Clone() => new NpcExchangeInfoRequest(this);

  [DebuggerNonUserCode]
  public int NpcExchangeID
  {
    get => this.npcExchangeID_;
    set => this.npcExchangeID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NpcExchangeInfoRequest);

  [DebuggerNonUserCode]
  public bool Equals(NpcExchangeInfoRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NpcExchangeID == other.NpcExchangeID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.NpcExchangeID != 0)
      hashCode ^= this.NpcExchangeID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NpcExchangeID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NpcExchangeID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NpcExchangeID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NpcExchangeID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NpcExchangeInfoRequest other)
  {
    if (other == null)
      return;
    if (other.NpcExchangeID != 0)
      this.NpcExchangeID = other.NpcExchangeID;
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
        this.NpcExchangeID = input.ReadInt32();
    }
  }
}

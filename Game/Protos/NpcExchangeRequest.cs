// Decompiled with JetBrains decompiler
// Type: Protos.NpcExchangeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class NpcExchangeRequest : 
  IMessage<NpcExchangeRequest>,
  IMessage,
  IEquatable<NpcExchangeRequest>,
  IDeepCloneable<NpcExchangeRequest>
{
  private static readonly MessageParser<NpcExchangeRequest> _parser = new MessageParser<NpcExchangeRequest>((Func<NpcExchangeRequest>) (() => new NpcExchangeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int NpcExchangeIDFieldNumber = 1;
  private int npcExchangeID_;

  [DebuggerNonUserCode]
  public static MessageParser<NpcExchangeRequest> Parser => NpcExchangeRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[155];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NpcExchangeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public NpcExchangeRequest()
  {
  }

  [DebuggerNonUserCode]
  public NpcExchangeRequest(NpcExchangeRequest other)
    : this()
  {
    this.npcExchangeID_ = other.npcExchangeID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NpcExchangeRequest Clone() => new NpcExchangeRequest(this);

  [DebuggerNonUserCode]
  public int NpcExchangeID
  {
    get => this.npcExchangeID_;
    set => this.npcExchangeID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NpcExchangeRequest);

  [DebuggerNonUserCode]
  public bool Equals(NpcExchangeRequest other)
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
  public void MergeFrom(NpcExchangeRequest other)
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

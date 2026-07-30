// Decompiled with JetBrains decompiler
// Type: Protos.ModRecastRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ModRecastRequest : 
  IMessage<ModRecastRequest>,
  IMessage,
  IEquatable<ModRecastRequest>,
  IDeepCloneable<ModRecastRequest>
{
  private static readonly MessageParser<ModRecastRequest> _parser = new MessageParser<ModRecastRequest>((Func<ModRecastRequest>) (() => new ModRecastRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ModSeqIDFieldNumber = 1;
  private int modSeqID_;

  [DebuggerNonUserCode]
  public static MessageParser<ModRecastRequest> Parser => ModRecastRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModRecastRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModRecastRequest()
  {
  }

  [DebuggerNonUserCode]
  public ModRecastRequest(ModRecastRequest other)
    : this()
  {
    this.modSeqID_ = other.modSeqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModRecastRequest Clone() => new ModRecastRequest(this);

  [DebuggerNonUserCode]
  public int ModSeqID
  {
    get => this.modSeqID_;
    set => this.modSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModRecastRequest);

  [DebuggerNonUserCode]
  public bool Equals(ModRecastRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ModSeqID == other.ModSeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ModSeqID != 0)
      hashCode ^= this.ModSeqID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ModSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ModSeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ModSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ModSeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModRecastRequest other)
  {
    if (other == null)
      return;
    if (other.ModSeqID != 0)
      this.ModSeqID = other.ModSeqID;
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
        this.ModSeqID = input.ReadInt32();
    }
  }
}

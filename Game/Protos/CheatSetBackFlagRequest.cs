// Decompiled with JetBrains decompiler
// Type: Protos.CheatSetBackFlagRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatSetBackFlagRequest : 
  IMessage<CheatSetBackFlagRequest>,
  IMessage,
  IEquatable<CheatSetBackFlagRequest>,
  IDeepCloneable<CheatSetBackFlagRequest>
{
  private static readonly MessageParser<CheatSetBackFlagRequest> _parser = new MessageParser<CheatSetBackFlagRequest>((Func<CheatSetBackFlagRequest>) (() => new CheatSetBackFlagRequest()));
  private UnknownFieldSet _unknownFields;
  public const int BackIDFieldNumber = 1;
  private int backID_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatSetBackFlagRequest> Parser => CheatSetBackFlagRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[57];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatSetBackFlagRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatSetBackFlagRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatSetBackFlagRequest(CheatSetBackFlagRequest other)
    : this()
  {
    this.backID_ = other.backID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatSetBackFlagRequest Clone() => new CheatSetBackFlagRequest(this);

  [DebuggerNonUserCode]
  public int BackID
  {
    get => this.backID_;
    set => this.backID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatSetBackFlagRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatSetBackFlagRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.BackID == other.BackID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.BackID != 0)
      hashCode ^= this.BackID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.BackID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.BackID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.BackID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BackID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatSetBackFlagRequest other)
  {
    if (other == null)
      return;
    if (other.BackID != 0)
      this.BackID = other.BackID;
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
        this.BackID = input.ReadInt32();
    }
  }
}

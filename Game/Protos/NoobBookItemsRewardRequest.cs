// Decompiled with JetBrains decompiler
// Type: Protos.NoobBookItemsRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class NoobBookItemsRewardRequest : 
  IMessage<NoobBookItemsRewardRequest>,
  IMessage,
  IEquatable<NoobBookItemsRewardRequest>,
  IDeepCloneable<NoobBookItemsRewardRequest>
{
  private static readonly MessageParser<NoobBookItemsRewardRequest> _parser = new MessageParser<NoobBookItemsRewardRequest>((Func<NoobBookItemsRewardRequest>) (() => new NoobBookItemsRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int NoobBookIDFieldNumber = 1;
  private int noobBookID_;

  [DebuggerNonUserCode]
  public static MessageParser<NoobBookItemsRewardRequest> Parser
  {
    get => NoobBookItemsRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[26];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NoobBookItemsRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public NoobBookItemsRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public NoobBookItemsRewardRequest(NoobBookItemsRewardRequest other)
    : this()
  {
    this.noobBookID_ = other.noobBookID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NoobBookItemsRewardRequest Clone() => new NoobBookItemsRewardRequest(this);

  [DebuggerNonUserCode]
  public int NoobBookID
  {
    get => this.noobBookID_;
    set => this.noobBookID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NoobBookItemsRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(NoobBookItemsRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NoobBookID == other.NoobBookID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.NoobBookID != 0)
      hashCode ^= this.NoobBookID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NoobBookID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NoobBookID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NoobBookID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NoobBookID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NoobBookItemsRewardRequest other)
  {
    if (other == null)
      return;
    if (other.NoobBookID != 0)
      this.NoobBookID = other.NoobBookID;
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
        this.NoobBookID = input.ReadInt32();
    }
  }
}

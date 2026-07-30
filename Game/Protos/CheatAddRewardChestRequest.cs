// Decompiled with JetBrains decompiler
// Type: Protos.CheatAddRewardChestRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatAddRewardChestRequest : 
  IMessage<CheatAddRewardChestRequest>,
  IMessage,
  IEquatable<CheatAddRewardChestRequest>,
  IDeepCloneable<CheatAddRewardChestRequest>
{
  private static readonly MessageParser<CheatAddRewardChestRequest> _parser = new MessageParser<CheatAddRewardChestRequest>((Func<CheatAddRewardChestRequest>) (() => new CheatAddRewardChestRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ValueFieldNumber = 1;
  private long value_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatAddRewardChestRequest> Parser
  {
    get => CheatAddRewardChestRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatAddRewardChestRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatAddRewardChestRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatAddRewardChestRequest(CheatAddRewardChestRequest other)
    : this()
  {
    this.value_ = other.value_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatAddRewardChestRequest Clone() => new CheatAddRewardChestRequest(this);

  [DebuggerNonUserCode]
  public long Value
  {
    get => this.value_;
    set => this.value_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatAddRewardChestRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatAddRewardChestRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Value == other.Value && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Value != 0L)
      hashCode ^= this.Value.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Value != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.Value);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Value != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Value);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatAddRewardChestRequest other)
  {
    if (other == null)
      return;
    if (other.Value != 0L)
      this.Value = other.Value;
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
        this.Value = input.ReadInt64();
    }
  }
}

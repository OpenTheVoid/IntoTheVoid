// Decompiled with JetBrains decompiler
// Type: Protos.CheatRoadSRankBreakRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatRoadSRankBreakRequest : 
  IMessage<CheatRoadSRankBreakRequest>,
  IMessage,
  IEquatable<CheatRoadSRankBreakRequest>,
  IDeepCloneable<CheatRoadSRankBreakRequest>
{
  private static readonly MessageParser<CheatRoadSRankBreakRequest> _parser = new MessageParser<CheatRoadSRankBreakRequest>((Func<CheatRoadSRankBreakRequest>) (() => new CheatRoadSRankBreakRequest()));
  private UnknownFieldSet _unknownFields;
  public const int FullFieldNumber = 1;
  private bool full_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatRoadSRankBreakRequest> Parser
  {
    get => CheatRoadSRankBreakRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[51];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatRoadSRankBreakRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatRoadSRankBreakRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatRoadSRankBreakRequest(CheatRoadSRankBreakRequest other)
    : this()
  {
    this.full_ = other.full_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatRoadSRankBreakRequest Clone() => new CheatRoadSRankBreakRequest(this);

  [DebuggerNonUserCode]
  public bool Full
  {
    get => this.full_;
    set => this.full_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatRoadSRankBreakRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatRoadSRankBreakRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Full == other.Full && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Full)
      hashCode ^= this.Full.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Full)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.Full);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Full)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatRoadSRankBreakRequest other)
  {
    if (other == null)
      return;
    if (other.Full)
      this.Full = other.Full;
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
        this.Full = input.ReadBool();
    }
  }
}

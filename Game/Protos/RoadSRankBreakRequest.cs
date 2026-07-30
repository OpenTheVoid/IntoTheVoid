// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankBreakRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RoadSRankBreakRequest : 
  IMessage<RoadSRankBreakRequest>,
  IMessage,
  IEquatable<RoadSRankBreakRequest>,
  IDeepCloneable<RoadSRankBreakRequest>
{
  private static readonly MessageParser<RoadSRankBreakRequest> _parser = new MessageParser<RoadSRankBreakRequest>((Func<RoadSRankBreakRequest>) (() => new RoadSRankBreakRequest()));
  private UnknownFieldSet _unknownFields;
  public const int RoadSRankFieldNumber = 1;
  private int roadSRank_;

  [DebuggerNonUserCode]
  public static MessageParser<RoadSRankBreakRequest> Parser => RoadSRankBreakRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RoadSRankReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoadSRankBreakRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoadSRankBreakRequest()
  {
  }

  [DebuggerNonUserCode]
  public RoadSRankBreakRequest(RoadSRankBreakRequest other)
    : this()
  {
    this.roadSRank_ = other.roadSRank_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoadSRankBreakRequest Clone() => new RoadSRankBreakRequest(this);

  [DebuggerNonUserCode]
  public int RoadSRank
  {
    get => this.roadSRank_;
    set => this.roadSRank_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoadSRankBreakRequest);

  [DebuggerNonUserCode]
  public bool Equals(RoadSRankBreakRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RoadSRank == other.RoadSRank && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.RoadSRank != 0)
      hashCode ^= this.RoadSRank.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RoadSRank != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RoadSRank);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RoadSRank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RoadSRank);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoadSRankBreakRequest other)
  {
    if (other == null)
      return;
    if (other.RoadSRank != 0)
      this.RoadSRank = other.RoadSRank;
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
        this.RoadSRank = input.ReadInt32();
    }
  }
}

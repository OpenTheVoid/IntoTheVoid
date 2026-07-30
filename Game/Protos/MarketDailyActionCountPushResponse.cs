// Decompiled with JetBrains decompiler
// Type: Protos.MarketDailyActionCountPushResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MarketDailyActionCountPushResponse : 
  IMessage<MarketDailyActionCountPushResponse>,
  IMessage,
  IEquatable<MarketDailyActionCountPushResponse>,
  IDeepCloneable<MarketDailyActionCountPushResponse>
{
  private static readonly MessageParser<MarketDailyActionCountPushResponse> _parser = new MessageParser<MarketDailyActionCountPushResponse>((Func<MarketDailyActionCountPushResponse>) (() => new MarketDailyActionCountPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CountFieldNumber = 1;
  private int count_;

  [DebuggerNonUserCode]
  public static MessageParser<MarketDailyActionCountPushResponse> Parser
  {
    get => MarketDailyActionCountPushResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[46];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketDailyActionCountPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketDailyActionCountPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public MarketDailyActionCountPushResponse(MarketDailyActionCountPushResponse other)
    : this()
  {
    this.count_ = other.count_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketDailyActionCountPushResponse Clone() => new MarketDailyActionCountPushResponse(this);

  [DebuggerNonUserCode]
  public int Count
  {
    get => this.count_;
    set => this.count_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as MarketDailyActionCountPushResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(MarketDailyActionCountPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Count == other.Count && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Count != 0)
      hashCode ^= this.Count.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Count != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Count);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Count != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Count);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketDailyActionCountPushResponse other)
  {
    if (other == null)
      return;
    if (other.Count != 0)
      this.Count = other.Count;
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
        this.Count = input.ReadInt32();
    }
  }
}

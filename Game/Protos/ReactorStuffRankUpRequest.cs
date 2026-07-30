// Decompiled with JetBrains decompiler
// Type: Protos.ReactorStuffRankUpRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReactorStuffRankUpRequest : 
  IMessage<ReactorStuffRankUpRequest>,
  IMessage,
  IEquatable<ReactorStuffRankUpRequest>,
  IDeepCloneable<ReactorStuffRankUpRequest>
{
  private static readonly MessageParser<ReactorStuffRankUpRequest> _parser = new MessageParser<ReactorStuffRankUpRequest>((Func<ReactorStuffRankUpRequest>) (() => new ReactorStuffRankUpRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ConsumedStuffIDFieldNumber = 1;
  private int consumedStuffID_;
  public const int AmountFieldNumber = 2;
  private int amount_;
  public const int SynthetizeFieldNumber = 3;
  private bool synthetize_;

  [DebuggerNonUserCode]
  public static MessageParser<ReactorStuffRankUpRequest> Parser
  {
    get => ReactorStuffRankUpRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReactorReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReactorStuffRankUpRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReactorStuffRankUpRequest()
  {
  }

  [DebuggerNonUserCode]
  public ReactorStuffRankUpRequest(ReactorStuffRankUpRequest other)
    : this()
  {
    this.consumedStuffID_ = other.consumedStuffID_;
    this.amount_ = other.amount_;
    this.synthetize_ = other.synthetize_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReactorStuffRankUpRequest Clone() => new ReactorStuffRankUpRequest(this);

  [DebuggerNonUserCode]
  public int ConsumedStuffID
  {
    get => this.consumedStuffID_;
    set => this.consumedStuffID_ = value;
  }

  [DebuggerNonUserCode]
  public int Amount
  {
    get => this.amount_;
    set => this.amount_ = value;
  }

  [DebuggerNonUserCode]
  public bool Synthetize
  {
    get => this.synthetize_;
    set => this.synthetize_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReactorStuffRankUpRequest);

  [DebuggerNonUserCode]
  public bool Equals(ReactorStuffRankUpRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ConsumedStuffID == other.ConsumedStuffID && this.Amount == other.Amount && this.Synthetize == other.Synthetize && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ConsumedStuffID != 0)
    {
      int num2 = hashCode1;
      num1 = this.ConsumedStuffID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Amount != 0)
    {
      int num3 = hashCode1;
      num1 = this.Amount;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Synthetize)
      hashCode1 ^= this.Synthetize.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ConsumedStuffID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ConsumedStuffID);
    }
    if (this.Amount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Amount);
    }
    if (this.Synthetize)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.Synthetize);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ConsumedStuffID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ConsumedStuffID);
    if (this.Amount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Amount);
    if (this.Synthetize)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReactorStuffRankUpRequest other)
  {
    if (other == null)
      return;
    if (other.ConsumedStuffID != 0)
      this.ConsumedStuffID = other.ConsumedStuffID;
    if (other.Amount != 0)
      this.Amount = other.Amount;
    if (other.Synthetize)
      this.Synthetize = other.Synthetize;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.ConsumedStuffID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Amount = input.ReadInt32();
          continue;
        case 24:
          this.Synthetize = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

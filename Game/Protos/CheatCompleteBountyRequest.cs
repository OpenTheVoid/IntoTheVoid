// Decompiled with JetBrains decompiler
// Type: Protos.CheatCompleteBountyRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatCompleteBountyRequest : 
  IMessage<CheatCompleteBountyRequest>,
  IMessage,
  IEquatable<CheatCompleteBountyRequest>,
  IDeepCloneable<CheatCompleteBountyRequest>
{
  private static readonly MessageParser<CheatCompleteBountyRequest> _parser = new MessageParser<CheatCompleteBountyRequest>((Func<CheatCompleteBountyRequest>) (() => new CheatCompleteBountyRequest()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int BountyIDFieldNumber = 2;
  private int bountyID_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatCompleteBountyRequest> Parser
  {
    get => CheatCompleteBountyRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[65];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatCompleteBountyRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatCompleteBountyRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatCompleteBountyRequest(CheatCompleteBountyRequest other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.bountyID_ = other.bountyID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatCompleteBountyRequest Clone() => new CheatCompleteBountyRequest(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public int BountyID
  {
    get => this.bountyID_;
    set => this.bountyID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatCompleteBountyRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatCompleteBountyRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.BountyID == other.BountyID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.EventID != 0)
    {
      int num2 = hashCode1;
      num1 = this.EventID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.BountyID != 0)
    {
      int num3 = hashCode1;
      num1 = this.BountyID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    if (this.BountyID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.BountyID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.EventID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    if (this.BountyID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BountyID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatCompleteBountyRequest other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.BountyID != 0)
      this.BountyID = other.BountyID;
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
          this.EventID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.BountyID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

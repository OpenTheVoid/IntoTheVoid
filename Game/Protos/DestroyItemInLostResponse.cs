// Decompiled with JetBrains decompiler
// Type: Protos.DestroyItemInLostResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class DestroyItemInLostResponse : 
  IMessage<DestroyItemInLostResponse>,
  IMessage,
  IEquatable<DestroyItemInLostResponse>,
  IDeepCloneable<DestroyItemInLostResponse>
{
  private static readonly MessageParser<DestroyItemInLostResponse> _parser = new MessageParser<DestroyItemInLostResponse>((Func<DestroyItemInLostResponse>) (() => new DestroyItemInLostResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDFieldNumber = 1;
  private int itemID_;
  public const int LastAmountFieldNumber = 2;
  private int lastAmount_;

  [DebuggerNonUserCode]
  public static MessageParser<DestroyItemInLostResponse> Parser
  {
    get => DestroyItemInLostResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes[16 /*0x10*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => DestroyItemInLostResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public DestroyItemInLostResponse()
  {
  }

  [DebuggerNonUserCode]
  public DestroyItemInLostResponse(DestroyItemInLostResponse other)
    : this()
  {
    this.itemID_ = other.itemID_;
    this.lastAmount_ = other.lastAmount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public DestroyItemInLostResponse Clone() => new DestroyItemInLostResponse(this);

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int LastAmount
  {
    get => this.lastAmount_;
    set => this.lastAmount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as DestroyItemInLostResponse);

  [DebuggerNonUserCode]
  public bool Equals(DestroyItemInLostResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemID == other.ItemID && this.LastAmount == other.LastAmount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ItemID != 0)
    {
      int num2 = hashCode1;
      num1 = this.ItemID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.LastAmount != 0)
    {
      int num3 = hashCode1;
      num1 = this.LastAmount;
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
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemID);
    }
    if (this.LastAmount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.LastAmount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.LastAmount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LastAmount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(DestroyItemInLostResponse other)
  {
    if (other == null)
      return;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.LastAmount != 0)
      this.LastAmount = other.LastAmount;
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
          this.ItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.LastAmount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

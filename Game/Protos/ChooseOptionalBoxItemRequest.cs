// Decompiled with JetBrains decompiler
// Type: Protos.ChooseOptionalBoxItemRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ChooseOptionalBoxItemRequest : 
  IMessage<ChooseOptionalBoxItemRequest>,
  IMessage,
  IEquatable<ChooseOptionalBoxItemRequest>,
  IDeepCloneable<ChooseOptionalBoxItemRequest>
{
  private static readonly MessageParser<ChooseOptionalBoxItemRequest> _parser = new MessageParser<ChooseOptionalBoxItemRequest>((Func<ChooseOptionalBoxItemRequest>) (() => new ChooseOptionalBoxItemRequest()));
  private UnknownFieldSet _unknownFields;
  public const int OptionalBoxItemIDFieldNumber = 1;
  private int optionalBoxItemID_;
  public const int ChosenItemIDFieldNumber = 2;
  private int chosenItemID_;
  public const int OpenAmountFieldNumber = 3;
  private int openAmount_;

  [DebuggerNonUserCode]
  public static MessageParser<ChooseOptionalBoxItemRequest> Parser
  {
    get => ChooseOptionalBoxItemRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChooseOptionalBoxItemRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChooseOptionalBoxItemRequest()
  {
  }

  [DebuggerNonUserCode]
  public ChooseOptionalBoxItemRequest(ChooseOptionalBoxItemRequest other)
    : this()
  {
    this.optionalBoxItemID_ = other.optionalBoxItemID_;
    this.chosenItemID_ = other.chosenItemID_;
    this.openAmount_ = other.openAmount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChooseOptionalBoxItemRequest Clone() => new ChooseOptionalBoxItemRequest(this);

  [DebuggerNonUserCode]
  public int OptionalBoxItemID
  {
    get => this.optionalBoxItemID_;
    set => this.optionalBoxItemID_ = value;
  }

  [DebuggerNonUserCode]
  public int ChosenItemID
  {
    get => this.chosenItemID_;
    set => this.chosenItemID_ = value;
  }

  [DebuggerNonUserCode]
  public int OpenAmount
  {
    get => this.openAmount_;
    set => this.openAmount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChooseOptionalBoxItemRequest);

  [DebuggerNonUserCode]
  public bool Equals(ChooseOptionalBoxItemRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.OptionalBoxItemID == other.OptionalBoxItemID && this.ChosenItemID == other.ChosenItemID && this.OpenAmount == other.OpenAmount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.OptionalBoxItemID != 0)
    {
      int num2 = hashCode1;
      num1 = this.OptionalBoxItemID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ChosenItemID != 0)
    {
      int num3 = hashCode1;
      num1 = this.ChosenItemID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.OpenAmount != 0)
    {
      int num4 = hashCode1;
      num1 = this.OpenAmount;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.OptionalBoxItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.OptionalBoxItemID);
    }
    if (this.ChosenItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ChosenItemID);
    }
    if (this.OpenAmount != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.OpenAmount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.OptionalBoxItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.OptionalBoxItemID);
    if (this.ChosenItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ChosenItemID);
    if (this.OpenAmount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.OpenAmount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChooseOptionalBoxItemRequest other)
  {
    if (other == null)
      return;
    if (other.OptionalBoxItemID != 0)
      this.OptionalBoxItemID = other.OptionalBoxItemID;
    if (other.ChosenItemID != 0)
      this.ChosenItemID = other.ChosenItemID;
    if (other.OpenAmount != 0)
      this.OpenAmount = other.OpenAmount;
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
          this.OptionalBoxItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ChosenItemID = input.ReadInt32();
          continue;
        case 24:
          this.OpenAmount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

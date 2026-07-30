// Decompiled with JetBrains decompiler
// Type: Protos.ReactorMaterialChangeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReactorMaterialChangeRequest : 
  IMessage<ReactorMaterialChangeRequest>,
  IMessage,
  IEquatable<ReactorMaterialChangeRequest>,
  IDeepCloneable<ReactorMaterialChangeRequest>
{
  private static readonly MessageParser<ReactorMaterialChangeRequest> _parser = new MessageParser<ReactorMaterialChangeRequest>((Func<ReactorMaterialChangeRequest>) (() => new ReactorMaterialChangeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ReactorSlotFieldNumber = 1;
  private int reactorSlot_;
  public const int MaterialIDFieldNumber = 2;
  private int materialID_;

  [DebuggerNonUserCode]
  public static MessageParser<ReactorMaterialChangeRequest> Parser
  {
    get => ReactorMaterialChangeRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ReactorReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReactorMaterialChangeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReactorMaterialChangeRequest()
  {
  }

  [DebuggerNonUserCode]
  public ReactorMaterialChangeRequest(ReactorMaterialChangeRequest other)
    : this()
  {
    this.reactorSlot_ = other.reactorSlot_;
    this.materialID_ = other.materialID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReactorMaterialChangeRequest Clone() => new ReactorMaterialChangeRequest(this);

  [DebuggerNonUserCode]
  public int ReactorSlot
  {
    get => this.reactorSlot_;
    set => this.reactorSlot_ = value;
  }

  [DebuggerNonUserCode]
  public int MaterialID
  {
    get => this.materialID_;
    set => this.materialID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReactorMaterialChangeRequest);

  [DebuggerNonUserCode]
  public bool Equals(ReactorMaterialChangeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ReactorSlot == other.ReactorSlot && this.MaterialID == other.MaterialID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ReactorSlot != 0)
    {
      int num2 = hashCode1;
      num1 = this.ReactorSlot;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.MaterialID != 0)
    {
      int num3 = hashCode1;
      num1 = this.MaterialID;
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
    if (this.ReactorSlot != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ReactorSlot);
    }
    if (this.MaterialID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.MaterialID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ReactorSlot != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ReactorSlot);
    if (this.MaterialID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MaterialID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReactorMaterialChangeRequest other)
  {
    if (other == null)
      return;
    if (other.ReactorSlot != 0)
      this.ReactorSlot = other.ReactorSlot;
    if (other.MaterialID != 0)
      this.MaterialID = other.MaterialID;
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
          this.ReactorSlot = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.MaterialID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

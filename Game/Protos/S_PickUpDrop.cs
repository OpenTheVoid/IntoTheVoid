// Decompiled with JetBrains decompiler
// Type: Protos.S_PickUpDrop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_PickUpDrop : 
  IMessage<S_PickUpDrop>,
  IMessage,
  IEquatable<S_PickUpDrop>,
  IDeepCloneable<S_PickUpDrop>
{
  private static readonly MessageParser<S_PickUpDrop> _parser = new MessageParser<S_PickUpDrop>((Func<S_PickUpDrop>) (() => new S_PickUpDrop()));
  private UnknownFieldSet _unknownFields;
  public const int NetIdFieldNumber = 1;
  private int netId_;
  public const int ItemIdFieldNumber = 2;
  private int itemId_;
  public const int ItemNumFieldNumber = 3;
  private int itemNum_;

  [DebuggerNonUserCode]
  public static MessageParser<S_PickUpDrop> Parser => S_PickUpDrop._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[67];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_PickUpDrop.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_PickUpDrop()
  {
  }

  [DebuggerNonUserCode]
  public S_PickUpDrop(S_PickUpDrop other)
    : this()
  {
    this.netId_ = other.netId_;
    this.itemId_ = other.itemId_;
    this.itemNum_ = other.itemNum_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_PickUpDrop Clone() => new S_PickUpDrop(this);

  [DebuggerNonUserCode]
  public int NetId
  {
    get => this.netId_;
    set => this.netId_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemId
  {
    get => this.itemId_;
    set => this.itemId_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemNum
  {
    get => this.itemNum_;
    set => this.itemNum_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_PickUpDrop);

  [DebuggerNonUserCode]
  public bool Equals(S_PickUpDrop other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetId == other.NetId && this.ItemId == other.ItemId && this.ItemNum == other.ItemNum && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NetId != 0)
    {
      int num2 = hashCode1;
      num1 = this.NetId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ItemId != 0)
    {
      int num3 = hashCode1;
      num1 = this.ItemId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.ItemNum != 0)
    {
      int num4 = hashCode1;
      num1 = this.ItemNum;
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
    if (this.NetId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetId);
    }
    if (this.ItemId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemId);
    }
    if (this.ItemNum != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.ItemNum);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetId);
    if (this.ItemId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemId);
    if (this.ItemNum != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemNum);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_PickUpDrop other)
  {
    if (other == null)
      return;
    if (other.NetId != 0)
      this.NetId = other.NetId;
    if (other.ItemId != 0)
      this.ItemId = other.ItemId;
    if (other.ItemNum != 0)
      this.ItemNum = other.ItemNum;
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
          this.NetId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ItemId = input.ReadInt32();
          continue;
        case 24:
          this.ItemNum = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.ItemTotalCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ItemTotalCount : 
  IMessage<ItemTotalCount>,
  IMessage,
  IEquatable<ItemTotalCount>,
  IDeepCloneable<ItemTotalCount>
{
  private static readonly MessageParser<ItemTotalCount> _parser = new MessageParser<ItemTotalCount>((Func<ItemTotalCount>) (() => new ItemTotalCount()));
  private UnknownFieldSet _unknownFields;
  public const int ItemCategoryFieldNumber = 1;
  private int itemCategory_;
  public const int TotalCountFieldNumber = 2;
  private int totalCount_;

  [DebuggerNonUserCode]
  public static MessageParser<ItemTotalCount> Parser => ItemTotalCount._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[118];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ItemTotalCount.Descriptor;
  }

  [DebuggerNonUserCode]
  public ItemTotalCount()
  {
  }

  [DebuggerNonUserCode]
  public ItemTotalCount(ItemTotalCount other)
    : this()
  {
    this.itemCategory_ = other.itemCategory_;
    this.totalCount_ = other.totalCount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ItemTotalCount Clone() => new ItemTotalCount(this);

  [DebuggerNonUserCode]
  public int ItemCategory
  {
    get => this.itemCategory_;
    set => this.itemCategory_ = value;
  }

  [DebuggerNonUserCode]
  public int TotalCount
  {
    get => this.totalCount_;
    set => this.totalCount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ItemTotalCount);

  [DebuggerNonUserCode]
  public bool Equals(ItemTotalCount other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemCategory == other.ItemCategory && this.TotalCount == other.TotalCount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ItemCategory != 0)
    {
      int num2 = hashCode1;
      num1 = this.ItemCategory;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.TotalCount != 0)
    {
      int num3 = hashCode1;
      num1 = this.TotalCount;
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
    if (this.ItemCategory != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemCategory);
    }
    if (this.TotalCount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.TotalCount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemCategory != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemCategory);
    if (this.TotalCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TotalCount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ItemTotalCount other)
  {
    if (other == null)
      return;
    if (other.ItemCategory != 0)
      this.ItemCategory = other.ItemCategory;
    if (other.TotalCount != 0)
      this.TotalCount = other.TotalCount;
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
          this.ItemCategory = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.TotalCount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

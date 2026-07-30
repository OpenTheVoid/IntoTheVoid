// Decompiled with JetBrains decompiler
// Type: Protos.LockItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class LockItem : 
  IMessage<LockItem>,
  IMessage,
  IEquatable<LockItem>,
  IDeepCloneable<LockItem>
{
  private static readonly MessageParser<LockItem> _parser = new MessageParser<LockItem>((Func<LockItem>) (() => new LockItem()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int LockFieldNumber = 3;
  private bool lock_;

  [DebuggerNonUserCode]
  public static MessageParser<LockItem> Parser => LockItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[80 /*0x50*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LockItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public LockItem()
  {
  }

  [DebuggerNonUserCode]
  public LockItem(LockItem other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.itemID_ = other.itemID_;
    this.lock_ = other.lock_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LockItem Clone() => new LockItem(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public bool Lock
  {
    get => this.lock_;
    set => this.lock_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LockItem);

  [DebuggerNonUserCode]
  public bool Equals(LockItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.ItemID == other.ItemID && this.Lock == other.Lock && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.SeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.SeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ItemID != 0)
    {
      int num3 = hashCode1;
      num1 = this.ItemID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Lock)
      hashCode1 ^= this.Lock.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemID);
    }
    if (this.Lock)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.Lock);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.Lock)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LockItem other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.Lock)
      this.Lock = other.Lock;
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
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ItemID = input.ReadInt32();
          continue;
        case 24:
          this.Lock = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

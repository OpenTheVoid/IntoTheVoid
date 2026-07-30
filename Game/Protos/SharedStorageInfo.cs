// Decompiled with JetBrains decompiler
// Type: Protos.SharedStorageInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SharedStorageInfo : 
  IMessage<SharedStorageInfo>,
  IMessage,
  IEquatable<SharedStorageInfo>,
  IDeepCloneable<SharedStorageInfo>
{
  private static readonly MessageParser<SharedStorageInfo> _parser = new MessageParser<SharedStorageInfo>((Func<SharedStorageInfo>) (() => new SharedStorageInfo()));
  private UnknownFieldSet _unknownFields;
  public const int StorageIDFieldNumber = 1;
  private int storageID_;
  public const int BuyCountFieldNumber = 2;
  private int buyCount_;

  [DebuggerNonUserCode]
  public static MessageParser<SharedStorageInfo> Parser => SharedStorageInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SharedStorageInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SharedStorageInfo()
  {
  }

  [DebuggerNonUserCode]
  public SharedStorageInfo(SharedStorageInfo other)
    : this()
  {
    this.storageID_ = other.storageID_;
    this.buyCount_ = other.buyCount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SharedStorageInfo Clone() => new SharedStorageInfo(this);

  [DebuggerNonUserCode]
  public int StorageID
  {
    get => this.storageID_;
    set => this.storageID_ = value;
  }

  [DebuggerNonUserCode]
  public int BuyCount
  {
    get => this.buyCount_;
    set => this.buyCount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SharedStorageInfo);

  [DebuggerNonUserCode]
  public bool Equals(SharedStorageInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.StorageID == other.StorageID && this.BuyCount == other.BuyCount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.StorageID != 0)
    {
      int num2 = hashCode1;
      num1 = this.StorageID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.BuyCount != 0)
    {
      int num3 = hashCode1;
      num1 = this.BuyCount;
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
    if (this.StorageID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.StorageID);
    }
    if (this.BuyCount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.BuyCount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.StorageID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StorageID);
    if (this.BuyCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BuyCount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SharedStorageInfo other)
  {
    if (other == null)
      return;
    if (other.StorageID != 0)
      this.StorageID = other.StorageID;
    if (other.BuyCount != 0)
      this.BuyCount = other.BuyCount;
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
          this.StorageID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.BuyCount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

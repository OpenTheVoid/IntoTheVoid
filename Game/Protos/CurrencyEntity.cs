// Decompiled with JetBrains decompiler
// Type: Protos.CurrencyEntity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CurrencyEntity : 
  IMessage<CurrencyEntity>,
  IMessage,
  IEquatable<CurrencyEntity>,
  IDeepCloneable<CurrencyEntity>
{
  private static readonly MessageParser<CurrencyEntity> _parser = new MessageParser<CurrencyEntity>((Func<CurrencyEntity>) (() => new CurrencyEntity()));
  private UnknownFieldSet _unknownFields;
  public const int CurrencyTypeFieldNumber = 1;
  private int currencyType_;
  public const int CountFieldNumber = 2;
  private int count_;

  [DebuggerNonUserCode]
  public static MessageParser<CurrencyEntity> Parser => CurrencyEntity._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CurrencyEntity.Descriptor;
  }

  [DebuggerNonUserCode]
  public CurrencyEntity()
  {
  }

  [DebuggerNonUserCode]
  public CurrencyEntity(CurrencyEntity other)
    : this()
  {
    this.currencyType_ = other.currencyType_;
    this.count_ = other.count_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CurrencyEntity Clone() => new CurrencyEntity(this);

  [DebuggerNonUserCode]
  public int CurrencyType
  {
    get => this.currencyType_;
    set => this.currencyType_ = value;
  }

  [DebuggerNonUserCode]
  public int Count
  {
    get => this.count_;
    set => this.count_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CurrencyEntity);

  [DebuggerNonUserCode]
  public bool Equals(CurrencyEntity other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CurrencyType == other.CurrencyType && this.Count == other.Count && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CurrencyType != 0)
    {
      int num2 = hashCode1;
      num1 = this.CurrencyType;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Count != 0)
    {
      int num3 = hashCode1;
      num1 = this.Count;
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
    if (this.CurrencyType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CurrencyType);
    }
    if (this.Count != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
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
    if (this.CurrencyType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CurrencyType);
    if (this.Count != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Count);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CurrencyEntity other)
  {
    if (other == null)
      return;
    if (other.CurrencyType != 0)
      this.CurrencyType = other.CurrencyType;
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
      switch (num)
      {
        case 8:
          this.CurrencyType = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Count = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

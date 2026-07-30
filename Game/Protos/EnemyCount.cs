// Decompiled with JetBrains decompiler
// Type: Protos.EnemyCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EnemyCount : 
  IMessage<EnemyCount>,
  IMessage,
  IEquatable<EnemyCount>,
  IDeepCloneable<EnemyCount>
{
  private static readonly MessageParser<EnemyCount> _parser = new MessageParser<EnemyCount>((Func<EnemyCount>) (() => new EnemyCount()));
  private UnknownFieldSet _unknownFields;
  public const int EnemyIDFieldNumber = 1;
  private int enemyID_;
  public const int AmountFieldNumber = 2;
  private int amount_;

  [DebuggerNonUserCode]
  public static MessageParser<EnemyCount> Parser => EnemyCount._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[50];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EnemyCount.Descriptor;
  }

  [DebuggerNonUserCode]
  public EnemyCount()
  {
  }

  [DebuggerNonUserCode]
  public EnemyCount(EnemyCount other)
    : this()
  {
    this.enemyID_ = other.enemyID_;
    this.amount_ = other.amount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EnemyCount Clone() => new EnemyCount(this);

  [DebuggerNonUserCode]
  public int EnemyID
  {
    get => this.enemyID_;
    set => this.enemyID_ = value;
  }

  [DebuggerNonUserCode]
  public int Amount
  {
    get => this.amount_;
    set => this.amount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EnemyCount);

  [DebuggerNonUserCode]
  public bool Equals(EnemyCount other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EnemyID == other.EnemyID && this.Amount == other.Amount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.EnemyID != 0)
    {
      int num2 = hashCode1;
      num1 = this.EnemyID;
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
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EnemyID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EnemyID);
    }
    if (this.Amount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Amount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.EnemyID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EnemyID);
    if (this.Amount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Amount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EnemyCount other)
  {
    if (other == null)
      return;
    if (other.EnemyID != 0)
      this.EnemyID = other.EnemyID;
    if (other.Amount != 0)
      this.Amount = other.Amount;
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
          this.EnemyID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Amount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.S_UnitDead
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_UnitDead : 
  IMessage<S_UnitDead>,
  IMessage,
  IEquatable<S_UnitDead>,
  IDeepCloneable<S_UnitDead>
{
  private static readonly MessageParser<S_UnitDead> _parser = new MessageParser<S_UnitDead>((Func<S_UnitDead>) (() => new S_UnitDead()));
  private UnknownFieldSet _unknownFields;
  public const int NetIdFieldNumber = 1;
  private int netId_;
  public const int KillerFieldNumber = 2;
  private int killer_;

  [DebuggerNonUserCode]
  public static MessageParser<S_UnitDead> Parser => S_UnitDead._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[72];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_UnitDead.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_UnitDead()
  {
  }

  [DebuggerNonUserCode]
  public S_UnitDead(S_UnitDead other)
    : this()
  {
    this.netId_ = other.netId_;
    this.killer_ = other.killer_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_UnitDead Clone() => new S_UnitDead(this);

  [DebuggerNonUserCode]
  public int NetId
  {
    get => this.netId_;
    set => this.netId_ = value;
  }

  [DebuggerNonUserCode]
  public int Killer
  {
    get => this.killer_;
    set => this.killer_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_UnitDead);

  [DebuggerNonUserCode]
  public bool Equals(S_UnitDead other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetId == other.NetId && this.Killer == other.Killer && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.Killer != 0)
    {
      int num3 = hashCode1;
      num1 = this.Killer;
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
    if (this.NetId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetId);
    }
    if (this.Killer != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Killer);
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
    if (this.Killer != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Killer);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_UnitDead other)
  {
    if (other == null)
      return;
    if (other.NetId != 0)
      this.NetId = other.NetId;
    if (other.Killer != 0)
      this.Killer = other.Killer;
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
          this.Killer = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

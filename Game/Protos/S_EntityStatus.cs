// Decompiled with JetBrains decompiler
// Type: Protos.S_EntityStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_EntityStatus : 
  IMessage<S_EntityStatus>,
  IMessage,
  IEquatable<S_EntityStatus>,
  IDeepCloneable<S_EntityStatus>
{
  private static readonly MessageParser<S_EntityStatus> _parser = new MessageParser<S_EntityStatus>((Func<S_EntityStatus>) (() => new S_EntityStatus()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int HpFieldNumber = 2;
  private int hp_;
  public const int MaxHpFieldNumber = 3;
  private int maxHp_;
  public const int MpFieldNumber = 4;
  private int mp_;
  public const int AttachPointHpFieldNumber = 5;
  private static readonly MapField<int, int>.Codec _map_attachPointHp_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 42U);
  private readonly MapField<int, int> attachPointHp_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<S_EntityStatus> Parser => S_EntityStatus._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[12];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_EntityStatus.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_EntityStatus()
  {
  }

  [DebuggerNonUserCode]
  public S_EntityStatus(S_EntityStatus other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.hp_ = other.hp_;
    this.maxHp_ = other.maxHp_;
    this.mp_ = other.mp_;
    this.attachPointHp_ = other.attachPointHp_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_EntityStatus Clone() => new S_EntityStatus(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int Hp
  {
    get => this.hp_;
    set => this.hp_ = value;
  }

  [DebuggerNonUserCode]
  public int MaxHp
  {
    get => this.maxHp_;
    set => this.maxHp_ = value;
  }

  [DebuggerNonUserCode]
  public int Mp
  {
    get => this.mp_;
    set => this.mp_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> AttachPointHp => this.attachPointHp_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_EntityStatus);

  [DebuggerNonUserCode]
  public bool Equals(S_EntityStatus other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.Hp == other.Hp && this.MaxHp == other.MaxHp && this.Mp == other.Mp && this.AttachPointHp.Equals(other.AttachPointHp) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.NetworkedId != 0)
    {
      int num3 = num1;
      num2 = this.NetworkedId;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.Hp != 0)
    {
      int num4 = num1;
      num2 = this.Hp;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.MaxHp != 0)
    {
      int num5 = num1;
      num2 = this.MaxHp;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    if (this.Mp != 0)
    {
      int num6 = num1;
      num2 = this.Mp;
      int hashCode = num2.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.AttachPointHp.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this.Hp != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Hp);
    }
    if (this.MaxHp != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.MaxHp);
    }
    if (this.Mp != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Mp);
    }
    this.attachPointHp_.WriteTo(output, S_EntityStatus._map_attachPointHp_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.NetworkedId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.Hp != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Hp);
    if (this.MaxHp != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.MaxHp);
    if (this.Mp != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Mp);
    int size = num + this.attachPointHp_.CalculateSize(S_EntityStatus._map_attachPointHp_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_EntityStatus other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.Hp != 0)
      this.Hp = other.Hp;
    if (other.MaxHp != 0)
      this.MaxHp = other.MaxHp;
    if (other.Mp != 0)
      this.Mp = other.Mp;
    this.attachPointHp_.Add((IDictionary<int, int>) other.attachPointHp_);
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
          this.NetworkedId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Hp = input.ReadInt32();
          continue;
        case 24:
          this.MaxHp = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Mp = input.ReadInt32();
          continue;
        case 42:
          this.attachPointHp_.AddEntriesFrom(input, S_EntityStatus._map_attachPointHp_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

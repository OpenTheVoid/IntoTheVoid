// Decompiled with JetBrains decompiler
// Type: Protos.BoostType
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

public sealed class BoostType : 
  IMessage<BoostType>,
  IMessage,
  IEquatable<BoostType>,
  IDeepCloneable<BoostType>
{
  private static readonly MessageParser<BoostType> _parser = new MessageParser<BoostType>((Func<BoostType>) (() => new BoostType()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private int type_;
  public const int BoostSystemsFieldNumber = 2;
  private static readonly FieldCodec<BoostSystem> _repeated_boostSystems_codec = FieldCodec.ForMessage<BoostSystem>(18U, BoostSystem.Parser);
  private readonly RepeatedField<BoostSystem> boostSystems_ = new RepeatedField<BoostSystem>();
  public const int BoostValFieldNumber = 3;
  private int boostVal_;

  [DebuggerNonUserCode]
  public static MessageParser<BoostType> Parser => BoostType._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BoostType.Descriptor;
  }

  [DebuggerNonUserCode]
  public BoostType()
  {
  }

  [DebuggerNonUserCode]
  public BoostType(BoostType other)
    : this()
  {
    this.type_ = other.type_;
    this.boostSystems_ = other.boostSystems_.Clone();
    this.boostVal_ = other.boostVal_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BoostType Clone() => new BoostType(this);

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BoostSystem> BoostSystems => this.boostSystems_;

  [DebuggerNonUserCode]
  public int BoostVal
  {
    get => this.boostVal_;
    set => this.boostVal_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BoostType);

  [DebuggerNonUserCode]
  public bool Equals(BoostType other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && this.boostSystems_.Equals(other.boostSystems_) && this.BoostVal == other.BoostVal && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.Type != 0)
    {
      int num3 = num1;
      num2 = this.Type;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.boostSystems_.GetHashCode();
    if (this.BoostVal != 0)
    {
      int num4 = hashCode1;
      num2 = this.BoostVal;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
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
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Type);
    }
    this.boostSystems_.WriteTo(output, BoostType._repeated_boostSystems_codec);
    if (this.BoostVal != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.BoostVal);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.Type != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    int size = num + this.boostSystems_.CalculateSize(BoostType._repeated_boostSystems_codec);
    if (this.BoostVal != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BoostVal);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BoostType other)
  {
    if (other == null)
      return;
    if (other.Type != 0)
      this.Type = other.Type;
    this.boostSystems_.Add((IEnumerable<BoostSystem>) other.boostSystems_);
    if (other.BoostVal != 0)
      this.BoostVal = other.BoostVal;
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
          this.Type = input.ReadInt32();
          continue;
        case 18:
          this.boostSystems_.AddEntriesFrom(input, BoostType._repeated_boostSystems_codec);
          continue;
        case 24:
          this.BoostVal = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.CS_Damage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_Damage : 
  IMessage<CS_Damage>,
  IMessage,
  IEquatable<CS_Damage>,
  IDeepCloneable<CS_Damage>
{
  private static readonly MessageParser<CS_Damage> _parser = new MessageParser<CS_Damage>((Func<CS_Damage>) (() => new CS_Damage()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int DamageFieldNumber = 2;
  private int damage_;
  public const int PosFieldNumber = 3;
  private v3 pos_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_Damage> Parser => CS_Damage._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[28];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_Damage.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_Damage()
  {
  }

  [DebuggerNonUserCode]
  public CS_Damage(CS_Damage other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.damage_ = other.damage_;
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (v3) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_Damage Clone() => new CS_Damage(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int Damage
  {
    get => this.damage_;
    set => this.damage_ = value;
  }

  [DebuggerNonUserCode]
  public v3 Pos
  {
    get => this.pos_;
    set => this.pos_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_Damage);

  [DebuggerNonUserCode]
  public bool Equals(CS_Damage other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.Damage == other.Damage && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NetworkedId != 0)
    {
      int num2 = hashCode1;
      num1 = this.NetworkedId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Damage != 0)
    {
      int num3 = hashCode1;
      num1 = this.Damage;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.pos_ != null)
      hashCode1 ^= this.Pos.GetHashCode();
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
    if (this.Damage != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Damage);
    }
    if (this.pos_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Pos);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.Damage != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Damage);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_Damage other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.Damage != 0)
      this.Damage = other.Damage;
    if (other.pos_ != null)
    {
      if (this.pos_ == null)
        this.Pos = new v3();
      this.Pos.MergeFrom(other.Pos);
    }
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
          this.Damage = input.ReadInt32();
          continue;
        case 26:
          if (this.pos_ == null)
            this.Pos = new v3();
          input.ReadMessage((IMessage) this.Pos);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

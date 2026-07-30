// Decompiled with JetBrains decompiler
// Type: Protos.AccompanyExpInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class AccompanyExpInfo : 
  IMessage<AccompanyExpInfo>,
  IMessage,
  IEquatable<AccompanyExpInfo>,
  IDeepCloneable<AccompanyExpInfo>
{
  private static readonly MessageParser<AccompanyExpInfo> _parser = new MessageParser<AccompanyExpInfo>((Func<AccompanyExpInfo>) (() => new AccompanyExpInfo()));
  private UnknownFieldSet _unknownFields;
  public const int MemberTypeFieldNumber = 1;
  private int memberType_;
  public const int IdentityIDFieldNumber = 2;
  private int identityID_;
  public const int GainExpFieldNumber = 3;
  private int gainExp_;

  [DebuggerNonUserCode]
  public static MessageParser<AccompanyExpInfo> Parser => AccompanyExpInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[48 /*0x30*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AccompanyExpInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public AccompanyExpInfo()
  {
  }

  [DebuggerNonUserCode]
  public AccompanyExpInfo(AccompanyExpInfo other)
    : this()
  {
    this.memberType_ = other.memberType_;
    this.identityID_ = other.identityID_;
    this.gainExp_ = other.gainExp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AccompanyExpInfo Clone() => new AccompanyExpInfo(this);

  [DebuggerNonUserCode]
  public int MemberType
  {
    get => this.memberType_;
    set => this.memberType_ = value;
  }

  [DebuggerNonUserCode]
  public int IdentityID
  {
    get => this.identityID_;
    set => this.identityID_ = value;
  }

  [DebuggerNonUserCode]
  public int GainExp
  {
    get => this.gainExp_;
    set => this.gainExp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AccompanyExpInfo);

  [DebuggerNonUserCode]
  public bool Equals(AccompanyExpInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MemberType == other.MemberType && this.IdentityID == other.IdentityID && this.GainExp == other.GainExp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.MemberType != 0)
    {
      int num2 = hashCode1;
      num1 = this.MemberType;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.IdentityID != 0)
    {
      int num3 = hashCode1;
      num1 = this.IdentityID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.GainExp != 0)
    {
      int num4 = hashCode1;
      num1 = this.GainExp;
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
    if (this.MemberType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.MemberType);
    }
    if (this.IdentityID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.IdentityID);
    }
    if (this.GainExp != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.GainExp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MemberType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MemberType);
    if (this.IdentityID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.IdentityID);
    if (this.GainExp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GainExp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AccompanyExpInfo other)
  {
    if (other == null)
      return;
    if (other.MemberType != 0)
      this.MemberType = other.MemberType;
    if (other.IdentityID != 0)
      this.IdentityID = other.IdentityID;
    if (other.GainExp != 0)
      this.GainExp = other.GainExp;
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
          this.MemberType = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.IdentityID = input.ReadInt32();
          continue;
        case 24:
          this.GainExp = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.ReputationInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReputationInfo : 
  IMessage<ReputationInfo>,
  IMessage,
  IEquatable<ReputationInfo>,
  IDeepCloneable<ReputationInfo>
{
  private static readonly MessageParser<ReputationInfo> _parser = new MessageParser<ReputationInfo>((Func<ReputationInfo>) (() => new ReputationInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ReputationTypeFieldNumber = 1;
  private int reputationType_;
  public const int ReputationLvFieldNumber = 2;
  private int reputationLv_;

  [DebuggerNonUserCode]
  public static MessageParser<ReputationInfo> Parser => ReputationInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[14];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReputationInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReputationInfo()
  {
  }

  [DebuggerNonUserCode]
  public ReputationInfo(ReputationInfo other)
    : this()
  {
    this.reputationType_ = other.reputationType_;
    this.reputationLv_ = other.reputationLv_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReputationInfo Clone() => new ReputationInfo(this);

  [DebuggerNonUserCode]
  public int ReputationType
  {
    get => this.reputationType_;
    set => this.reputationType_ = value;
  }

  [DebuggerNonUserCode]
  public int ReputationLv
  {
    get => this.reputationLv_;
    set => this.reputationLv_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReputationInfo);

  [DebuggerNonUserCode]
  public bool Equals(ReputationInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ReputationType == other.ReputationType && this.ReputationLv == other.ReputationLv && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ReputationType != 0)
    {
      int num2 = hashCode1;
      num1 = this.ReputationType;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ReputationLv != 0)
    {
      int num3 = hashCode1;
      num1 = this.ReputationLv;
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
    if (this.ReputationType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ReputationType);
    }
    if (this.ReputationLv != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ReputationLv);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ReputationType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ReputationType);
    if (this.ReputationLv != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ReputationLv);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReputationInfo other)
  {
    if (other == null)
      return;
    if (other.ReputationType != 0)
      this.ReputationType = other.ReputationType;
    if (other.ReputationLv != 0)
      this.ReputationLv = other.ReputationLv;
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
          this.ReputationType = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ReputationLv = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

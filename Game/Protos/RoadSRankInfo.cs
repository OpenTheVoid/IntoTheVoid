// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RoadSRankInfo : 
  IMessage<RoadSRankInfo>,
  IMessage,
  IEquatable<RoadSRankInfo>,
  IDeepCloneable<RoadSRankInfo>
{
  private static readonly MessageParser<RoadSRankInfo> _parser = new MessageParser<RoadSRankInfo>((Func<RoadSRankInfo>) (() => new RoadSRankInfo()));
  private UnknownFieldSet _unknownFields;
  public const int RankFieldNumber = 1;
  private int rank_;
  public const int ExpFieldNumber = 2;
  private int exp_;

  [DebuggerNonUserCode]
  public static MessageParser<RoadSRankInfo> Parser => RoadSRankInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoadSRankInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoadSRankInfo()
  {
  }

  [DebuggerNonUserCode]
  public RoadSRankInfo(RoadSRankInfo other)
    : this()
  {
    this.rank_ = other.rank_;
    this.exp_ = other.exp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoadSRankInfo Clone() => new RoadSRankInfo(this);

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public int Exp
  {
    get => this.exp_;
    set => this.exp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoadSRankInfo);

  [DebuggerNonUserCode]
  public bool Equals(RoadSRankInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Rank == other.Rank && this.Exp == other.Exp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.Rank != 0)
    {
      int num2 = hashCode1;
      num1 = this.Rank;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Exp != 0)
    {
      int num3 = hashCode1;
      num1 = this.Exp;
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
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Rank);
    }
    if (this.Exp != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Exp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Rank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    if (this.Exp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Exp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoadSRankInfo other)
  {
    if (other == null)
      return;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    if (other.Exp != 0)
      this.Exp = other.Exp;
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
          this.Rank = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Exp = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

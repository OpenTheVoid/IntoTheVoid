// Decompiled with JetBrains decompiler
// Type: Protos.BattlePassRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BattlePassRewardRequest : 
  IMessage<BattlePassRewardRequest>,
  IMessage,
  IEquatable<BattlePassRewardRequest>,
  IDeepCloneable<BattlePassRewardRequest>
{
  private static readonly MessageParser<BattlePassRewardRequest> _parser = new MessageParser<BattlePassRewardRequest>((Func<BattlePassRewardRequest>) (() => new BattlePassRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ClaimAllFieldNumber = 1;
  private bool claimAll_;
  public const int RankFieldNumber = 2;
  private int rank_;
  public const int PremierFieldNumber = 3;
  private bool premier_;

  [DebuggerNonUserCode]
  public static MessageParser<BattlePassRewardRequest> Parser => BattlePassRewardRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[13];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattlePassRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattlePassRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public BattlePassRewardRequest(BattlePassRewardRequest other)
    : this()
  {
    this.claimAll_ = other.claimAll_;
    this.rank_ = other.rank_;
    this.premier_ = other.premier_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattlePassRewardRequest Clone() => new BattlePassRewardRequest(this);

  [DebuggerNonUserCode]
  public bool ClaimAll
  {
    get => this.claimAll_;
    set => this.claimAll_ = value;
  }

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public bool Premier
  {
    get => this.premier_;
    set => this.premier_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattlePassRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(BattlePassRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ClaimAll == other.ClaimAll && this.Rank == other.Rank && this.Premier == other.Premier && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    bool flag;
    if (this.ClaimAll)
    {
      int num = hashCode1;
      flag = this.ClaimAll;
      int hashCode2 = flag.GetHashCode();
      hashCode1 = num ^ hashCode2;
    }
    if (this.Rank != 0)
      hashCode1 ^= this.Rank.GetHashCode();
    if (this.Premier)
    {
      int num = hashCode1;
      flag = this.Premier;
      int hashCode3 = flag.GetHashCode();
      hashCode1 = num ^ hashCode3;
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
    if (this.ClaimAll)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.ClaimAll);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Rank);
    }
    if (this.Premier)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.Premier);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ClaimAll)
      size += 2;
    if (this.Rank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    if (this.Premier)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattlePassRewardRequest other)
  {
    if (other == null)
      return;
    if (other.ClaimAll)
      this.ClaimAll = other.ClaimAll;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    if (other.Premier)
      this.Premier = other.Premier;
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
          this.ClaimAll = input.ReadBool();
          continue;
        case 16 /*0x10*/:
          this.Rank = input.ReadInt32();
          continue;
        case 24:
          this.Premier = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

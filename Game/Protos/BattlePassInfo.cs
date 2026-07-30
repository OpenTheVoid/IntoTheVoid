// Decompiled with JetBrains decompiler
// Type: Protos.BattlePassInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BattlePassInfo : 
  IMessage<BattlePassInfo>,
  IMessage,
  IEquatable<BattlePassInfo>,
  IDeepCloneable<BattlePassInfo>
{
  private static readonly MessageParser<BattlePassInfo> _parser = new MessageParser<BattlePassInfo>((Func<BattlePassInfo>) (() => new BattlePassInfo()));
  private UnknownFieldSet _unknownFields;
  public const int RankFieldNumber = 1;
  private int rank_;
  public const int ExpFieldNumber = 2;
  private int exp_;
  public const int PremierFieldNumber = 3;
  private bool premier_;
  public const int RefreshTimestampFieldNumber = 4;
  private long refreshTimestamp_;
  public const int WeeklyExpFieldNumber = 5;
  private int weeklyExp_;
  public const int WeeklyExpRefreshTimestampFieldNumber = 6;
  private long weeklyExpRefreshTimestamp_;
  public const int PremierWithStuffFieldNumber = 7;
  private bool premierWithStuff_;

  [DebuggerNonUserCode]
  public static MessageParser<BattlePassInfo> Parser => BattlePassInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[62];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattlePassInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattlePassInfo()
  {
  }

  [DebuggerNonUserCode]
  public BattlePassInfo(BattlePassInfo other)
    : this()
  {
    this.rank_ = other.rank_;
    this.exp_ = other.exp_;
    this.premier_ = other.premier_;
    this.refreshTimestamp_ = other.refreshTimestamp_;
    this.weeklyExp_ = other.weeklyExp_;
    this.weeklyExpRefreshTimestamp_ = other.weeklyExpRefreshTimestamp_;
    this.premierWithStuff_ = other.premierWithStuff_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattlePassInfo Clone() => new BattlePassInfo(this);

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
  public bool Premier
  {
    get => this.premier_;
    set => this.premier_ = value;
  }

  [DebuggerNonUserCode]
  public long RefreshTimestamp
  {
    get => this.refreshTimestamp_;
    set => this.refreshTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public int WeeklyExp
  {
    get => this.weeklyExp_;
    set => this.weeklyExp_ = value;
  }

  [DebuggerNonUserCode]
  public long WeeklyExpRefreshTimestamp
  {
    get => this.weeklyExpRefreshTimestamp_;
    set => this.weeklyExpRefreshTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public bool PremierWithStuff
  {
    get => this.premierWithStuff_;
    set => this.premierWithStuff_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattlePassInfo);

  [DebuggerNonUserCode]
  public bool Equals(BattlePassInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Rank == other.Rank && this.Exp == other.Exp && this.Premier == other.Premier && this.RefreshTimestamp == other.RefreshTimestamp && this.WeeklyExp == other.WeeklyExp && this.WeeklyExpRefreshTimestamp == other.WeeklyExpRefreshTimestamp && this.PremierWithStuff == other.PremierWithStuff && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    bool flag;
    if (this.Premier)
    {
      int num4 = hashCode1;
      flag = this.Premier;
      int hashCode4 = flag.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    long refreshTimestamp;
    if (this.RefreshTimestamp != 0L)
    {
      int num5 = hashCode1;
      refreshTimestamp = this.RefreshTimestamp;
      int hashCode5 = refreshTimestamp.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.WeeklyExp != 0)
    {
      int num6 = hashCode1;
      num1 = this.WeeklyExp;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num6 ^ hashCode6;
    }
    if (this.WeeklyExpRefreshTimestamp != 0L)
    {
      int num7 = hashCode1;
      refreshTimestamp = this.WeeklyExpRefreshTimestamp;
      int hashCode7 = refreshTimestamp.GetHashCode();
      hashCode1 = num7 ^ hashCode7;
    }
    if (this.PremierWithStuff)
    {
      int num8 = hashCode1;
      flag = this.PremierWithStuff;
      int hashCode8 = flag.GetHashCode();
      hashCode1 = num8 ^ hashCode8;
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
    if (this.Premier)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.Premier);
    }
    if (this.RefreshTimestamp != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.RefreshTimestamp);
    }
    if (this.WeeklyExp != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.WeeklyExp);
    }
    if (this.WeeklyExpRefreshTimestamp != 0L)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt64(this.WeeklyExpRefreshTimestamp);
    }
    if (this.PremierWithStuff)
    {
      output.WriteRawTag((byte) 56);
      output.WriteBool(this.PremierWithStuff);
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
    if (this.Premier)
      size += 2;
    if (this.RefreshTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTimestamp);
    if (this.WeeklyExp != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.WeeklyExp);
    if (this.WeeklyExpRefreshTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.WeeklyExpRefreshTimestamp);
    if (this.PremierWithStuff)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattlePassInfo other)
  {
    if (other == null)
      return;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    if (other.Exp != 0)
      this.Exp = other.Exp;
    if (other.Premier)
      this.Premier = other.Premier;
    if (other.RefreshTimestamp != 0L)
      this.RefreshTimestamp = other.RefreshTimestamp;
    if (other.WeeklyExp != 0)
      this.WeeklyExp = other.WeeklyExp;
    if (other.WeeklyExpRefreshTimestamp != 0L)
      this.WeeklyExpRefreshTimestamp = other.WeeklyExpRefreshTimestamp;
    if (other.PremierWithStuff)
      this.PremierWithStuff = other.PremierWithStuff;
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
        case 24:
          this.Premier = input.ReadBool();
          continue;
        case 32 /*0x20*/:
          this.RefreshTimestamp = input.ReadInt64();
          continue;
        case 40:
          this.WeeklyExp = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.WeeklyExpRefreshTimestamp = input.ReadInt64();
          continue;
        case 56:
          this.PremierWithStuff = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

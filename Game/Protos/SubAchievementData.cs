// Decompiled with JetBrains decompiler
// Type: Protos.SubAchievementData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SubAchievementData : 
  IMessage<SubAchievementData>,
  IMessage,
  IEquatable<SubAchievementData>,
  IDeepCloneable<SubAchievementData>
{
  private static readonly MessageParser<SubAchievementData> _parser = new MessageParser<SubAchievementData>((Func<SubAchievementData>) (() => new SubAchievementData()));
  private UnknownFieldSet _unknownFields;
  public const int AchievementIDFieldNumber = 1;
  private int achievementID_;
  public const int StatusFieldNumber = 2;
  private AchievementStatus status_;
  public const int AchievedTimestampFieldNumber = 3;
  private long achievedTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<SubAchievementData> Parser => SubAchievementData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SubAchievementData.Descriptor;
  }

  [DebuggerNonUserCode]
  public SubAchievementData()
  {
  }

  [DebuggerNonUserCode]
  public SubAchievementData(SubAchievementData other)
    : this()
  {
    this.achievementID_ = other.achievementID_;
    this.status_ = other.status_;
    this.achievedTimestamp_ = other.achievedTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SubAchievementData Clone() => new SubAchievementData(this);

  [DebuggerNonUserCode]
  public int AchievementID
  {
    get => this.achievementID_;
    set => this.achievementID_ = value;
  }

  [DebuggerNonUserCode]
  public AchievementStatus Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public long AchievedTimestamp
  {
    get => this.achievedTimestamp_;
    set => this.achievedTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SubAchievementData);

  [DebuggerNonUserCode]
  public bool Equals(SubAchievementData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AchievementID == other.AchievementID && this.Status == other.Status && this.AchievedTimestamp == other.AchievedTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.AchievementID != 0)
      hashCode ^= this.AchievementID.GetHashCode();
    if (this.Status != AchievementStatus.Unachieved)
      hashCode ^= this.Status.GetHashCode();
    if (this.AchievedTimestamp != 0L)
      hashCode ^= this.AchievedTimestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.AchievementID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.AchievementID);
    }
    if (this.Status != AchievementStatus.Unachieved)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Status);
    }
    if (this.AchievedTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.AchievedTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.AchievementID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AchievementID);
    if (this.Status != AchievementStatus.Unachieved)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Status);
    if (this.AchievedTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.AchievedTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SubAchievementData other)
  {
    if (other == null)
      return;
    if (other.AchievementID != 0)
      this.AchievementID = other.AchievementID;
    if (other.Status != AchievementStatus.Unachieved)
      this.Status = other.Status;
    if (other.AchievedTimestamp != 0L)
      this.AchievedTimestamp = other.AchievedTimestamp;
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
          this.AchievementID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Status = (AchievementStatus) input.ReadEnum();
          continue;
        case 24:
          this.AchievedTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

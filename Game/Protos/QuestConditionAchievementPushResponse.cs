// Decompiled with JetBrains decompiler
// Type: Protos.QuestConditionAchievementPushResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class QuestConditionAchievementPushResponse : 
  IMessage<QuestConditionAchievementPushResponse>,
  IMessage,
  IEquatable<QuestConditionAchievementPushResponse>,
  IDeepCloneable<QuestConditionAchievementPushResponse>
{
  private static readonly MessageParser<QuestConditionAchievementPushResponse> _parser = new MessageParser<QuestConditionAchievementPushResponse>((Func<QuestConditionAchievementPushResponse>) (() => new QuestConditionAchievementPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AchievementIDFieldNumber = 1;
  private int achievementID_;
  public const int AchievedTimestampFieldNumber = 2;
  private long achievedTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<QuestConditionAchievementPushResponse> Parser
  {
    get => QuestConditionAchievementPushResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestConditionAchievementPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestConditionAchievementPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public QuestConditionAchievementPushResponse(QuestConditionAchievementPushResponse other)
    : this()
  {
    this.achievementID_ = other.achievementID_;
    this.achievedTimestamp_ = other.achievedTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestConditionAchievementPushResponse Clone()
  {
    return new QuestConditionAchievementPushResponse(this);
  }

  [DebuggerNonUserCode]
  public int AchievementID
  {
    get => this.achievementID_;
    set => this.achievementID_ = value;
  }

  [DebuggerNonUserCode]
  public long AchievedTimestamp
  {
    get => this.achievedTimestamp_;
    set => this.achievedTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as QuestConditionAchievementPushResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(QuestConditionAchievementPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AchievementID == other.AchievementID && this.AchievedTimestamp == other.AchievedTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.AchievementID != 0)
      hashCode ^= this.AchievementID.GetHashCode();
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
    if (this.AchievedTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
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
    if (this.AchievedTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.AchievedTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestConditionAchievementPushResponse other)
  {
    if (other == null)
      return;
    if (other.AchievementID != 0)
      this.AchievementID = other.AchievementID;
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
          this.AchievedTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

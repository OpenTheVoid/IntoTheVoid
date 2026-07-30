// Decompiled with JetBrains decompiler
// Type: Protos.QuestConditionAchievementPushRequest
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

public sealed class QuestConditionAchievementPushRequest : 
  IMessage<QuestConditionAchievementPushRequest>,
  IMessage,
  IEquatable<QuestConditionAchievementPushRequest>,
  IDeepCloneable<QuestConditionAchievementPushRequest>
{
  private static readonly MessageParser<QuestConditionAchievementPushRequest> _parser = new MessageParser<QuestConditionAchievementPushRequest>((Func<QuestConditionAchievementPushRequest>) (() => new QuestConditionAchievementPushRequest()));
  private UnknownFieldSet _unknownFields;
  public const int AchievementIDFieldNumber = 1;
  private int achievementID_;
  public const int StatDataFieldNumber = 2;
  private static readonly FieldCodec<StatActionData> _repeated_statData_codec = FieldCodec.ForMessage<StatActionData>(18U, StatActionData.Parser);
  private readonly RepeatedField<StatActionData> statData_ = new RepeatedField<StatActionData>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestConditionAchievementPushRequest> Parser
  {
    get => QuestConditionAchievementPushRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestConditionAchievementPushRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestConditionAchievementPushRequest()
  {
  }

  [DebuggerNonUserCode]
  public QuestConditionAchievementPushRequest(QuestConditionAchievementPushRequest other)
    : this()
  {
    this.achievementID_ = other.achievementID_;
    this.statData_ = other.statData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestConditionAchievementPushRequest Clone()
  {
    return new QuestConditionAchievementPushRequest(this);
  }

  [DebuggerNonUserCode]
  public int AchievementID
  {
    get => this.achievementID_;
    set => this.achievementID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<StatActionData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as QuestConditionAchievementPushRequest);
  }

  [DebuggerNonUserCode]
  public bool Equals(QuestConditionAchievementPushRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AchievementID == other.AchievementID && this.statData_.Equals(other.statData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.AchievementID != 0)
      num ^= this.AchievementID.GetHashCode();
    int hashCode = num ^ this.statData_.GetHashCode();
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
    this.statData_.WriteTo(output, QuestConditionAchievementPushRequest._repeated_statData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.AchievementID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.AchievementID);
    int size = num + this.statData_.CalculateSize(QuestConditionAchievementPushRequest._repeated_statData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestConditionAchievementPushRequest other)
  {
    if (other == null)
      return;
    if (other.AchievementID != 0)
      this.AchievementID = other.AchievementID;
    this.statData_.Add((IEnumerable<StatActionData>) other.statData_);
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
        case 18:
          this.statData_.AddEntriesFrom(input, QuestConditionAchievementPushRequest._repeated_statData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

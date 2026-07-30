// Decompiled with JetBrains decompiler
// Type: Protos.ChooseQuestRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ChooseQuestRewardRequest : 
  IMessage<ChooseQuestRewardRequest>,
  IMessage,
  IEquatable<ChooseQuestRewardRequest>,
  IDeepCloneable<ChooseQuestRewardRequest>
{
  private static readonly MessageParser<ChooseQuestRewardRequest> _parser = new MessageParser<ChooseQuestRewardRequest>((Func<ChooseQuestRewardRequest>) (() => new ChooseQuestRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIDFieldNumber = 1;
  private int questID_;
  public const int RewardIDFieldNumber = 2;
  private int rewardID_;

  [DebuggerNonUserCode]
  public static MessageParser<ChooseQuestRewardRequest> Parser => ChooseQuestRewardRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[19];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChooseQuestRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChooseQuestRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public ChooseQuestRewardRequest(ChooseQuestRewardRequest other)
    : this()
  {
    this.questID_ = other.questID_;
    this.rewardID_ = other.rewardID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChooseQuestRewardRequest Clone() => new ChooseQuestRewardRequest(this);

  [DebuggerNonUserCode]
  public int QuestID
  {
    get => this.questID_;
    set => this.questID_ = value;
  }

  [DebuggerNonUserCode]
  public int RewardID
  {
    get => this.rewardID_;
    set => this.rewardID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChooseQuestRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(ChooseQuestRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestID == other.QuestID && this.RewardID == other.RewardID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.QuestID != 0)
    {
      int num2 = hashCode1;
      num1 = this.QuestID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.RewardID != 0)
    {
      int num3 = hashCode1;
      num1 = this.RewardID;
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
    if (this.QuestID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.QuestID);
    }
    if (this.RewardID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RewardID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.QuestID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.QuestID);
    if (this.RewardID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RewardID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChooseQuestRewardRequest other)
  {
    if (other == null)
      return;
    if (other.QuestID != 0)
      this.QuestID = other.QuestID;
    if (other.RewardID != 0)
      this.RewardID = other.RewardID;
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
          this.QuestID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RewardID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

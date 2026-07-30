// Decompiled with JetBrains decompiler
// Type: Protos.BattleNewQuestData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BattleNewQuestData : 
  IMessage<BattleNewQuestData>,
  IMessage,
  IEquatable<BattleNewQuestData>,
  IDeepCloneable<BattleNewQuestData>
{
  private static readonly MessageParser<BattleNewQuestData> _parser = new MessageParser<BattleNewQuestData>((Func<BattleNewQuestData>) (() => new BattleNewQuestData()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIDFieldNumber = 1;
  private int questID_;
  public const int StateFieldNumber = 2;
  private RewardStateType state_;

  [DebuggerNonUserCode]
  public static MessageParser<BattleNewQuestData> Parser => BattleNewQuestData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[28];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattleNewQuestData.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattleNewQuestData()
  {
  }

  [DebuggerNonUserCode]
  public BattleNewQuestData(BattleNewQuestData other)
    : this()
  {
    this.questID_ = other.questID_;
    this.state_ = other.state_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattleNewQuestData Clone() => new BattleNewQuestData(this);

  [DebuggerNonUserCode]
  public int QuestID
  {
    get => this.questID_;
    set => this.questID_ = value;
  }

  [DebuggerNonUserCode]
  public RewardStateType State
  {
    get => this.state_;
    set => this.state_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattleNewQuestData);

  [DebuggerNonUserCode]
  public bool Equals(BattleNewQuestData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestID == other.QuestID && this.State == other.State && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.QuestID != 0)
      hashCode ^= this.QuestID.GetHashCode();
    if (this.State != RewardStateType.QuestStateInvalid)
      hashCode ^= this.State.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    if (this.State != RewardStateType.QuestStateInvalid)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.State);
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
    if (this.State != RewardStateType.QuestStateInvalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.State);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattleNewQuestData other)
  {
    if (other == null)
      return;
    if (other.QuestID != 0)
      this.QuestID = other.QuestID;
    if (other.State != RewardStateType.QuestStateInvalid)
      this.State = other.State;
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
          this.State = (RewardStateType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

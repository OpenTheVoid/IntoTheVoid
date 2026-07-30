// Decompiled with JetBrains decompiler
// Type: Protos.StageEventInfoPush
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

public sealed class StageEventInfoPush : 
  IMessage<StageEventInfoPush>,
  IMessage,
  IEquatable<StageEventInfoPush>,
  IDeepCloneable<StageEventInfoPush>
{
  private static readonly MessageParser<StageEventInfoPush> _parser = new MessageParser<StageEventInfoPush>((Func<StageEventInfoPush>) (() => new StageEventInfoPush()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int StageIDFieldNumber = 2;
  private int stageID_;
  public const int CurrentQuestIDFieldNumber = 3;
  private int currentQuestID_;
  public const int OpenNodeFieldNumber = 4;
  private static readonly FieldCodec<NodeInfo> _repeated_openNode_codec = FieldCodec.ForMessage<NodeInfo>(34U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> openNode_ = new RepeatedField<NodeInfo>();
  public const int QuestDataFieldNumber = 5;
  private static readonly FieldCodec<ShowQuestData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestData>(42U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> questData_ = new RepeatedField<ShowQuestData>();
  public const int IsCompleteFieldNumber = 6;
  private bool isComplete_;

  [DebuggerNonUserCode]
  public static MessageParser<StageEventInfoPush> Parser => StageEventInfoPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[57];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StageEventInfoPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public StageEventInfoPush()
  {
  }

  [DebuggerNonUserCode]
  public StageEventInfoPush(StageEventInfoPush other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.stageID_ = other.stageID_;
    this.currentQuestID_ = other.currentQuestID_;
    this.openNode_ = other.openNode_.Clone();
    this.questData_ = other.questData_.Clone();
    this.isComplete_ = other.isComplete_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StageEventInfoPush Clone() => new StageEventInfoPush(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public int StageID
  {
    get => this.stageID_;
    set => this.stageID_ = value;
  }

  [DebuggerNonUserCode]
  public int CurrentQuestID
  {
    get => this.currentQuestID_;
    set => this.currentQuestID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> OpenNode => this.openNode_;

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public bool IsComplete
  {
    get => this.isComplete_;
    set => this.isComplete_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StageEventInfoPush);

  [DebuggerNonUserCode]
  public bool Equals(StageEventInfoPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.StageID == other.StageID && this.CurrentQuestID == other.CurrentQuestID && this.openNode_.Equals(other.openNode_) && this.questData_.Equals(other.questData_) && this.IsComplete == other.IsComplete && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.EventID != 0)
    {
      int num3 = num1;
      num2 = this.EventID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.StageID != 0)
    {
      int num4 = num1;
      num2 = this.StageID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.CurrentQuestID != 0)
    {
      int num5 = num1;
      num2 = this.CurrentQuestID;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.openNode_.GetHashCode() ^ this.questData_.GetHashCode();
    if (this.IsComplete)
      hashCode1 ^= this.IsComplete.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    if (this.StageID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.StageID);
    }
    if (this.CurrentQuestID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.CurrentQuestID);
    }
    this.openNode_.WriteTo(output, StageEventInfoPush._repeated_openNode_codec);
    this.questData_.WriteTo(output, StageEventInfoPush._repeated_questData_codec);
    if (this.IsComplete)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteBool(this.IsComplete);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.EventID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    if (this.StageID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.StageID);
    if (this.CurrentQuestID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentQuestID);
    int size = num + this.openNode_.CalculateSize(StageEventInfoPush._repeated_openNode_codec) + this.questData_.CalculateSize(StageEventInfoPush._repeated_questData_codec);
    if (this.IsComplete)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StageEventInfoPush other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.StageID != 0)
      this.StageID = other.StageID;
    if (other.CurrentQuestID != 0)
      this.CurrentQuestID = other.CurrentQuestID;
    this.openNode_.Add((IEnumerable<NodeInfo>) other.openNode_);
    this.questData_.Add((IEnumerable<ShowQuestData>) other.questData_);
    if (other.IsComplete)
      this.IsComplete = other.IsComplete;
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
          this.EventID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.StageID = input.ReadInt32();
          continue;
        case 24:
          this.CurrentQuestID = input.ReadInt32();
          continue;
        case 34:
          this.openNode_.AddEntriesFrom(input, StageEventInfoPush._repeated_openNode_codec);
          continue;
        case 42:
          this.questData_.AddEntriesFrom(input, StageEventInfoPush._repeated_questData_codec);
          continue;
        case 48 /*0x30*/:
          this.IsComplete = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

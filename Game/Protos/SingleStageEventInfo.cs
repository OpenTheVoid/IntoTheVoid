// Decompiled with JetBrains decompiler
// Type: Protos.SingleStageEventInfo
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

public sealed class SingleStageEventInfo : 
  IMessage<SingleStageEventInfo>,
  IMessage,
  IEquatable<SingleStageEventInfo>,
  IDeepCloneable<SingleStageEventInfo>
{
  private static readonly MessageParser<SingleStageEventInfo> _parser = new MessageParser<SingleStageEventInfo>((Func<SingleStageEventInfo>) (() => new SingleStageEventInfo()));
  private UnknownFieldSet _unknownFields;
  public const int StageIDFieldNumber = 1;
  private int stageID_;
  public const int CurrentQuestIDFieldNumber = 2;
  private int currentQuestID_;
  public const int OpenNodeFieldNumber = 3;
  private static readonly FieldCodec<NodeInfo> _repeated_openNode_codec = FieldCodec.ForMessage<NodeInfo>(26U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> openNode_ = new RepeatedField<NodeInfo>();
  public const int IsOpeningFieldNumber = 4;
  private bool isOpening_;
  public const int BeginTimeFieldNumber = 5;
  private long beginTime_;
  public const int IsCompleteFieldNumber = 6;
  private bool isComplete_;
  public const int EndTimeFieldNumber = 7;
  private long endTime_;
  public const int IsActiveFieldNumber = 8;
  private bool isActive_;
  public const int IsStageRunFieldNumber = 9;
  private bool isStageRun_;

  [DebuggerNonUserCode]
  public static MessageParser<SingleStageEventInfo> Parser => SingleStageEventInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[52];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SingleStageEventInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SingleStageEventInfo()
  {
  }

  [DebuggerNonUserCode]
  public SingleStageEventInfo(SingleStageEventInfo other)
    : this()
  {
    this.stageID_ = other.stageID_;
    this.currentQuestID_ = other.currentQuestID_;
    this.openNode_ = other.openNode_.Clone();
    this.isOpening_ = other.isOpening_;
    this.beginTime_ = other.beginTime_;
    this.isComplete_ = other.isComplete_;
    this.endTime_ = other.endTime_;
    this.isActive_ = other.isActive_;
    this.isStageRun_ = other.isStageRun_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SingleStageEventInfo Clone() => new SingleStageEventInfo(this);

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
  public bool IsOpening
  {
    get => this.isOpening_;
    set => this.isOpening_ = value;
  }

  [DebuggerNonUserCode]
  public long BeginTime
  {
    get => this.beginTime_;
    set => this.beginTime_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsComplete
  {
    get => this.isComplete_;
    set => this.isComplete_ = value;
  }

  [DebuggerNonUserCode]
  public long EndTime
  {
    get => this.endTime_;
    set => this.endTime_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsActive
  {
    get => this.isActive_;
    set => this.isActive_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsStageRun
  {
    get => this.isStageRun_;
    set => this.isStageRun_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SingleStageEventInfo);

  [DebuggerNonUserCode]
  public bool Equals(SingleStageEventInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.StageID == other.StageID && this.CurrentQuestID == other.CurrentQuestID && this.openNode_.Equals(other.openNode_) && this.IsOpening == other.IsOpening && this.BeginTime == other.BeginTime && this.IsComplete == other.IsComplete && this.EndTime == other.EndTime && this.IsActive == other.IsActive && this.IsStageRun == other.IsStageRun && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.StageID != 0)
    {
      int num3 = num1;
      num2 = this.StageID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.CurrentQuestID != 0)
    {
      int num4 = num1;
      num2 = this.CurrentQuestID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.openNode_.GetHashCode();
    bool flag;
    if (this.IsOpening)
    {
      int num5 = hashCode1;
      flag = this.IsOpening;
      int hashCode2 = flag.GetHashCode();
      hashCode1 = num5 ^ hashCode2;
    }
    long num6;
    if (this.BeginTime != 0L)
    {
      int num7 = hashCode1;
      num6 = this.BeginTime;
      int hashCode3 = num6.GetHashCode();
      hashCode1 = num7 ^ hashCode3;
    }
    if (this.IsComplete)
    {
      int num8 = hashCode1;
      flag = this.IsComplete;
      int hashCode4 = flag.GetHashCode();
      hashCode1 = num8 ^ hashCode4;
    }
    if (this.EndTime != 0L)
    {
      int num9 = hashCode1;
      num6 = this.EndTime;
      int hashCode5 = num6.GetHashCode();
      hashCode1 = num9 ^ hashCode5;
    }
    if (this.IsActive)
    {
      int num10 = hashCode1;
      flag = this.IsActive;
      int hashCode6 = flag.GetHashCode();
      hashCode1 = num10 ^ hashCode6;
    }
    if (this.IsStageRun)
    {
      int num11 = hashCode1;
      flag = this.IsStageRun;
      int hashCode7 = flag.GetHashCode();
      hashCode1 = num11 ^ hashCode7;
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
    if (this.StageID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.StageID);
    }
    if (this.CurrentQuestID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CurrentQuestID);
    }
    this.openNode_.WriteTo(output, SingleStageEventInfo._repeated_openNode_codec);
    if (this.IsOpening)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.IsOpening);
    }
    if (this.BeginTime != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.BeginTime);
    }
    if (this.IsComplete)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteBool(this.IsComplete);
    }
    if (this.EndTime != 0L)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt64(this.EndTime);
    }
    if (this.IsActive)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteBool(this.IsActive);
    }
    if (this.IsStageRun)
    {
      output.WriteRawTag((byte) 72);
      output.WriteBool(this.IsStageRun);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.StageID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.StageID);
    if (this.CurrentQuestID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentQuestID);
    int size = num + this.openNode_.CalculateSize(SingleStageEventInfo._repeated_openNode_codec);
    if (this.IsOpening)
      size += 2;
    if (this.BeginTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.BeginTime);
    if (this.IsComplete)
      size += 2;
    if (this.EndTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.EndTime);
    if (this.IsActive)
      size += 2;
    if (this.IsStageRun)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SingleStageEventInfo other)
  {
    if (other == null)
      return;
    if (other.StageID != 0)
      this.StageID = other.StageID;
    if (other.CurrentQuestID != 0)
      this.CurrentQuestID = other.CurrentQuestID;
    this.openNode_.Add((IEnumerable<NodeInfo>) other.openNode_);
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
    if (other.BeginTime != 0L)
      this.BeginTime = other.BeginTime;
    if (other.IsComplete)
      this.IsComplete = other.IsComplete;
    if (other.EndTime != 0L)
      this.EndTime = other.EndTime;
    if (other.IsActive)
      this.IsActive = other.IsActive;
    if (other.IsStageRun)
      this.IsStageRun = other.IsStageRun;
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
          this.StageID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.CurrentQuestID = input.ReadInt32();
          continue;
        case 26:
          this.openNode_.AddEntriesFrom(input, SingleStageEventInfo._repeated_openNode_codec);
          continue;
        case 32 /*0x20*/:
          this.IsOpening = input.ReadBool();
          continue;
        case 40:
          this.BeginTime = input.ReadInt64();
          continue;
        case 48 /*0x30*/:
          this.IsComplete = input.ReadBool();
          continue;
        case 56:
          this.EndTime = input.ReadInt64();
          continue;
        case 64 /*0x40*/:
          this.IsActive = input.ReadBool();
          continue;
        case 72:
          this.IsStageRun = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

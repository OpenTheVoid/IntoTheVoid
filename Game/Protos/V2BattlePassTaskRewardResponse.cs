// Decompiled with JetBrains decompiler
// Type: Protos.V2BattlePassTaskRewardResponse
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

public sealed class V2BattlePassTaskRewardResponse : 
  IMessage<V2BattlePassTaskRewardResponse>,
  IMessage,
  IEquatable<V2BattlePassTaskRewardResponse>,
  IDeepCloneable<V2BattlePassTaskRewardResponse>
{
  private static readonly MessageParser<V2BattlePassTaskRewardResponse> _parser = new MessageParser<V2BattlePassTaskRewardResponse>((Func<V2BattlePassTaskRewardResponse>) (() => new V2BattlePassTaskRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TaskIDFieldNumber = 1;
  private int taskID_;
  public const int CurrentWeeklyTasksFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_currentWeeklyTasks_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> currentWeeklyTasks_ = new RepeatedField<int>();
  public const int FinishedTasksFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_finishedTasks_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> finishedTasks_ = new RepeatedField<int>();
  public const int BattlePassInfoFieldNumber = 4;
  private BattlePassInfo battlePassInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<V2BattlePassTaskRewardResponse> Parser
  {
    get => V2BattlePassTaskRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[25];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => V2BattlePassTaskRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public V2BattlePassTaskRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public V2BattlePassTaskRewardResponse(V2BattlePassTaskRewardResponse other)
    : this()
  {
    this.taskID_ = other.taskID_;
    this.currentWeeklyTasks_ = other.currentWeeklyTasks_.Clone();
    this.finishedTasks_ = other.finishedTasks_.Clone();
    this.battlePassInfo_ = other.battlePassInfo_ != null ? other.battlePassInfo_.Clone() : (BattlePassInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public V2BattlePassTaskRewardResponse Clone() => new V2BattlePassTaskRewardResponse(this);

  [DebuggerNonUserCode]
  public int TaskID
  {
    get => this.taskID_;
    set => this.taskID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> CurrentWeeklyTasks => this.currentWeeklyTasks_;

  [DebuggerNonUserCode]
  public RepeatedField<int> FinishedTasks => this.finishedTasks_;

  [DebuggerNonUserCode]
  public BattlePassInfo BattlePassInfo
  {
    get => this.battlePassInfo_;
    set => this.battlePassInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as V2BattlePassTaskRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(V2BattlePassTaskRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TaskID == other.TaskID && this.currentWeeklyTasks_.Equals(other.currentWeeklyTasks_) && this.finishedTasks_.Equals(other.finishedTasks_) && object.Equals((object) this.BattlePassInfo, (object) other.BattlePassInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.TaskID != 0)
      num ^= this.TaskID.GetHashCode();
    int hashCode = num ^ this.currentWeeklyTasks_.GetHashCode() ^ this.finishedTasks_.GetHashCode();
    if (this.battlePassInfo_ != null)
      hashCode ^= this.BattlePassInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TaskID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.TaskID);
    }
    this.currentWeeklyTasks_.WriteTo(output, V2BattlePassTaskRewardResponse._repeated_currentWeeklyTasks_codec);
    this.finishedTasks_.WriteTo(output, V2BattlePassTaskRewardResponse._repeated_finishedTasks_codec);
    if (this.battlePassInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.BattlePassInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.TaskID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.TaskID);
    int size = num + this.currentWeeklyTasks_.CalculateSize(V2BattlePassTaskRewardResponse._repeated_currentWeeklyTasks_codec) + this.finishedTasks_.CalculateSize(V2BattlePassTaskRewardResponse._repeated_finishedTasks_codec);
    if (this.battlePassInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BattlePassInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(V2BattlePassTaskRewardResponse other)
  {
    if (other == null)
      return;
    if (other.TaskID != 0)
      this.TaskID = other.TaskID;
    this.currentWeeklyTasks_.Add((IEnumerable<int>) other.currentWeeklyTasks_);
    this.finishedTasks_.Add((IEnumerable<int>) other.finishedTasks_);
    if (other.battlePassInfo_ != null)
    {
      if (this.battlePassInfo_ == null)
        this.BattlePassInfo = new BattlePassInfo();
      this.BattlePassInfo.MergeFrom(other.BattlePassInfo);
    }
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
          this.TaskID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.currentWeeklyTasks_.AddEntriesFrom(input, V2BattlePassTaskRewardResponse._repeated_currentWeeklyTasks_codec);
          continue;
        case 24:
        case 26:
          this.finishedTasks_.AddEntriesFrom(input, V2BattlePassTaskRewardResponse._repeated_finishedTasks_codec);
          continue;
        case 34:
          if (this.battlePassInfo_ == null)
            this.BattlePassInfo = new BattlePassInfo();
          input.ReadMessage((IMessage) this.BattlePassInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

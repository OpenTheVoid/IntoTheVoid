// Decompiled with JetBrains decompiler
// Type: Protos.ShowQuestStepData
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

public sealed class ShowQuestStepData : 
  IMessage<ShowQuestStepData>,
  IMessage,
  IEquatable<ShowQuestStepData>,
  IDeepCloneable<ShowQuestStepData>
{
  private static readonly MessageParser<ShowQuestStepData> _parser = new MessageParser<ShowQuestStepData>((Func<ShowQuestStepData>) (() => new ShowQuestStepData()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIDFieldNumber = 1;
  private int questID_;
  public const int RefreshTimeStampFieldNumber = 2;
  private long refreshTimeStamp_;
  public const int PoolDataFieldNumber = 3;
  private static readonly FieldCodec<LineStepData> _repeated_poolData_codec = FieldCodec.ForMessage<LineStepData>(26U, LineStepData.Parser);
  private readonly RepeatedField<LineStepData> poolData_ = new RepeatedField<LineStepData>();

  [DebuggerNonUserCode]
  public static MessageParser<ShowQuestStepData> Parser => ShowQuestStepData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[53];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShowQuestStepData.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShowQuestStepData()
  {
  }

  [DebuggerNonUserCode]
  public ShowQuestStepData(ShowQuestStepData other)
    : this()
  {
    this.questID_ = other.questID_;
    this.refreshTimeStamp_ = other.refreshTimeStamp_;
    this.poolData_ = other.poolData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShowQuestStepData Clone() => new ShowQuestStepData(this);

  [DebuggerNonUserCode]
  public int QuestID
  {
    get => this.questID_;
    set => this.questID_ = value;
  }

  [DebuggerNonUserCode]
  public long RefreshTimeStamp
  {
    get => this.refreshTimeStamp_;
    set => this.refreshTimeStamp_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<LineStepData> PoolData => this.poolData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShowQuestStepData);

  [DebuggerNonUserCode]
  public bool Equals(ShowQuestStepData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestID == other.QuestID && this.RefreshTimeStamp == other.RefreshTimeStamp && this.poolData_.Equals(other.poolData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.QuestID != 0)
      num ^= this.QuestID.GetHashCode();
    if (this.RefreshTimeStamp != 0L)
      num ^= this.RefreshTimeStamp.GetHashCode();
    int hashCode = num ^ this.poolData_.GetHashCode();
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
    if (this.RefreshTimeStamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.RefreshTimeStamp);
    }
    this.poolData_.WriteTo(output, ShowQuestStepData._repeated_poolData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.QuestID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.QuestID);
    if (this.RefreshTimeStamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTimeStamp);
    int size = num + this.poolData_.CalculateSize(ShowQuestStepData._repeated_poolData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ShowQuestStepData other)
  {
    if (other == null)
      return;
    if (other.QuestID != 0)
      this.QuestID = other.QuestID;
    if (other.RefreshTimeStamp != 0L)
      this.RefreshTimeStamp = other.RefreshTimeStamp;
    this.poolData_.Add((IEnumerable<LineStepData>) other.poolData_);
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
          this.RefreshTimeStamp = input.ReadInt64();
          continue;
        case 26:
          this.poolData_.AddEntriesFrom(input, ShowQuestStepData._repeated_poolData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

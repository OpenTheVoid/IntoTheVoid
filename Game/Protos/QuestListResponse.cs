// Decompiled with JetBrains decompiler
// Type: Protos.QuestListResponse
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

public sealed class QuestListResponse : 
  IMessage<QuestListResponse>,
  IMessage,
  IEquatable<QuestListResponse>,
  IDeepCloneable<QuestListResponse>
{
  private static readonly MessageParser<QuestListResponse> _parser = new MessageParser<QuestListResponse>((Func<QuestListResponse>) (() => new QuestListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int QuestDataFieldNumber = 1;
  private static readonly FieldCodec<ShowQuestStepData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestStepData>(10U, ShowQuestStepData.Parser);
  private readonly RepeatedField<ShowQuestStepData> questData_ = new RepeatedField<ShowQuestStepData>();
  public const int BattleQuestDataFieldNumber = 2;
  private static readonly FieldCodec<ShowQuestData> _repeated_battleQuestData_codec = FieldCodec.ForMessage<ShowQuestData>(18U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> battleQuestData_ = new RepeatedField<ShowQuestData>();
  public const int StatDataFieldNumber = 3;
  private static readonly FieldCodec<Protos.StatData> _repeated_statData_codec = FieldCodec.ForMessage<Protos.StatData>(26U, Protos.StatData.Parser);
  private readonly RepeatedField<Protos.StatData> statData_ = new RepeatedField<Protos.StatData>();
  public const int TrackQuestDataFieldNumber = 4;
  private static readonly FieldCodec<Protos.TrackQuestData> _repeated_trackQuestData_codec = FieldCodec.ForMessage<Protos.TrackQuestData>(34U, Protos.TrackQuestData.Parser);
  private readonly RepeatedField<Protos.TrackQuestData> trackQuestData_ = new RepeatedField<Protos.TrackQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<QuestListResponse> Parser => QuestListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => QuestListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public QuestListResponse()
  {
  }

  [DebuggerNonUserCode]
  public QuestListResponse(QuestListResponse other)
    : this()
  {
    this.questData_ = other.questData_.Clone();
    this.battleQuestData_ = other.battleQuestData_.Clone();
    this.statData_ = other.statData_.Clone();
    this.trackQuestData_ = other.trackQuestData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public QuestListResponse Clone() => new QuestListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestStepData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> BattleQuestData => this.battleQuestData_;

  [DebuggerNonUserCode]
  public RepeatedField<Protos.StatData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public RepeatedField<Protos.TrackQuestData> TrackQuestData => this.trackQuestData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as QuestListResponse);

  [DebuggerNonUserCode]
  public bool Equals(QuestListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questData_.Equals(other.questData_) && this.battleQuestData_.Equals(other.battleQuestData_) && this.statData_.Equals(other.statData_) && this.trackQuestData_.Equals(other.trackQuestData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.questData_.GetHashCode() ^ this.battleQuestData_.GetHashCode() ^ this.statData_.GetHashCode() ^ this.trackQuestData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questData_.WriteTo(output, QuestListResponse._repeated_questData_codec);
    this.battleQuestData_.WriteTo(output, QuestListResponse._repeated_battleQuestData_codec);
    this.statData_.WriteTo(output, QuestListResponse._repeated_statData_codec);
    this.trackQuestData_.WriteTo(output, QuestListResponse._repeated_trackQuestData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.questData_.CalculateSize(QuestListResponse._repeated_questData_codec) + this.battleQuestData_.CalculateSize(QuestListResponse._repeated_battleQuestData_codec) + this.statData_.CalculateSize(QuestListResponse._repeated_statData_codec) + this.trackQuestData_.CalculateSize(QuestListResponse._repeated_trackQuestData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(QuestListResponse other)
  {
    if (other == null)
      return;
    this.questData_.Add((IEnumerable<ShowQuestStepData>) other.questData_);
    this.battleQuestData_.Add((IEnumerable<ShowQuestData>) other.battleQuestData_);
    this.statData_.Add((IEnumerable<Protos.StatData>) other.statData_);
    this.trackQuestData_.Add((IEnumerable<Protos.TrackQuestData>) other.trackQuestData_);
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
        case 10:
          this.questData_.AddEntriesFrom(input, QuestListResponse._repeated_questData_codec);
          continue;
        case 18:
          this.battleQuestData_.AddEntriesFrom(input, QuestListResponse._repeated_battleQuestData_codec);
          continue;
        case 26:
          this.statData_.AddEntriesFrom(input, QuestListResponse._repeated_statData_codec);
          continue;
        case 34:
          this.trackQuestData_.AddEntriesFrom(input, QuestListResponse._repeated_trackQuestData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

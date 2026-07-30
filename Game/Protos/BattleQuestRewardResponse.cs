// Decompiled with JetBrains decompiler
// Type: Protos.BattleQuestRewardResponse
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

public sealed class BattleQuestRewardResponse : 
  IMessage<BattleQuestRewardResponse>,
  IMessage,
  IEquatable<BattleQuestRewardResponse>,
  IDeepCloneable<BattleQuestRewardResponse>
{
  private static readonly MessageParser<BattleQuestRewardResponse> _parser = new MessageParser<BattleQuestRewardResponse>((Func<BattleQuestRewardResponse>) (() => new BattleQuestRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int QuestDataFieldNumber = 1;
  private static readonly FieldCodec<BattleQuestRewardData> _repeated_questData_codec = FieldCodec.ForMessage<BattleQuestRewardData>(10U, BattleQuestRewardData.Parser);
  private readonly RepeatedField<BattleQuestRewardData> questData_ = new RepeatedField<BattleQuestRewardData>();
  public const int ItemsFieldNumber = 2;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;
  public const int RoundFieldNumber = 4;
  private int round_;
  public const int SeqIDFieldNumber = 5;
  private int seqID_;
  public const int TmpBoostFieldNumber = 6;
  private static readonly FieldCodec<BoostType> _repeated_tmpBoost_codec = FieldCodec.ForMessage<BoostType>(50U, BoostType.Parser);
  private readonly RepeatedField<BoostType> tmpBoost_ = new RepeatedField<BoostType>();

  [DebuggerNonUserCode]
  public static MessageParser<BattleQuestRewardResponse> Parser
  {
    get => BattleQuestRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[27];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattleQuestRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattleQuestRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public BattleQuestRewardResponse(BattleQuestRewardResponse other)
    : this()
  {
    this.questData_ = other.questData_.Clone();
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.round_ = other.round_;
    this.seqID_ = other.seqID_;
    this.tmpBoost_ = other.tmpBoost_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattleQuestRewardResponse Clone() => new BattleQuestRewardResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<BattleQuestRewardData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int Round
  {
    get => this.round_;
    set => this.round_ = value;
  }

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BoostType> TmpBoost => this.tmpBoost_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattleQuestRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(BattleQuestRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questData_.Equals(other.questData_) && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.Round == other.Round && this.SeqID == other.SeqID && this.tmpBoost_.Equals(other.tmpBoost_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1 ^ this.questData_.GetHashCode();
    if (this.items_ != null)
      num ^= this.Items.GetHashCode();
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    if (this.Round != 0)
      num ^= this.Round.GetHashCode();
    if (this.SeqID != 0)
      num ^= this.SeqID.GetHashCode();
    int hashCode = num ^ this.tmpBoost_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questData_.WriteTo(output, BattleQuestRewardResponse._repeated_questData_codec);
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.Round != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Round);
    }
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.SeqID);
    }
    this.tmpBoost_.WriteTo(output, BattleQuestRewardResponse._repeated_tmpBoost_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0 + this.questData_.CalculateSize(BattleQuestRewardResponse._repeated_questData_codec);
    if (this.items_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.Round != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Round);
    if (this.SeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    int size = num + this.tmpBoost_.CalculateSize(BattleQuestRewardResponse._repeated_tmpBoost_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattleQuestRewardResponse other)
  {
    if (other == null)
      return;
    this.questData_.Add((IEnumerable<BattleQuestRewardData>) other.questData_);
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.Round != 0)
      this.Round = other.Round;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    this.tmpBoost_.Add((IEnumerable<BoostType>) other.tmpBoost_);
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
          this.questData_.AddEntriesFrom(input, BattleQuestRewardResponse._repeated_questData_codec);
          continue;
        case 18:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 32 /*0x20*/:
          this.Round = input.ReadInt32();
          continue;
        case 40:
          this.SeqID = input.ReadInt32();
          continue;
        case 50:
          this.tmpBoost_.AddEntriesFrom(input, BattleQuestRewardResponse._repeated_tmpBoost_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.CheatSetQuestResponse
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

public sealed class CheatSetQuestResponse : 
  IMessage<CheatSetQuestResponse>,
  IMessage,
  IEquatable<CheatSetQuestResponse>,
  IDeepCloneable<CheatSetQuestResponse>
{
  private static readonly MessageParser<CheatSetQuestResponse> _parser = new MessageParser<CheatSetQuestResponse>((Func<CheatSetQuestResponse>) (() => new CheatSetQuestResponse()));
  private UnknownFieldSet _unknownFields;
  public const int QuestDataFieldNumber = 1;
  private static readonly FieldCodec<ShowQuestStepData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestStepData>(10U, ShowQuestStepData.Parser);
  private readonly RepeatedField<ShowQuestStepData> questData_ = new RepeatedField<ShowQuestStepData>();
  public const int ClearOtherFieldNumber = 2;
  private bool clearOther_;
  public const int NodeInfosFieldNumber = 3;
  private static readonly FieldCodec<NodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<NodeInfo>(26U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> nodeInfos_ = new RepeatedField<NodeInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<CheatSetQuestResponse> Parser => CheatSetQuestResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[13];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatSetQuestResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatSetQuestResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatSetQuestResponse(CheatSetQuestResponse other)
    : this()
  {
    this.questData_ = other.questData_.Clone();
    this.clearOther_ = other.clearOther_;
    this.nodeInfos_ = other.nodeInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatSetQuestResponse Clone() => new CheatSetQuestResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestStepData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public bool ClearOther
  {
    get => this.clearOther_;
    set => this.clearOther_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> NodeInfos => this.nodeInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatSetQuestResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatSetQuestResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questData_.Equals(other.questData_) && this.ClearOther == other.ClearOther && this.nodeInfos_.Equals(other.nodeInfos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1 ^ this.questData_.GetHashCode();
    if (this.ClearOther)
      num ^= this.ClearOther.GetHashCode();
    int hashCode = num ^ this.nodeInfos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questData_.WriteTo(output, CheatSetQuestResponse._repeated_questData_codec);
    if (this.ClearOther)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.ClearOther);
    }
    this.nodeInfos_.WriteTo(output, CheatSetQuestResponse._repeated_nodeInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0 + this.questData_.CalculateSize(CheatSetQuestResponse._repeated_questData_codec);
    if (this.ClearOther)
      num += 2;
    int size = num + this.nodeInfos_.CalculateSize(CheatSetQuestResponse._repeated_nodeInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatSetQuestResponse other)
  {
    if (other == null)
      return;
    this.questData_.Add((IEnumerable<ShowQuestStepData>) other.questData_);
    if (other.ClearOther)
      this.ClearOther = other.ClearOther;
    this.nodeInfos_.Add((IEnumerable<NodeInfo>) other.nodeInfos_);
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
          this.questData_.AddEntriesFrom(input, CheatSetQuestResponse._repeated_questData_codec);
          continue;
        case 16 /*0x10*/:
          this.ClearOther = input.ReadBool();
          continue;
        case 26:
          this.nodeInfos_.AddEntriesFrom(input, CheatSetQuestResponse._repeated_nodeInfos_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

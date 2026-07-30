// Decompiled with JetBrains decompiler
// Type: Protos.ShowQuestData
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

public sealed class ShowQuestData : 
  IMessage<ShowQuestData>,
  IMessage,
  IEquatable<ShowQuestData>,
  IDeepCloneable<ShowQuestData>
{
  private static readonly MessageParser<ShowQuestData> _parser = new MessageParser<ShowQuestData>((Func<ShowQuestData>) (() => new ShowQuestData()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIDFieldNumber = 1;
  private int questID_;
  public const int PoolDataFieldNumber = 2;
  private static readonly FieldCodec<LinePoolData> _repeated_poolData_codec = FieldCodec.ForMessage<LinePoolData>(18U, LinePoolData.Parser);
  private readonly RepeatedField<LinePoolData> poolData_ = new RepeatedField<LinePoolData>();

  [DebuggerNonUserCode]
  public static MessageParser<ShowQuestData> Parser => ShowQuestData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[57];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShowQuestData.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShowQuestData()
  {
  }

  [DebuggerNonUserCode]
  public ShowQuestData(ShowQuestData other)
    : this()
  {
    this.questID_ = other.questID_;
    this.poolData_ = other.poolData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShowQuestData Clone() => new ShowQuestData(this);

  [DebuggerNonUserCode]
  public int QuestID
  {
    get => this.questID_;
    set => this.questID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<LinePoolData> PoolData => this.poolData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShowQuestData);

  [DebuggerNonUserCode]
  public bool Equals(ShowQuestData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestID == other.QuestID && this.poolData_.Equals(other.poolData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.QuestID != 0)
      num ^= this.QuestID.GetHashCode();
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
    this.poolData_.WriteTo(output, ShowQuestData._repeated_poolData_codec);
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
    int size = num + this.poolData_.CalculateSize(ShowQuestData._repeated_poolData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ShowQuestData other)
  {
    if (other == null)
      return;
    if (other.QuestID != 0)
      this.QuestID = other.QuestID;
    this.poolData_.Add((IEnumerable<LinePoolData>) other.poolData_);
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
        case 18:
          this.poolData_.AddEntriesFrom(input, ShowQuestData._repeated_poolData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

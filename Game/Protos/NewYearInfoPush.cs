// Decompiled with JetBrains decompiler
// Type: Protos.NewYearInfoPush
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

public sealed class NewYearInfoPush : 
  IMessage<NewYearInfoPush>,
  IMessage,
  IEquatable<NewYearInfoPush>,
  IDeepCloneable<NewYearInfoPush>
{
  private static readonly MessageParser<NewYearInfoPush> _parser = new MessageParser<NewYearInfoPush>((Func<NewYearInfoPush>) (() => new NewYearInfoPush()));
  private UnknownFieldSet _unknownFields;
  public const int CurrentQuestIDFieldNumber = 1;
  private int currentQuestID_;
  public const int OpenNodeFieldNumber = 2;
  private static readonly FieldCodec<NodeInfo> _repeated_openNode_codec = FieldCodec.ForMessage<NodeInfo>(18U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> openNode_ = new RepeatedField<NodeInfo>();
  public const int OpenLevelFieldNumber = 3;
  private int openLevel_;
  public const int QuestDataFieldNumber = 4;
  private static readonly FieldCodec<ShowQuestData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestData>(34U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> questData_ = new RepeatedField<ShowQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<NewYearInfoPush> Parser => NewYearInfoPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[221];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NewYearInfoPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public NewYearInfoPush()
  {
  }

  [DebuggerNonUserCode]
  public NewYearInfoPush(NewYearInfoPush other)
    : this()
  {
    this.currentQuestID_ = other.currentQuestID_;
    this.openNode_ = other.openNode_.Clone();
    this.openLevel_ = other.openLevel_;
    this.questData_ = other.questData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NewYearInfoPush Clone() => new NewYearInfoPush(this);

  [DebuggerNonUserCode]
  public int CurrentQuestID
  {
    get => this.currentQuestID_;
    set => this.currentQuestID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> OpenNode => this.openNode_;

  [DebuggerNonUserCode]
  public int OpenLevel
  {
    get => this.openLevel_;
    set => this.openLevel_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NewYearInfoPush);

  [DebuggerNonUserCode]
  public bool Equals(NewYearInfoPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CurrentQuestID == other.CurrentQuestID && this.openNode_.Equals(other.openNode_) && this.OpenLevel == other.OpenLevel && this.questData_.Equals(other.questData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.CurrentQuestID != 0)
    {
      int num3 = num1;
      num2 = this.CurrentQuestID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int num4 = num1 ^ this.openNode_.GetHashCode();
    if (this.OpenLevel != 0)
    {
      int num5 = num4;
      num2 = this.OpenLevel;
      int hashCode = num2.GetHashCode();
      num4 = num5 ^ hashCode;
    }
    int hashCode1 = num4 ^ this.questData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CurrentQuestID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CurrentQuestID);
    }
    this.openNode_.WriteTo(output, NewYearInfoPush._repeated_openNode_codec);
    if (this.OpenLevel != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.OpenLevel);
    }
    this.questData_.WriteTo(output, NewYearInfoPush._repeated_questData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num1 = 0;
    if (this.CurrentQuestID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentQuestID);
    int num2 = num1 + this.openNode_.CalculateSize(NewYearInfoPush._repeated_openNode_codec);
    if (this.OpenLevel != 0)
      num2 += 1 + CodedOutputStream.ComputeInt32Size(this.OpenLevel);
    int size = num2 + this.questData_.CalculateSize(NewYearInfoPush._repeated_questData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NewYearInfoPush other)
  {
    if (other == null)
      return;
    if (other.CurrentQuestID != 0)
      this.CurrentQuestID = other.CurrentQuestID;
    this.openNode_.Add((IEnumerable<NodeInfo>) other.openNode_);
    if (other.OpenLevel != 0)
      this.OpenLevel = other.OpenLevel;
    this.questData_.Add((IEnumerable<ShowQuestData>) other.questData_);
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
          this.CurrentQuestID = input.ReadInt32();
          continue;
        case 18:
          this.openNode_.AddEntriesFrom(input, NewYearInfoPush._repeated_openNode_codec);
          continue;
        case 24:
          this.OpenLevel = input.ReadInt32();
          continue;
        case 34:
          this.questData_.AddEntriesFrom(input, NewYearInfoPush._repeated_questData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

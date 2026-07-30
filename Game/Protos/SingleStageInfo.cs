// Decompiled with JetBrains decompiler
// Type: Protos.SingleStageInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SingleStageInfo : 
  IMessage<SingleStageInfo>,
  IMessage,
  IEquatable<SingleStageInfo>,
  IDeepCloneable<SingleStageInfo>
{
  private static readonly MessageParser<SingleStageInfo> _parser = new MessageParser<SingleStageInfo>((Func<SingleStageInfo>) (() => new SingleStageInfo()));
  private UnknownFieldSet _unknownFields;
  public const int StageIDFieldNumber = 1;
  private int stageID_;
  public const int CurrentQuestIDFieldNumber = 2;
  private int currentQuestID_;
  public const int IsOpeningFieldNumber = 3;
  private bool isOpening_;

  [DebuggerNonUserCode]
  public static MessageParser<SingleStageInfo> Parser => SingleStageInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[37];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SingleStageInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SingleStageInfo()
  {
  }

  [DebuggerNonUserCode]
  public SingleStageInfo(SingleStageInfo other)
    : this()
  {
    this.stageID_ = other.stageID_;
    this.currentQuestID_ = other.currentQuestID_;
    this.isOpening_ = other.isOpening_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SingleStageInfo Clone() => new SingleStageInfo(this);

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
  public bool IsOpening
  {
    get => this.isOpening_;
    set => this.isOpening_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SingleStageInfo);

  [DebuggerNonUserCode]
  public bool Equals(SingleStageInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.StageID == other.StageID && this.CurrentQuestID == other.CurrentQuestID && this.IsOpening == other.IsOpening && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.StageID != 0)
    {
      int num2 = hashCode1;
      num1 = this.StageID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.CurrentQuestID != 0)
    {
      int num3 = hashCode1;
      num1 = this.CurrentQuestID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.IsOpening)
      hashCode1 ^= this.IsOpening.GetHashCode();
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
    if (this.IsOpening)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.IsOpening);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.StageID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.StageID);
    if (this.CurrentQuestID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentQuestID);
    if (this.IsOpening)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SingleStageInfo other)
  {
    if (other == null)
      return;
    if (other.StageID != 0)
      this.StageID = other.StageID;
    if (other.CurrentQuestID != 0)
      this.CurrentQuestID = other.CurrentQuestID;
    if (other.IsOpening)
      this.IsOpening = other.IsOpening;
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
        case 24:
          this.IsOpening = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

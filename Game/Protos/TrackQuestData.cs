// Decompiled with JetBrains decompiler
// Type: Protos.TrackQuestData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class TrackQuestData : 
  IMessage<TrackQuestData>,
  IMessage,
  IEquatable<TrackQuestData>,
  IDeepCloneable<TrackQuestData>
{
  private static readonly MessageParser<TrackQuestData> _parser = new MessageParser<TrackQuestData>((Func<TrackQuestData>) (() => new TrackQuestData()));
  private UnknownFieldSet _unknownFields;
  public const int QuestPoolIDFieldNumber = 1;
  private int questPoolID_;
  public const int QuestIDFieldNumber = 2;
  private int questID_;

  [DebuggerNonUserCode]
  public static MessageParser<TrackQuestData> Parser => TrackQuestData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[55];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TrackQuestData.Descriptor;
  }

  [DebuggerNonUserCode]
  public TrackQuestData()
  {
  }

  [DebuggerNonUserCode]
  public TrackQuestData(TrackQuestData other)
    : this()
  {
    this.questPoolID_ = other.questPoolID_;
    this.questID_ = other.questID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TrackQuestData Clone() => new TrackQuestData(this);

  [DebuggerNonUserCode]
  public int QuestPoolID
  {
    get => this.questPoolID_;
    set => this.questPoolID_ = value;
  }

  [DebuggerNonUserCode]
  public int QuestID
  {
    get => this.questID_;
    set => this.questID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TrackQuestData);

  [DebuggerNonUserCode]
  public bool Equals(TrackQuestData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestPoolID == other.QuestPoolID && this.QuestID == other.QuestID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.QuestPoolID != 0)
    {
      int num2 = hashCode1;
      num1 = this.QuestPoolID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.QuestID != 0)
    {
      int num3 = hashCode1;
      num1 = this.QuestID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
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
    if (this.QuestPoolID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.QuestPoolID);
    }
    if (this.QuestID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.QuestID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.QuestPoolID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.QuestPoolID);
    if (this.QuestID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.QuestID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TrackQuestData other)
  {
    if (other == null)
      return;
    if (other.QuestPoolID != 0)
      this.QuestPoolID = other.QuestPoolID;
    if (other.QuestID != 0)
      this.QuestID = other.QuestID;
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
          this.QuestPoolID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.QuestID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

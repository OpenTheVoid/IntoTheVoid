// Decompiled with JetBrains decompiler
// Type: Protos.GuildQuestData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GuildQuestData : 
  IMessage<GuildQuestData>,
  IMessage,
  IEquatable<GuildQuestData>,
  IDeepCloneable<GuildQuestData>
{
  private static readonly MessageParser<GuildQuestData> _parser = new MessageParser<GuildQuestData>((Func<GuildQuestData>) (() => new GuildQuestData()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIdFieldNumber = 1;
  private int questId_;
  public const int CountFieldNumber = 2;
  private int count_;
  public const int StatusFieldNumber = 3;
  private int status_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildQuestData> Parser => GuildQuestData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[46];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildQuestData.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildQuestData()
  {
  }

  [DebuggerNonUserCode]
  public GuildQuestData(GuildQuestData other)
    : this()
  {
    this.questId_ = other.questId_;
    this.count_ = other.count_;
    this.status_ = other.status_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildQuestData Clone() => new GuildQuestData(this);

  [DebuggerNonUserCode]
  public int QuestId
  {
    get => this.questId_;
    set => this.questId_ = value;
  }

  [DebuggerNonUserCode]
  public int Count
  {
    get => this.count_;
    set => this.count_ = value;
  }

  [DebuggerNonUserCode]
  public int Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildQuestData);

  [DebuggerNonUserCode]
  public bool Equals(GuildQuestData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestId == other.QuestId && this.Count == other.Count && this.Status == other.Status && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.QuestId != 0)
    {
      int num2 = hashCode1;
      num1 = this.QuestId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Count != 0)
    {
      int num3 = hashCode1;
      num1 = this.Count;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Status != 0)
    {
      int num4 = hashCode1;
      num1 = this.Status;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.QuestId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.QuestId);
    }
    if (this.Count != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Count);
    }
    if (this.Status != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Status);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.QuestId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.QuestId);
    if (this.Count != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Count);
    if (this.Status != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Status);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildQuestData other)
  {
    if (other == null)
      return;
    if (other.QuestId != 0)
      this.QuestId = other.QuestId;
    if (other.Count != 0)
      this.Count = other.Count;
    if (other.Status != 0)
      this.Status = other.Status;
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
          this.QuestId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Count = input.ReadInt32();
          continue;
        case 24:
          this.Status = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

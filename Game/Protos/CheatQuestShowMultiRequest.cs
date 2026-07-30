// Decompiled with JetBrains decompiler
// Type: Protos.CheatQuestShowMultiRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CheatQuestShowMultiRequest : 
  IMessage<CheatQuestShowMultiRequest>,
  IMessage,
  IEquatable<CheatQuestShowMultiRequest>,
  IDeepCloneable<CheatQuestShowMultiRequest>
{
  private static readonly MessageParser<CheatQuestShowMultiRequest> _parser = new MessageParser<CheatQuestShowMultiRequest>((Func<CheatQuestShowMultiRequest>) (() => new CheatQuestShowMultiRequest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestShowIDFieldNumber = 1;
  private int questShowID_;
  public const int CountFieldNumber = 2;
  private int count_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatQuestShowMultiRequest> Parser
  {
    get => CheatQuestShowMultiRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[45];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatQuestShowMultiRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatQuestShowMultiRequest()
  {
  }

  [DebuggerNonUserCode]
  public CheatQuestShowMultiRequest(CheatQuestShowMultiRequest other)
    : this()
  {
    this.questShowID_ = other.questShowID_;
    this.count_ = other.count_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatQuestShowMultiRequest Clone() => new CheatQuestShowMultiRequest(this);

  [DebuggerNonUserCode]
  public int QuestShowID
  {
    get => this.questShowID_;
    set => this.questShowID_ = value;
  }

  [DebuggerNonUserCode]
  public int Count
  {
    get => this.count_;
    set => this.count_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatQuestShowMultiRequest);

  [DebuggerNonUserCode]
  public bool Equals(CheatQuestShowMultiRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestShowID == other.QuestShowID && this.Count == other.Count && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.QuestShowID != 0)
    {
      int num2 = hashCode1;
      num1 = this.QuestShowID;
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
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.QuestShowID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.QuestShowID);
    }
    if (this.Count != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Count);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.QuestShowID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.QuestShowID);
    if (this.Count != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Count);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatQuestShowMultiRequest other)
  {
    if (other == null)
      return;
    if (other.QuestShowID != 0)
      this.QuestShowID = other.QuestShowID;
    if (other.Count != 0)
      this.Count = other.Count;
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
          this.QuestShowID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Count = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

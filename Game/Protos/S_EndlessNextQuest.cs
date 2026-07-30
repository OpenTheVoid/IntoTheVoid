// Decompiled with JetBrains decompiler
// Type: Protos.S_EndlessNextQuest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_EndlessNextQuest : 
  IMessage<S_EndlessNextQuest>,
  IMessage,
  IEquatable<S_EndlessNextQuest>,
  IDeepCloneable<S_EndlessNextQuest>
{
  private static readonly MessageParser<S_EndlessNextQuest> _parser = new MessageParser<S_EndlessNextQuest>((Func<S_EndlessNextQuest>) (() => new S_EndlessNextQuest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIdFieldNumber = 1;
  private int questId_;

  [DebuggerNonUserCode]
  public static MessageParser<S_EndlessNextQuest> Parser => S_EndlessNextQuest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[25];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_EndlessNextQuest.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_EndlessNextQuest()
  {
  }

  [DebuggerNonUserCode]
  public S_EndlessNextQuest(S_EndlessNextQuest other)
    : this()
  {
    this.questId_ = other.questId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_EndlessNextQuest Clone() => new S_EndlessNextQuest(this);

  [DebuggerNonUserCode]
  public int QuestId
  {
    get => this.questId_;
    set => this.questId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_EndlessNextQuest);

  [DebuggerNonUserCode]
  public bool Equals(S_EndlessNextQuest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestId == other.QuestId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.QuestId != 0)
      hashCode ^= this.QuestId.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_EndlessNextQuest other)
  {
    if (other == null)
      return;
    if (other.QuestId != 0)
      this.QuestId = other.QuestId;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.QuestId = input.ReadInt32();
    }
  }
}

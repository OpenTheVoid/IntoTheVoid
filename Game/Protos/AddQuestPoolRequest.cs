// Decompiled with JetBrains decompiler
// Type: Protos.AddQuestPoolRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class AddQuestPoolRequest : 
  IMessage<AddQuestPoolRequest>,
  IMessage,
  IEquatable<AddQuestPoolRequest>,
  IDeepCloneable<AddQuestPoolRequest>
{
  private static readonly MessageParser<AddQuestPoolRequest> _parser = new MessageParser<AddQuestPoolRequest>((Func<AddQuestPoolRequest>) (() => new AddQuestPoolRequest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestPoolIDFieldNumber = 1;
  private int questPoolID_;

  [DebuggerNonUserCode]
  public static MessageParser<AddQuestPoolRequest> Parser => AddQuestPoolRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AddQuestPoolRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public AddQuestPoolRequest()
  {
  }

  [DebuggerNonUserCode]
  public AddQuestPoolRequest(AddQuestPoolRequest other)
    : this()
  {
    this.questPoolID_ = other.questPoolID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AddQuestPoolRequest Clone() => new AddQuestPoolRequest(this);

  [DebuggerNonUserCode]
  public int QuestPoolID
  {
    get => this.questPoolID_;
    set => this.questPoolID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AddQuestPoolRequest);

  [DebuggerNonUserCode]
  public bool Equals(AddQuestPoolRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestPoolID == other.QuestPoolID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.QuestPoolID != 0)
      hashCode ^= this.QuestPoolID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AddQuestPoolRequest other)
  {
    if (other == null)
      return;
    if (other.QuestPoolID != 0)
      this.QuestPoolID = other.QuestPoolID;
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
        this.QuestPoolID = input.ReadInt32();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.S_OpenQuest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_OpenQuest : 
  IMessage<S_OpenQuest>,
  IMessage,
  IEquatable<S_OpenQuest>,
  IDeepCloneable<S_OpenQuest>
{
  private static readonly MessageParser<S_OpenQuest> _parser = new MessageParser<S_OpenQuest>((Func<S_OpenQuest>) (() => new S_OpenQuest()));
  private UnknownFieldSet _unknownFields;
  public const int QuestIdFieldNumber = 1;
  private int questId_;
  public const int PlayerIdFieldNumber = 2;
  private string playerId_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<S_OpenQuest> Parser => S_OpenQuest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[44];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_OpenQuest.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_OpenQuest()
  {
  }

  [DebuggerNonUserCode]
  public S_OpenQuest(S_OpenQuest other)
    : this()
  {
    this.questId_ = other.questId_;
    this.playerId_ = other.playerId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_OpenQuest Clone() => new S_OpenQuest(this);

  [DebuggerNonUserCode]
  public int QuestId
  {
    get => this.questId_;
    set => this.questId_ = value;
  }

  [DebuggerNonUserCode]
  public string PlayerId
  {
    get => this.playerId_;
    set => this.playerId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_OpenQuest);

  [DebuggerNonUserCode]
  public bool Equals(S_OpenQuest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.QuestId == other.QuestId && !(this.PlayerId != other.PlayerId) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.QuestId != 0)
      hashCode ^= this.QuestId.GetHashCode();
    if (this.PlayerId.Length != 0)
      hashCode ^= this.PlayerId.GetHashCode();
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
    if (this.PlayerId.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.PlayerId);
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
    if (this.PlayerId.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PlayerId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_OpenQuest other)
  {
    if (other == null)
      return;
    if (other.QuestId != 0)
      this.QuestId = other.QuestId;
    if (other.PlayerId.Length != 0)
      this.PlayerId = other.PlayerId;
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
        case 18:
          this.PlayerId = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.SnakeNewYearInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SnakeNewYearInfo : 
  IMessage<SnakeNewYearInfo>,
  IMessage,
  IEquatable<SnakeNewYearInfo>,
  IDeepCloneable<SnakeNewYearInfo>
{
  private static readonly MessageParser<SnakeNewYearInfo> _parser = new MessageParser<SnakeNewYearInfo>((Func<SnakeNewYearInfo>) (() => new SnakeNewYearInfo()));
  private UnknownFieldSet _unknownFields;
  public const int CurrentQuestIDFieldNumber = 1;
  private int currentQuestID_;
  public const int OpenLevelFieldNumber = 3;
  private int openLevel_;

  [DebuggerNonUserCode]
  public static MessageParser<SnakeNewYearInfo> Parser => SnakeNewYearInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[35];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SnakeNewYearInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SnakeNewYearInfo()
  {
  }

  [DebuggerNonUserCode]
  public SnakeNewYearInfo(SnakeNewYearInfo other)
    : this()
  {
    this.currentQuestID_ = other.currentQuestID_;
    this.openLevel_ = other.openLevel_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SnakeNewYearInfo Clone() => new SnakeNewYearInfo(this);

  [DebuggerNonUserCode]
  public int CurrentQuestID
  {
    get => this.currentQuestID_;
    set => this.currentQuestID_ = value;
  }

  [DebuggerNonUserCode]
  public int OpenLevel
  {
    get => this.openLevel_;
    set => this.openLevel_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SnakeNewYearInfo);

  [DebuggerNonUserCode]
  public bool Equals(SnakeNewYearInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CurrentQuestID == other.CurrentQuestID && this.OpenLevel == other.OpenLevel && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CurrentQuestID != 0)
    {
      int num2 = hashCode1;
      num1 = this.CurrentQuestID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.OpenLevel != 0)
    {
      int num3 = hashCode1;
      num1 = this.OpenLevel;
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
    if (this.CurrentQuestID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CurrentQuestID);
    }
    if (this.OpenLevel != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.OpenLevel);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CurrentQuestID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentQuestID);
    if (this.OpenLevel != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.OpenLevel);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SnakeNewYearInfo other)
  {
    if (other == null)
      return;
    if (other.CurrentQuestID != 0)
      this.CurrentQuestID = other.CurrentQuestID;
    if (other.OpenLevel != 0)
      this.OpenLevel = other.OpenLevel;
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
        case 24:
          this.OpenLevel = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

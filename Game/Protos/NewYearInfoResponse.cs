// Decompiled with JetBrains decompiler
// Type: Protos.NewYearInfoResponse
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

public sealed class NewYearInfoResponse : 
  IMessage<NewYearInfoResponse>,
  IMessage,
  IEquatable<NewYearInfoResponse>,
  IDeepCloneable<NewYearInfoResponse>
{
  private static readonly MessageParser<NewYearInfoResponse> _parser = new MessageParser<NewYearInfoResponse>((Func<NewYearInfoResponse>) (() => new NewYearInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CurrentQuestIDFieldNumber = 1;
  private int currentQuestID_;
  public const int OpenNodeFieldNumber = 2;
  private static readonly FieldCodec<NodeInfo> _repeated_openNode_codec = FieldCodec.ForMessage<NodeInfo>(18U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> openNode_ = new RepeatedField<NodeInfo>();
  public const int OpenLevelFieldNumber = 3;
  private int openLevel_;

  [DebuggerNonUserCode]
  public static MessageParser<NewYearInfoResponse> Parser => NewYearInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[220];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NewYearInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public NewYearInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public NewYearInfoResponse(NewYearInfoResponse other)
    : this()
  {
    this.currentQuestID_ = other.currentQuestID_;
    this.openNode_ = other.openNode_.Clone();
    this.openLevel_ = other.openLevel_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NewYearInfoResponse Clone() => new NewYearInfoResponse(this);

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
  public override bool Equals(object other) => this.Equals(other as NewYearInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(NewYearInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CurrentQuestID == other.CurrentQuestID && this.openNode_.Equals(other.openNode_) && this.OpenLevel == other.OpenLevel && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    int hashCode1 = num1 ^ this.openNode_.GetHashCode();
    if (this.OpenLevel != 0)
    {
      int num4 = hashCode1;
      num2 = this.OpenLevel;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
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
    this.openNode_.WriteTo(output, NewYearInfoResponse._repeated_openNode_codec);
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
    int num = 0;
    if (this.CurrentQuestID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentQuestID);
    int size = num + this.openNode_.CalculateSize(NewYearInfoResponse._repeated_openNode_codec);
    if (this.OpenLevel != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.OpenLevel);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NewYearInfoResponse other)
  {
    if (other == null)
      return;
    if (other.CurrentQuestID != 0)
      this.CurrentQuestID = other.CurrentQuestID;
    this.openNode_.Add((IEnumerable<NodeInfo>) other.openNode_);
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
        case 18:
          this.openNode_.AddEntriesFrom(input, NewYearInfoResponse._repeated_openNode_codec);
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

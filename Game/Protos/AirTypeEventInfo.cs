// Decompiled with JetBrains decompiler
// Type: Protos.AirTypeEventInfo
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

public sealed class AirTypeEventInfo : 
  IMessage<AirTypeEventInfo>,
  IMessage,
  IEquatable<AirTypeEventInfo>,
  IDeepCloneable<AirTypeEventInfo>
{
  private static readonly MessageParser<AirTypeEventInfo> _parser = new MessageParser<AirTypeEventInfo>((Func<AirTypeEventInfo>) (() => new AirTypeEventInfo()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int CurrentQuestIDFieldNumber = 2;
  private int currentQuestID_;
  public const int OpenNodeFieldNumber = 3;
  private static readonly FieldCodec<NodeInfo> _repeated_openNode_codec = FieldCodec.ForMessage<NodeInfo>(26U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> openNode_ = new RepeatedField<NodeInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<AirTypeEventInfo> Parser => AirTypeEventInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[43];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AirTypeEventInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public AirTypeEventInfo()
  {
  }

  [DebuggerNonUserCode]
  public AirTypeEventInfo(AirTypeEventInfo other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.currentQuestID_ = other.currentQuestID_;
    this.openNode_ = other.openNode_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AirTypeEventInfo Clone() => new AirTypeEventInfo(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public int CurrentQuestID
  {
    get => this.currentQuestID_;
    set => this.currentQuestID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> OpenNode => this.openNode_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AirTypeEventInfo);

  [DebuggerNonUserCode]
  public bool Equals(AirTypeEventInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.CurrentQuestID == other.CurrentQuestID && this.openNode_.Equals(other.openNode_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.EventID != 0)
    {
      int num3 = num1;
      num2 = this.EventID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.CurrentQuestID != 0)
    {
      int num4 = num1;
      num2 = this.CurrentQuestID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.openNode_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    if (this.CurrentQuestID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CurrentQuestID);
    }
    this.openNode_.WriteTo(output, AirTypeEventInfo._repeated_openNode_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.EventID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    if (this.CurrentQuestID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentQuestID);
    int size = num + this.openNode_.CalculateSize(AirTypeEventInfo._repeated_openNode_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AirTypeEventInfo other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.CurrentQuestID != 0)
      this.CurrentQuestID = other.CurrentQuestID;
    this.openNode_.Add((IEnumerable<NodeInfo>) other.openNode_);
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
          this.EventID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.CurrentQuestID = input.ReadInt32();
          continue;
        case 26:
          this.openNode_.AddEntriesFrom(input, AirTypeEventInfo._repeated_openNode_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.AirEventInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class AirEventInfo : 
  IMessage<AirEventInfo>,
  IMessage,
  IEquatable<AirEventInfo>,
  IDeepCloneable<AirEventInfo>
{
  private static readonly MessageParser<AirEventInfo> _parser = new MessageParser<AirEventInfo>((Func<AirEventInfo>) (() => new AirEventInfo()));
  private UnknownFieldSet _unknownFields;
  public const int CurrentQuestIDFieldNumber = 1;
  private int currentQuestID_;

  [DebuggerNonUserCode]
  public static MessageParser<AirEventInfo> Parser => AirEventInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[36];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AirEventInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public AirEventInfo()
  {
  }

  [DebuggerNonUserCode]
  public AirEventInfo(AirEventInfo other)
    : this()
  {
    this.currentQuestID_ = other.currentQuestID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AirEventInfo Clone() => new AirEventInfo(this);

  [DebuggerNonUserCode]
  public int CurrentQuestID
  {
    get => this.currentQuestID_;
    set => this.currentQuestID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AirEventInfo);

  [DebuggerNonUserCode]
  public bool Equals(AirEventInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CurrentQuestID == other.CurrentQuestID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.CurrentQuestID != 0)
      hashCode ^= this.CurrentQuestID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AirEventInfo other)
  {
    if (other == null)
      return;
    if (other.CurrentQuestID != 0)
      this.CurrentQuestID = other.CurrentQuestID;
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
        this.CurrentQuestID = input.ReadInt32();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.AirTypeEventInfoPush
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

public sealed class AirTypeEventInfoPush : 
  IMessage<AirTypeEventInfoPush>,
  IMessage,
  IEquatable<AirTypeEventInfoPush>,
  IDeepCloneable<AirTypeEventInfoPush>
{
  private static readonly MessageParser<AirTypeEventInfoPush> _parser = new MessageParser<AirTypeEventInfoPush>((Func<AirTypeEventInfoPush>) (() => new AirTypeEventInfoPush()));
  private UnknownFieldSet _unknownFields;
  public const int InfoFieldNumber = 1;
  private AirTypeEventInfo info_;
  public const int QuestDataFieldNumber = 2;
  private static readonly FieldCodec<ShowQuestData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestData>(18U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> questData_ = new RepeatedField<ShowQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<AirTypeEventInfoPush> Parser => AirTypeEventInfoPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[45];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AirTypeEventInfoPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public AirTypeEventInfoPush()
  {
  }

  [DebuggerNonUserCode]
  public AirTypeEventInfoPush(AirTypeEventInfoPush other)
    : this()
  {
    this.info_ = other.info_ != null ? other.info_.Clone() : (AirTypeEventInfo) null;
    this.questData_ = other.questData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AirTypeEventInfoPush Clone() => new AirTypeEventInfoPush(this);

  [DebuggerNonUserCode]
  public AirTypeEventInfo Info
  {
    get => this.info_;
    set => this.info_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AirTypeEventInfoPush);

  [DebuggerNonUserCode]
  public bool Equals(AirTypeEventInfoPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Info, (object) other.Info) && this.questData_.Equals(other.questData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.info_ != null)
      num ^= this.Info.GetHashCode();
    int hashCode = num ^ this.questData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.info_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Info);
    }
    this.questData_.WriteTo(output, AirTypeEventInfoPush._repeated_questData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.info_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Info);
    int size = num + this.questData_.CalculateSize(AirTypeEventInfoPush._repeated_questData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AirTypeEventInfoPush other)
  {
    if (other == null)
      return;
    if (other.info_ != null)
    {
      if (this.info_ == null)
        this.Info = new AirTypeEventInfo();
      this.Info.MergeFrom(other.Info);
    }
    this.questData_.Add((IEnumerable<ShowQuestData>) other.questData_);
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
        case 10:
          if (this.info_ == null)
            this.Info = new AirTypeEventInfo();
          input.ReadMessage((IMessage) this.Info);
          continue;
        case 18:
          this.questData_.AddEntriesFrom(input, AirTypeEventInfoPush._repeated_questData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

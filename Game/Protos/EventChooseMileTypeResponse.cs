// Decompiled with JetBrains decompiler
// Type: Protos.EventChooseMileTypeResponse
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

public sealed class EventChooseMileTypeResponse : 
  IMessage<EventChooseMileTypeResponse>,
  IMessage,
  IEquatable<EventChooseMileTypeResponse>,
  IDeepCloneable<EventChooseMileTypeResponse>
{
  private static readonly MessageParser<EventChooseMileTypeResponse> _parser = new MessageParser<EventChooseMileTypeResponse>((Func<EventChooseMileTypeResponse>) (() => new EventChooseMileTypeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MileInfoFieldNumber = 1;
  private MileInfoByEvent mileInfo_;
  public const int InteractionStateListFieldNumber = 2;
  private static readonly FieldCodec<InteractionState> _repeated_interactionStateList_codec = FieldCodec.ForMessage<InteractionState>(18U, InteractionState.Parser);
  private readonly RepeatedField<InteractionState> interactionStateList_ = new RepeatedField<InteractionState>();

  [DebuggerNonUserCode]
  public static MessageParser<EventChooseMileTypeResponse> Parser
  {
    get => EventChooseMileTypeResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => EventReflection.Descriptor.MessageTypes[64 /*0x40*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventChooseMileTypeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventChooseMileTypeResponse()
  {
  }

  [DebuggerNonUserCode]
  public EventChooseMileTypeResponse(EventChooseMileTypeResponse other)
    : this()
  {
    this.mileInfo_ = other.mileInfo_ != null ? other.mileInfo_.Clone() : (MileInfoByEvent) null;
    this.interactionStateList_ = other.interactionStateList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventChooseMileTypeResponse Clone() => new EventChooseMileTypeResponse(this);

  [DebuggerNonUserCode]
  public MileInfoByEvent MileInfo
  {
    get => this.mileInfo_;
    set => this.mileInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<InteractionState> InteractionStateList => this.interactionStateList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventChooseMileTypeResponse);

  [DebuggerNonUserCode]
  public bool Equals(EventChooseMileTypeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.MileInfo, (object) other.MileInfo) && this.interactionStateList_.Equals(other.interactionStateList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.mileInfo_ != null)
      num ^= this.MileInfo.GetHashCode();
    int hashCode = num ^ this.interactionStateList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.mileInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.MileInfo);
    }
    this.interactionStateList_.WriteTo(output, EventChooseMileTypeResponse._repeated_interactionStateList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.mileInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.MileInfo);
    int size = num + this.interactionStateList_.CalculateSize(EventChooseMileTypeResponse._repeated_interactionStateList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventChooseMileTypeResponse other)
  {
    if (other == null)
      return;
    if (other.mileInfo_ != null)
    {
      if (this.mileInfo_ == null)
        this.MileInfo = new MileInfoByEvent();
      this.MileInfo.MergeFrom(other.MileInfo);
    }
    this.interactionStateList_.Add((IEnumerable<InteractionState>) other.interactionStateList_);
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
          if (this.mileInfo_ == null)
            this.MileInfo = new MileInfoByEvent();
          input.ReadMessage((IMessage) this.MileInfo);
          continue;
        case 18:
          this.interactionStateList_.AddEntriesFrom(input, EventChooseMileTypeResponse._repeated_interactionStateList_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

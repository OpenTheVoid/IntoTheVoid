// Decompiled with JetBrains decompiler
// Type: Protos.InteractionState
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

public sealed class InteractionState : 
  IMessage<InteractionState>,
  IMessage,
  IEquatable<InteractionState>,
  IDeepCloneable<InteractionState>
{
  private static readonly MessageParser<InteractionState> _parser = new MessageParser<InteractionState>((Func<InteractionState>) (() => new InteractionState()));
  private UnknownFieldSet _unknownFields;
  public const int InteractionIDFieldNumber = 1;
  private int interactionID_;
  public const int StateIDListFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_stateIDList_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> stateIDList_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<InteractionState> Parser => InteractionState._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[136];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => InteractionState.Descriptor;
  }

  [DebuggerNonUserCode]
  public InteractionState()
  {
  }

  [DebuggerNonUserCode]
  public InteractionState(InteractionState other)
    : this()
  {
    this.interactionID_ = other.interactionID_;
    this.stateIDList_ = other.stateIDList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public InteractionState Clone() => new InteractionState(this);

  [DebuggerNonUserCode]
  public int InteractionID
  {
    get => this.interactionID_;
    set => this.interactionID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> StateIDList => this.stateIDList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as InteractionState);

  [DebuggerNonUserCode]
  public bool Equals(InteractionState other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.InteractionID == other.InteractionID && this.stateIDList_.Equals(other.stateIDList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.InteractionID != 0)
      num ^= this.InteractionID.GetHashCode();
    int hashCode = num ^ this.stateIDList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.InteractionID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.InteractionID);
    }
    this.stateIDList_.WriteTo(output, InteractionState._repeated_stateIDList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.InteractionID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.InteractionID);
    int size = num + this.stateIDList_.CalculateSize(InteractionState._repeated_stateIDList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(InteractionState other)
  {
    if (other == null)
      return;
    if (other.InteractionID != 0)
      this.InteractionID = other.InteractionID;
    this.stateIDList_.Add((IEnumerable<int>) other.stateIDList_);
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
          this.InteractionID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.stateIDList_.AddEntriesFrom(input, InteractionState._repeated_stateIDList_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.InteractionStateListResponse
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

public sealed class InteractionStateListResponse : 
  IMessage<InteractionStateListResponse>,
  IMessage,
  IEquatable<InteractionStateListResponse>,
  IDeepCloneable<InteractionStateListResponse>
{
  private static readonly MessageParser<InteractionStateListResponse> _parser = new MessageParser<InteractionStateListResponse>((Func<InteractionStateListResponse>) (() => new InteractionStateListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InteractionStateListFieldNumber = 1;
  private static readonly FieldCodec<InteractionState> _repeated_interactionStateList_codec = FieldCodec.ForMessage<InteractionState>(10U, InteractionState.Parser);
  private readonly RepeatedField<InteractionState> interactionStateList_ = new RepeatedField<InteractionState>();

  [DebuggerNonUserCode]
  public static MessageParser<InteractionStateListResponse> Parser
  {
    get => InteractionStateListResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[138];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => InteractionStateListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public InteractionStateListResponse()
  {
  }

  [DebuggerNonUserCode]
  public InteractionStateListResponse(InteractionStateListResponse other)
    : this()
  {
    this.interactionStateList_ = other.interactionStateList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public InteractionStateListResponse Clone() => new InteractionStateListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<InteractionState> InteractionStateList => this.interactionStateList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as InteractionStateListResponse);

  [DebuggerNonUserCode]
  public bool Equals(InteractionStateListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.interactionStateList_.Equals(other.interactionStateList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.interactionStateList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.interactionStateList_.WriteTo(output, InteractionStateListResponse._repeated_interactionStateList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.interactionStateList_.CalculateSize(InteractionStateListResponse._repeated_interactionStateList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(InteractionStateListResponse other)
  {
    if (other == null)
      return;
    this.interactionStateList_.Add((IEnumerable<InteractionState>) other.interactionStateList_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.interactionStateList_.AddEntriesFrom(input, InteractionStateListResponse._repeated_interactionStateList_codec);
    }
  }
}

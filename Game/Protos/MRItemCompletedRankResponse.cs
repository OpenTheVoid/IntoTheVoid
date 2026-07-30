// Decompiled with JetBrains decompiler
// Type: Protos.MRItemCompletedRankResponse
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

public sealed class MRItemCompletedRankResponse : 
  IMessage<MRItemCompletedRankResponse>,
  IMessage,
  IEquatable<MRItemCompletedRankResponse>,
  IDeepCloneable<MRItemCompletedRankResponse>
{
  private static readonly MessageParser<MRItemCompletedRankResponse> _parser = new MessageParser<MRItemCompletedRankResponse>((Func<MRItemCompletedRankResponse>) (() => new MRItemCompletedRankResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MRPackItemsFieldNumber = 1;
  private static readonly FieldCodec<MRPackItem> _repeated_mRPackItems_codec = FieldCodec.ForMessage<MRPackItem>(10U, MRPackItem.Parser);
  private readonly RepeatedField<MRPackItem> mRPackItems_ = new RepeatedField<MRPackItem>();

  [DebuggerNonUserCode]
  public static MessageParser<MRItemCompletedRankResponse> Parser
  {
    get => MRItemCompletedRankResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[115];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MRItemCompletedRankResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MRItemCompletedRankResponse()
  {
  }

  [DebuggerNonUserCode]
  public MRItemCompletedRankResponse(MRItemCompletedRankResponse other)
    : this()
  {
    this.mRPackItems_ = other.mRPackItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MRItemCompletedRankResponse Clone() => new MRItemCompletedRankResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<MRPackItem> MRPackItems => this.mRPackItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MRItemCompletedRankResponse);

  [DebuggerNonUserCode]
  public bool Equals(MRItemCompletedRankResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.mRPackItems_.Equals(other.mRPackItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.mRPackItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.mRPackItems_.WriteTo(output, MRItemCompletedRankResponse._repeated_mRPackItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.mRPackItems_.CalculateSize(MRItemCompletedRankResponse._repeated_mRPackItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MRItemCompletedRankResponse other)
  {
    if (other == null)
      return;
    this.mRPackItems_.Add((IEnumerable<MRPackItem>) other.mRPackItems_);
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
        this.mRPackItems_.AddEntriesFrom(input, MRItemCompletedRankResponse._repeated_mRPackItems_codec);
    }
  }
}

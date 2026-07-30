// Decompiled with JetBrains decompiler
// Type: Protos.NoobBookInfoResponse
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

public sealed class NoobBookInfoResponse : 
  IMessage<NoobBookInfoResponse>,
  IMessage,
  IEquatable<NoobBookInfoResponse>,
  IDeepCloneable<NoobBookInfoResponse>
{
  private static readonly MessageParser<NoobBookInfoResponse> _parser = new MessageParser<NoobBookInfoResponse>((Func<NoobBookInfoResponse>) (() => new NoobBookInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MainNoobBookIDFieldNumber = 1;
  private int mainNoobBookID_;
  public const int RewardedFieldNumber = 2;
  private bool rewarded_;
  public const int NoobBookItemsFieldNumber = 3;
  private static readonly FieldCodec<NoobBookItem> _repeated_noobBookItems_codec = FieldCodec.ForMessage<NoobBookItem>(26U, NoobBookItem.Parser);
  private readonly RepeatedField<NoobBookItem> noobBookItems_ = new RepeatedField<NoobBookItem>();

  [DebuggerNonUserCode]
  public static MessageParser<NoobBookInfoResponse> Parser => NoobBookInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[24];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NoobBookInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public NoobBookInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public NoobBookInfoResponse(NoobBookInfoResponse other)
    : this()
  {
    this.mainNoobBookID_ = other.mainNoobBookID_;
    this.rewarded_ = other.rewarded_;
    this.noobBookItems_ = other.noobBookItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NoobBookInfoResponse Clone() => new NoobBookInfoResponse(this);

  [DebuggerNonUserCode]
  public int MainNoobBookID
  {
    get => this.mainNoobBookID_;
    set => this.mainNoobBookID_ = value;
  }

  [DebuggerNonUserCode]
  public bool Rewarded
  {
    get => this.rewarded_;
    set => this.rewarded_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<NoobBookItem> NoobBookItems => this.noobBookItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NoobBookInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(NoobBookInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MainNoobBookID == other.MainNoobBookID && this.Rewarded == other.Rewarded && this.noobBookItems_.Equals(other.noobBookItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.MainNoobBookID != 0)
      num ^= this.MainNoobBookID.GetHashCode();
    if (this.Rewarded)
      num ^= this.Rewarded.GetHashCode();
    int hashCode = num ^ this.noobBookItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.MainNoobBookID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.MainNoobBookID);
    }
    if (this.Rewarded)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.Rewarded);
    }
    this.noobBookItems_.WriteTo(output, NoobBookInfoResponse._repeated_noobBookItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.MainNoobBookID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.MainNoobBookID);
    if (this.Rewarded)
      num += 2;
    int size = num + this.noobBookItems_.CalculateSize(NoobBookInfoResponse._repeated_noobBookItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NoobBookInfoResponse other)
  {
    if (other == null)
      return;
    if (other.MainNoobBookID != 0)
      this.MainNoobBookID = other.MainNoobBookID;
    if (other.Rewarded)
      this.Rewarded = other.Rewarded;
    this.noobBookItems_.Add((IEnumerable<NoobBookItem>) other.noobBookItems_);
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
          this.MainNoobBookID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Rewarded = input.ReadBool();
          continue;
        case 26:
          this.noobBookItems_.AddEntriesFrom(input, NoobBookInfoResponse._repeated_noobBookItems_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

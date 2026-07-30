// Decompiled with JetBrains decompiler
// Type: Protos.CraftListResponse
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

public sealed class CraftListResponse : 
  IMessage<CraftListResponse>,
  IMessage,
  IEquatable<CraftListResponse>,
  IDeepCloneable<CraftListResponse>
{
  private static readonly MessageParser<CraftListResponse> _parser = new MessageParser<CraftListResponse>((Func<CraftListResponse>) (() => new CraftListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PendingEntriesFieldNumber = 1;
  private static readonly FieldCodec<CraftPendingEntry> _repeated_pendingEntries_codec = FieldCodec.ForMessage<CraftPendingEntry>(10U, CraftPendingEntry.Parser);
  private readonly RepeatedField<CraftPendingEntry> pendingEntries_ = new RepeatedField<CraftPendingEntry>();

  [DebuggerNonUserCode]
  public static MessageParser<CraftListResponse> Parser => CraftListResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[94];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CraftListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CraftListResponse()
  {
  }

  [DebuggerNonUserCode]
  public CraftListResponse(CraftListResponse other)
    : this()
  {
    this.pendingEntries_ = other.pendingEntries_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CraftListResponse Clone() => new CraftListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<CraftPendingEntry> PendingEntries => this.pendingEntries_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CraftListResponse);

  [DebuggerNonUserCode]
  public bool Equals(CraftListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.pendingEntries_.Equals(other.pendingEntries_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.pendingEntries_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.pendingEntries_.WriteTo(output, CraftListResponse._repeated_pendingEntries_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.pendingEntries_.CalculateSize(CraftListResponse._repeated_pendingEntries_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CraftListResponse other)
  {
    if (other == null)
      return;
    this.pendingEntries_.Add((IEnumerable<CraftPendingEntry>) other.pendingEntries_);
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
        this.pendingEntries_.AddEntriesFrom(input, CraftListResponse._repeated_pendingEntries_codec);
    }
  }
}

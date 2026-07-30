// Decompiled with JetBrains decompiler
// Type: Protos.CraftResponse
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

public sealed class CraftResponse : 
  IMessage<CraftResponse>,
  IMessage,
  IEquatable<CraftResponse>,
  IDeepCloneable<CraftResponse>
{
  private static readonly MessageParser<CraftResponse> _parser = new MessageParser<CraftResponse>((Func<CraftResponse>) (() => new CraftResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PendingEntryFieldNumber = 1;
  private CraftPendingEntry pendingEntry_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int UsedItemsFieldNumber = 3;
  private static readonly FieldCodec<BackPackItem> _repeated_usedItems_codec = FieldCodec.ForMessage<BackPackItem>(26U, BackPackItem.Parser);
  private readonly RepeatedField<BackPackItem> usedItems_ = new RepeatedField<BackPackItem>();

  [DebuggerNonUserCode]
  public static MessageParser<CraftResponse> Parser => CraftResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[92];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CraftResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CraftResponse()
  {
  }

  [DebuggerNonUserCode]
  public CraftResponse(CraftResponse other)
    : this()
  {
    this.pendingEntry_ = other.pendingEntry_ != null ? other.pendingEntry_.Clone() : (CraftPendingEntry) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.usedItems_ = other.usedItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CraftResponse Clone() => new CraftResponse(this);

  [DebuggerNonUserCode]
  public CraftPendingEntry PendingEntry
  {
    get => this.pendingEntry_;
    set => this.pendingEntry_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BackPackItem> UsedItems => this.usedItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CraftResponse);

  [DebuggerNonUserCode]
  public bool Equals(CraftResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.PendingEntry, (object) other.PendingEntry) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.usedItems_.Equals(other.usedItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.pendingEntry_ != null)
      num ^= this.PendingEntry.GetHashCode();
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.usedItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.pendingEntry_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.PendingEntry);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.usedItems_.WriteTo(output, CraftResponse._repeated_usedItems_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.pendingEntry_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PendingEntry);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.usedItems_.CalculateSize(CraftResponse._repeated_usedItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CraftResponse other)
  {
    if (other == null)
      return;
    if (other.pendingEntry_ != null)
    {
      if (this.pendingEntry_ == null)
        this.PendingEntry = new CraftPendingEntry();
      this.PendingEntry.MergeFrom(other.PendingEntry);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this.usedItems_.Add((IEnumerable<BackPackItem>) other.usedItems_);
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
          if (this.pendingEntry_ == null)
            this.PendingEntry = new CraftPendingEntry();
          input.ReadMessage((IMessage) this.PendingEntry);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 26:
          this.usedItems_.AddEntriesFrom(input, CraftResponse._repeated_usedItems_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.CraftPendingEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CraftPendingEntry : 
  IMessage<CraftPendingEntry>,
  IMessage,
  IEquatable<CraftPendingEntry>,
  IDeepCloneable<CraftPendingEntry>
{
  private static readonly MessageParser<CraftPendingEntry> _parser = new MessageParser<CraftPendingEntry>((Func<CraftPendingEntry>) (() => new CraftPendingEntry()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDFieldNumber = 1;
  private int itemID_;
  public const int CompleteTimeFieldNumber = 2;
  private long completeTime_;

  [DebuggerNonUserCode]
  public static MessageParser<CraftPendingEntry> Parser => CraftPendingEntry._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[90];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CraftPendingEntry.Descriptor;
  }

  [DebuggerNonUserCode]
  public CraftPendingEntry()
  {
  }

  [DebuggerNonUserCode]
  public CraftPendingEntry(CraftPendingEntry other)
    : this()
  {
    this.itemID_ = other.itemID_;
    this.completeTime_ = other.completeTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CraftPendingEntry Clone() => new CraftPendingEntry(this);

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public long CompleteTime
  {
    get => this.completeTime_;
    set => this.completeTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CraftPendingEntry);

  [DebuggerNonUserCode]
  public bool Equals(CraftPendingEntry other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemID == other.ItemID && this.CompleteTime == other.CompleteTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ItemID != 0)
      hashCode ^= this.ItemID.GetHashCode();
    if (this.CompleteTime != 0L)
      hashCode ^= this.CompleteTime.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemID);
    }
    if (this.CompleteTime != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.CompleteTime);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.CompleteTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.CompleteTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CraftPendingEntry other)
  {
    if (other == null)
      return;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.CompleteTime != 0L)
      this.CompleteTime = other.CompleteTime;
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
          this.ItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.CompleteTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

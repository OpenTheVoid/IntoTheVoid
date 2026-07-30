// Decompiled with JetBrains decompiler
// Type: Protos.ItemDropWorldPoolResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ItemDropWorldPoolResponse : 
  IMessage<ItemDropWorldPoolResponse>,
  IMessage,
  IEquatable<ItemDropWorldPoolResponse>,
  IDeepCloneable<ItemDropWorldPoolResponse>
{
  private static readonly MessageParser<ItemDropWorldPoolResponse> _parser = new MessageParser<ItemDropWorldPoolResponse>((Func<ItemDropWorldPoolResponse>) (() => new ItemDropWorldPoolResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemDropWorldPoolIDFieldNumber = 1;
  private int itemDropWorldPoolID_;
  public const int RefreshTimestampFieldNumber = 2;
  private long refreshTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<ItemDropWorldPoolResponse> Parser
  {
    get => ItemDropWorldPoolResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameReflection.Descriptor.MessageTypes[144 /*0x90*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ItemDropWorldPoolResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ItemDropWorldPoolResponse()
  {
  }

  [DebuggerNonUserCode]
  public ItemDropWorldPoolResponse(ItemDropWorldPoolResponse other)
    : this()
  {
    this.itemDropWorldPoolID_ = other.itemDropWorldPoolID_;
    this.refreshTimestamp_ = other.refreshTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ItemDropWorldPoolResponse Clone() => new ItemDropWorldPoolResponse(this);

  [DebuggerNonUserCode]
  public int ItemDropWorldPoolID
  {
    get => this.itemDropWorldPoolID_;
    set => this.itemDropWorldPoolID_ = value;
  }

  [DebuggerNonUserCode]
  public long RefreshTimestamp
  {
    get => this.refreshTimestamp_;
    set => this.refreshTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ItemDropWorldPoolResponse);

  [DebuggerNonUserCode]
  public bool Equals(ItemDropWorldPoolResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemDropWorldPoolID == other.ItemDropWorldPoolID && this.RefreshTimestamp == other.RefreshTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ItemDropWorldPoolID != 0)
      hashCode ^= this.ItemDropWorldPoolID.GetHashCode();
    if (this.RefreshTimestamp != 0L)
      hashCode ^= this.RefreshTimestamp.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ItemDropWorldPoolID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemDropWorldPoolID);
    }
    if (this.RefreshTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.RefreshTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemDropWorldPoolID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemDropWorldPoolID);
    if (this.RefreshTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.RefreshTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ItemDropWorldPoolResponse other)
  {
    if (other == null)
      return;
    if (other.ItemDropWorldPoolID != 0)
      this.ItemDropWorldPoolID = other.ItemDropWorldPoolID;
    if (other.RefreshTimestamp != 0L)
      this.RefreshTimestamp = other.RefreshTimestamp;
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
          this.ItemDropWorldPoolID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RefreshTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

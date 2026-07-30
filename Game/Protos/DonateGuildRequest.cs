// Decompiled with JetBrains decompiler
// Type: Protos.DonateGuildRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class DonateGuildRequest : 
  IMessage<DonateGuildRequest>,
  IMessage,
  IEquatable<DonateGuildRequest>,
  IDeepCloneable<DonateGuildRequest>
{
  private static readonly MessageParser<DonateGuildRequest> _parser = new MessageParser<DonateGuildRequest>((Func<DonateGuildRequest>) (() => new DonateGuildRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIdFieldNumber = 1;
  private int itemId_;
  public const int ItemNumFieldNumber = 2;
  private long itemNum_;

  [DebuggerNonUserCode]
  public static MessageParser<DonateGuildRequest> Parser => DonateGuildRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[29];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => DonateGuildRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public DonateGuildRequest()
  {
  }

  [DebuggerNonUserCode]
  public DonateGuildRequest(DonateGuildRequest other)
    : this()
  {
    this.itemId_ = other.itemId_;
    this.itemNum_ = other.itemNum_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public DonateGuildRequest Clone() => new DonateGuildRequest(this);

  [DebuggerNonUserCode]
  public int ItemId
  {
    get => this.itemId_;
    set => this.itemId_ = value;
  }

  [DebuggerNonUserCode]
  public long ItemNum
  {
    get => this.itemNum_;
    set => this.itemNum_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as DonateGuildRequest);

  [DebuggerNonUserCode]
  public bool Equals(DonateGuildRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemId == other.ItemId && this.ItemNum == other.ItemNum && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ItemId != 0)
      hashCode ^= this.ItemId.GetHashCode();
    if (this.ItemNum != 0L)
      hashCode ^= this.ItemNum.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ItemId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemId);
    }
    if (this.ItemNum != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.ItemNum);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemId);
    if (this.ItemNum != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ItemNum);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(DonateGuildRequest other)
  {
    if (other == null)
      return;
    if (other.ItemId != 0)
      this.ItemId = other.ItemId;
    if (other.ItemNum != 0L)
      this.ItemNum = other.ItemNum;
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
          this.ItemId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ItemNum = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

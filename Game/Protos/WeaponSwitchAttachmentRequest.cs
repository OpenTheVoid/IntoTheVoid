// Decompiled with JetBrains decompiler
// Type: Protos.WeaponSwitchAttachmentRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class WeaponSwitchAttachmentRequest : 
  IMessage<WeaponSwitchAttachmentRequest>,
  IMessage,
  IEquatable<WeaponSwitchAttachmentRequest>,
  IDeepCloneable<WeaponSwitchAttachmentRequest>
{
  private static readonly MessageParser<WeaponSwitchAttachmentRequest> _parser = new MessageParser<WeaponSwitchAttachmentRequest>((Func<WeaponSwitchAttachmentRequest>) (() => new WeaponSwitchAttachmentRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int SlotFieldNumber = 2;
  private int slot_;
  public const int AttachmentFieldNumber = 3;
  private int attachment_;

  [DebuggerNonUserCode]
  public static MessageParser<WeaponSwitchAttachmentRequest> Parser
  {
    get => WeaponSwitchAttachmentRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeaponSwitchAttachmentRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeaponSwitchAttachmentRequest()
  {
  }

  [DebuggerNonUserCode]
  public WeaponSwitchAttachmentRequest(WeaponSwitchAttachmentRequest other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.slot_ = other.slot_;
    this.attachment_ = other.attachment_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeaponSwitchAttachmentRequest Clone() => new WeaponSwitchAttachmentRequest(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int Slot
  {
    get => this.slot_;
    set => this.slot_ = value;
  }

  [DebuggerNonUserCode]
  public int Attachment
  {
    get => this.attachment_;
    set => this.attachment_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WeaponSwitchAttachmentRequest);

  [DebuggerNonUserCode]
  public bool Equals(WeaponSwitchAttachmentRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.Slot == other.Slot && this.Attachment == other.Attachment && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.SeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.SeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Slot != 0)
    {
      int num3 = hashCode1;
      num1 = this.Slot;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Attachment != 0)
    {
      int num4 = hashCode1;
      num1 = this.Attachment;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.Slot != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Slot);
    }
    if (this.Attachment != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Attachment);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.Slot != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Slot);
    if (this.Attachment != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Attachment);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WeaponSwitchAttachmentRequest other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.Slot != 0)
      this.Slot = other.Slot;
    if (other.Attachment != 0)
      this.Attachment = other.Attachment;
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
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Slot = input.ReadInt32();
          continue;
        case 24:
          this.Attachment = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

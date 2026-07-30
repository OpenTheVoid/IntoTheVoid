// Decompiled with JetBrains decompiler
// Type: Protos.FrameSetSlotSkillRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FrameSetSlotSkillRequest : 
  IMessage<FrameSetSlotSkillRequest>,
  IMessage,
  IEquatable<FrameSetSlotSkillRequest>,
  IDeepCloneable<FrameSetSlotSkillRequest>
{
  private static readonly MessageParser<FrameSetSlotSkillRequest> _parser = new MessageParser<FrameSetSlotSkillRequest>((Func<FrameSetSlotSkillRequest>) (() => new FrameSetSlotSkillRequest()));
  private UnknownFieldSet _unknownFields;
  public const int FrameSeqIDFieldNumber = 1;
  private int frameSeqID_;
  public const int SlotIDFieldNumber = 2;
  private int slotID_;
  public const int SkillIDFieldNumber = 3;
  private int skillID_;

  [DebuggerNonUserCode]
  public static MessageParser<FrameSetSlotSkillRequest> Parser => FrameSetSlotSkillRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FrameSetSlotSkillRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public FrameSetSlotSkillRequest()
  {
  }

  [DebuggerNonUserCode]
  public FrameSetSlotSkillRequest(FrameSetSlotSkillRequest other)
    : this()
  {
    this.frameSeqID_ = other.frameSeqID_;
    this.slotID_ = other.slotID_;
    this.skillID_ = other.skillID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FrameSetSlotSkillRequest Clone() => new FrameSetSlotSkillRequest(this);

  [DebuggerNonUserCode]
  public int FrameSeqID
  {
    get => this.frameSeqID_;
    set => this.frameSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int SlotID
  {
    get => this.slotID_;
    set => this.slotID_ = value;
  }

  [DebuggerNonUserCode]
  public int SkillID
  {
    get => this.skillID_;
    set => this.skillID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FrameSetSlotSkillRequest);

  [DebuggerNonUserCode]
  public bool Equals(FrameSetSlotSkillRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FrameSeqID == other.FrameSeqID && this.SlotID == other.SlotID && this.SkillID == other.SkillID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.FrameSeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.FrameSeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.SlotID != 0)
    {
      int num3 = hashCode1;
      num1 = this.SlotID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.SkillID != 0)
    {
      int num4 = hashCode1;
      num1 = this.SkillID;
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
    if (this.FrameSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.FrameSeqID);
    }
    if (this.SlotID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SlotID);
    }
    if (this.SkillID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.SkillID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.FrameSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FrameSeqID);
    if (this.SlotID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SlotID);
    if (this.SkillID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SkillID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FrameSetSlotSkillRequest other)
  {
    if (other == null)
      return;
    if (other.FrameSeqID != 0)
      this.FrameSeqID = other.FrameSeqID;
    if (other.SlotID != 0)
      this.SlotID = other.SlotID;
    if (other.SkillID != 0)
      this.SkillID = other.SkillID;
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
          this.FrameSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SlotID = input.ReadInt32();
          continue;
        case 24:
          this.SkillID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

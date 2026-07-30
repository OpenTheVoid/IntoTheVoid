// Decompiled with JetBrains decompiler
// Type: Protos.FrameSkillActiveRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FrameSkillActiveRequest : 
  IMessage<FrameSkillActiveRequest>,
  IMessage,
  IEquatable<FrameSkillActiveRequest>,
  IDeepCloneable<FrameSkillActiveRequest>
{
  private static readonly MessageParser<FrameSkillActiveRequest> _parser = new MessageParser<FrameSkillActiveRequest>((Func<FrameSkillActiveRequest>) (() => new FrameSkillActiveRequest()));
  private UnknownFieldSet _unknownFields;
  public const int FrameSeqIDFieldNumber = 1;
  private int frameSeqID_;
  public const int SkillIDFieldNumber = 2;
  private int skillID_;

  [DebuggerNonUserCode]
  public static MessageParser<FrameSkillActiveRequest> Parser => FrameSkillActiveRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FrameSkillActiveRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public FrameSkillActiveRequest()
  {
  }

  [DebuggerNonUserCode]
  public FrameSkillActiveRequest(FrameSkillActiveRequest other)
    : this()
  {
    this.frameSeqID_ = other.frameSeqID_;
    this.skillID_ = other.skillID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FrameSkillActiveRequest Clone() => new FrameSkillActiveRequest(this);

  [DebuggerNonUserCode]
  public int FrameSeqID
  {
    get => this.frameSeqID_;
    set => this.frameSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int SkillID
  {
    get => this.skillID_;
    set => this.skillID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FrameSkillActiveRequest);

  [DebuggerNonUserCode]
  public bool Equals(FrameSkillActiveRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FrameSeqID == other.FrameSeqID && this.SkillID == other.SkillID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.SkillID != 0)
    {
      int num3 = hashCode1;
      num1 = this.SkillID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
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
    if (this.SkillID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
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
    if (this.SkillID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SkillID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FrameSkillActiveRequest other)
  {
    if (other == null)
      return;
    if (other.FrameSeqID != 0)
      this.FrameSeqID = other.FrameSeqID;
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
          this.SkillID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

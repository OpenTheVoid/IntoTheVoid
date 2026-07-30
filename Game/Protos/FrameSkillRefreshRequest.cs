// Decompiled with JetBrains decompiler
// Type: Protos.FrameSkillRefreshRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FrameSkillRefreshRequest : 
  IMessage<FrameSkillRefreshRequest>,
  IMessage,
  IEquatable<FrameSkillRefreshRequest>,
  IDeepCloneable<FrameSkillRefreshRequest>
{
  private static readonly MessageParser<FrameSkillRefreshRequest> _parser = new MessageParser<FrameSkillRefreshRequest>((Func<FrameSkillRefreshRequest>) (() => new FrameSkillRefreshRequest()));
  private UnknownFieldSet _unknownFields;
  public const int FrameSeqIDFieldNumber = 1;
  private int frameSeqID_;
  public const int IsAllFieldNumber = 2;
  private bool isAll_;
  public const int SkillIDFieldNumber = 3;
  private int skillID_;
  public const int ToLevelFieldNumber = 4;
  private int toLevel_;

  [DebuggerNonUserCode]
  public static MessageParser<FrameSkillRefreshRequest> Parser => FrameSkillRefreshRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FrameSkillRefreshRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public FrameSkillRefreshRequest()
  {
  }

  [DebuggerNonUserCode]
  public FrameSkillRefreshRequest(FrameSkillRefreshRequest other)
    : this()
  {
    this.frameSeqID_ = other.frameSeqID_;
    this.isAll_ = other.isAll_;
    this.skillID_ = other.skillID_;
    this.toLevel_ = other.toLevel_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FrameSkillRefreshRequest Clone() => new FrameSkillRefreshRequest(this);

  [DebuggerNonUserCode]
  public int FrameSeqID
  {
    get => this.frameSeqID_;
    set => this.frameSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsAll
  {
    get => this.isAll_;
    set => this.isAll_ = value;
  }

  [DebuggerNonUserCode]
  public int SkillID
  {
    get => this.skillID_;
    set => this.skillID_ = value;
  }

  [DebuggerNonUserCode]
  public int ToLevel
  {
    get => this.toLevel_;
    set => this.toLevel_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FrameSkillRefreshRequest);

  [DebuggerNonUserCode]
  public bool Equals(FrameSkillRefreshRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FrameSeqID == other.FrameSeqID && this.IsAll == other.IsAll && this.SkillID == other.SkillID && this.ToLevel == other.ToLevel && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.IsAll)
      hashCode1 ^= this.IsAll.GetHashCode();
    if (this.SkillID != 0)
    {
      int num3 = hashCode1;
      num1 = this.SkillID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.ToLevel != 0)
    {
      int num4 = hashCode1;
      num1 = this.ToLevel;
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
    if (this.IsAll)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.IsAll);
    }
    if (this.SkillID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.SkillID);
    }
    if (this.ToLevel != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ToLevel);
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
    if (this.IsAll)
      size += 2;
    if (this.SkillID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SkillID);
    if (this.ToLevel != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ToLevel);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FrameSkillRefreshRequest other)
  {
    if (other == null)
      return;
    if (other.FrameSeqID != 0)
      this.FrameSeqID = other.FrameSeqID;
    if (other.IsAll)
      this.IsAll = other.IsAll;
    if (other.SkillID != 0)
      this.SkillID = other.SkillID;
    if (other.ToLevel != 0)
      this.ToLevel = other.ToLevel;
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
          this.IsAll = input.ReadBool();
          continue;
        case 24:
          this.SkillID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.ToLevel = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.CS_RandomSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_RandomSkill : 
  IMessage<CS_RandomSkill>,
  IMessage,
  IEquatable<CS_RandomSkill>,
  IDeepCloneable<CS_RandomSkill>
{
  private static readonly MessageParser<CS_RandomSkill> _parser = new MessageParser<CS_RandomSkill>((Func<CS_RandomSkill>) (() => new CS_RandomSkill()));
  private UnknownFieldSet _unknownFields;
  public const int SkillIdFieldNumber = 1;
  private int skillId_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_RandomSkill> Parser => CS_RandomSkill._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[13];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_RandomSkill.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_RandomSkill()
  {
  }

  [DebuggerNonUserCode]
  public CS_RandomSkill(CS_RandomSkill other)
    : this()
  {
    this.skillId_ = other.skillId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_RandomSkill Clone() => new CS_RandomSkill(this);

  [DebuggerNonUserCode]
  public int SkillId
  {
    get => this.skillId_;
    set => this.skillId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_RandomSkill);

  [DebuggerNonUserCode]
  public bool Equals(CS_RandomSkill other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SkillId == other.SkillId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SkillId != 0)
      hashCode ^= this.SkillId.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SkillId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SkillId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SkillId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SkillId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_RandomSkill other)
  {
    if (other == null)
      return;
    if (other.SkillId != 0)
      this.SkillId = other.SkillId;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.SkillId = input.ReadInt32();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.SquadInWheel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SquadInWheel : 
  IMessage<SquadInWheel>,
  IMessage,
  IEquatable<SquadInWheel>,
  IDeepCloneable<SquadInWheel>
{
  private static readonly MessageParser<SquadInWheel> _parser = new MessageParser<SquadInWheel>((Func<SquadInWheel>) (() => new SquadInWheel()));
  private UnknownFieldSet _unknownFields;
  public const int CampTypeFieldNumber = 1;
  private int campType_;
  public const int SeqIDFieldNumber = 2;
  private int seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<SquadInWheel> Parser => SquadInWheel._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[24];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SquadInWheel.Descriptor;
  }

  [DebuggerNonUserCode]
  public SquadInWheel()
  {
  }

  [DebuggerNonUserCode]
  public SquadInWheel(SquadInWheel other)
    : this()
  {
    this.campType_ = other.campType_;
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SquadInWheel Clone() => new SquadInWheel(this);

  [DebuggerNonUserCode]
  public int CampType
  {
    get => this.campType_;
    set => this.campType_ = value;
  }

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SquadInWheel);

  [DebuggerNonUserCode]
  public bool Equals(SquadInWheel other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CampType == other.CampType && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CampType != 0)
    {
      int num2 = hashCode1;
      num1 = this.CampType;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.SeqID != 0)
    {
      int num3 = hashCode1;
      num1 = this.SeqID;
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
    if (this.CampType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CampType);
    }
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CampType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CampType);
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SquadInWheel other)
  {
    if (other == null)
      return;
    if (other.CampType != 0)
      this.CampType = other.CampType;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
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
          this.CampType = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SeqID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

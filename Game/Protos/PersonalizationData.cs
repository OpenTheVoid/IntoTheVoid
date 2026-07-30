// Decompiled with JetBrains decompiler
// Type: Protos.PersonalizationData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PersonalizationData : 
  IMessage<PersonalizationData>,
  IMessage,
  IEquatable<PersonalizationData>,
  IDeepCloneable<PersonalizationData>
{
  private static readonly MessageParser<PersonalizationData> _parser = new MessageParser<PersonalizationData>((Func<PersonalizationData>) (() => new PersonalizationData()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private int id_;
  public const int ProgressFieldNumber = 2;
  private int progress_;
  public const int StatusFieldNumber = 3;
  private int status_;

  [DebuggerNonUserCode]
  public static MessageParser<PersonalizationData> Parser => PersonalizationData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[215];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PersonalizationData.Descriptor;
  }

  [DebuggerNonUserCode]
  public PersonalizationData()
  {
  }

  [DebuggerNonUserCode]
  public PersonalizationData(PersonalizationData other)
    : this()
  {
    this.id_ = other.id_;
    this.progress_ = other.progress_;
    this.status_ = other.status_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PersonalizationData Clone() => new PersonalizationData(this);

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public int Progress
  {
    get => this.progress_;
    set => this.progress_ = value;
  }

  [DebuggerNonUserCode]
  public int Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PersonalizationData);

  [DebuggerNonUserCode]
  public bool Equals(PersonalizationData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.Progress == other.Progress && this.Status == other.Status && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.Id != 0)
    {
      int num2 = hashCode1;
      num1 = this.Id;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Progress != 0)
    {
      int num3 = hashCode1;
      num1 = this.Progress;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Status != 0)
    {
      int num4 = hashCode1;
      num1 = this.Status;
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
    if (this.Id != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Id);
    }
    if (this.Progress != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Progress);
    }
    if (this.Status != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Status);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Id != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Id);
    if (this.Progress != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Progress);
    if (this.Status != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Status);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PersonalizationData other)
  {
    if (other == null)
      return;
    if (other.Id != 0)
      this.Id = other.Id;
    if (other.Progress != 0)
      this.Progress = other.Progress;
    if (other.Status != 0)
      this.Status = other.Status;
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
          this.Id = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Progress = input.ReadInt32();
          continue;
        case 24:
          this.Status = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

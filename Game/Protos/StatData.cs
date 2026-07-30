// Decompiled with JetBrains decompiler
// Type: Protos.StatData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class StatData : 
  IMessage<StatData>,
  IMessage,
  IEquatable<StatData>,
  IDeepCloneable<StatData>
{
  private static readonly MessageParser<StatData> _parser = new MessageParser<StatData>((Func<StatData>) (() => new StatData()));
  private UnknownFieldSet _unknownFields;
  public const int StatTypeFieldNumber = 1;
  private string statType_ = "";
  public const int ValueFieldNumber = 2;
  private int value_;

  [DebuggerNonUserCode]
  public static MessageParser<StatData> Parser => StatData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[61];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StatData.Descriptor;
  }

  [DebuggerNonUserCode]
  public StatData()
  {
  }

  [DebuggerNonUserCode]
  public StatData(StatData other)
    : this()
  {
    this.statType_ = other.statType_;
    this.value_ = other.value_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StatData Clone() => new StatData(this);

  [DebuggerNonUserCode]
  public string StatType
  {
    get => this.statType_;
    set => this.statType_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Value
  {
    get => this.value_;
    set => this.value_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StatData);

  [DebuggerNonUserCode]
  public bool Equals(StatData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.StatType != other.StatType) && this.Value == other.Value && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.StatType.Length != 0)
      hashCode ^= this.StatType.GetHashCode();
    if (this.Value != 0)
      hashCode ^= this.Value.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.StatType.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.StatType);
    }
    if (this.Value != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Value);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.StatType.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.StatType);
    if (this.Value != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Value);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StatData other)
  {
    if (other == null)
      return;
    if (other.StatType.Length != 0)
      this.StatType = other.StatType;
    if (other.Value != 0)
      this.Value = other.Value;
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
        case 10:
          this.StatType = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.Value = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

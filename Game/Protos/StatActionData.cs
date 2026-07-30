// Decompiled with JetBrains decompiler
// Type: Protos.StatActionData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class StatActionData : 
  IMessage<StatActionData>,
  IMessage,
  IEquatable<StatActionData>,
  IDeepCloneable<StatActionData>
{
  private static readonly MessageParser<StatActionData> _parser = new MessageParser<StatActionData>((Func<StatActionData>) (() => new StatActionData()));
  private UnknownFieldSet _unknownFields;
  public const int StatTypeFieldNumber = 1;
  private string statType_ = "";
  public const int ValueFieldNumber = 2;
  private int value_;
  public const int ActionTypeFieldNumber = 3;
  private StatActionType actionType_;

  [DebuggerNonUserCode]
  public static MessageParser<StatActionData> Parser => StatActionData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[49];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StatActionData.Descriptor;
  }

  [DebuggerNonUserCode]
  public StatActionData()
  {
  }

  [DebuggerNonUserCode]
  public StatActionData(StatActionData other)
    : this()
  {
    this.statType_ = other.statType_;
    this.value_ = other.value_;
    this.actionType_ = other.actionType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StatActionData Clone() => new StatActionData(this);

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
  public StatActionType ActionType
  {
    get => this.actionType_;
    set => this.actionType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StatActionData);

  [DebuggerNonUserCode]
  public bool Equals(StatActionData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.StatType != other.StatType) && this.Value == other.Value && this.ActionType == other.ActionType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.StatType.Length != 0)
      hashCode ^= this.StatType.GetHashCode();
    if (this.Value != 0)
      hashCode ^= this.Value.GetHashCode();
    if (this.ActionType != StatActionType.ActionTypeInvalid)
      hashCode ^= this.ActionType.GetHashCode();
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
    if (this.ActionType != StatActionType.ActionTypeInvalid)
    {
      output.WriteRawTag((byte) 24);
      output.WriteEnum((int) this.ActionType);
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
    if (this.ActionType != StatActionType.ActionTypeInvalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.ActionType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StatActionData other)
  {
    if (other == null)
      return;
    if (other.StatType.Length != 0)
      this.StatType = other.StatType;
    if (other.Value != 0)
      this.Value = other.Value;
    if (other.ActionType != StatActionType.ActionTypeInvalid)
      this.ActionType = other.ActionType;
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
        case 24:
          this.ActionType = (StatActionType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

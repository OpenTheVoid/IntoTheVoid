// Decompiled with JetBrains decompiler
// Type: Protos.C_SettleDataReq
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class C_SettleDataReq : 
  IMessage<C_SettleDataReq>,
  IMessage,
  IEquatable<C_SettleDataReq>,
  IDeepCloneable<C_SettleDataReq>
{
  private static readonly MessageParser<C_SettleDataReq> _parser = new MessageParser<C_SettleDataReq>((Func<C_SettleDataReq>) (() => new C_SettleDataReq()));
  private UnknownFieldSet _unknownFields;
  public const int StatDataFieldNumber = 1;
  private static readonly FieldCodec<C_SettleDataReq.Types.StatActionData> _repeated_statData_codec = FieldCodec.ForMessage<C_SettleDataReq.Types.StatActionData>(10U, C_SettleDataReq.Types.StatActionData.Parser);
  private readonly RepeatedField<C_SettleDataReq.Types.StatActionData> statData_ = new RepeatedField<C_SettleDataReq.Types.StatActionData>();

  [DebuggerNonUserCode]
  public static MessageParser<C_SettleDataReq> Parser => C_SettleDataReq._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[71];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => C_SettleDataReq.Descriptor;
  }

  [DebuggerNonUserCode]
  public C_SettleDataReq()
  {
  }

  [DebuggerNonUserCode]
  public C_SettleDataReq(C_SettleDataReq other)
    : this()
  {
    this.statData_ = other.statData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public C_SettleDataReq Clone() => new C_SettleDataReq(this);

  [DebuggerNonUserCode]
  public RepeatedField<C_SettleDataReq.Types.StatActionData> StatData => this.statData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as C_SettleDataReq);

  [DebuggerNonUserCode]
  public bool Equals(C_SettleDataReq other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.statData_.Equals(other.statData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.statData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.statData_.WriteTo(output, C_SettleDataReq._repeated_statData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.statData_.CalculateSize(C_SettleDataReq._repeated_statData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(C_SettleDataReq other)
  {
    if (other == null)
      return;
    this.statData_.Add((IEnumerable<C_SettleDataReq.Types.StatActionData>) other.statData_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.statData_.AddEntriesFrom(input, C_SettleDataReq._repeated_statData_codec);
    }
  }

  [DebuggerNonUserCode]
  public static class Types
  {
    public sealed class StatActionData : 
      IMessage<C_SettleDataReq.Types.StatActionData>,
      IMessage,
      IEquatable<C_SettleDataReq.Types.StatActionData>,
      IDeepCloneable<C_SettleDataReq.Types.StatActionData>
    {
      private static readonly MessageParser<C_SettleDataReq.Types.StatActionData> _parser = new MessageParser<C_SettleDataReq.Types.StatActionData>((Func<C_SettleDataReq.Types.StatActionData>) (() => new C_SettleDataReq.Types.StatActionData()));
      private UnknownFieldSet _unknownFields;
      public const int StatTypeFieldNumber = 1;
      private string statType_ = "";
      public const int ValueFieldNumber = 2;
      private int value_;
      public const int ActionTypeFieldNumber = 3;
      private int actionType_;

      [DebuggerNonUserCode]
      public static MessageParser<C_SettleDataReq.Types.StatActionData> Parser
      {
        get => C_SettleDataReq.Types.StatActionData._parser;
      }

      [DebuggerNonUserCode]
      public static MessageDescriptor Descriptor => C_SettleDataReq.Descriptor.NestedTypes[0];

      [DebuggerNonUserCode]
      MessageDescriptor IMessage.Descriptor
      {
        get => C_SettleDataReq.Types.StatActionData.Descriptor;
      }

      [DebuggerNonUserCode]
      public StatActionData()
      {
      }

      [DebuggerNonUserCode]
      public StatActionData(C_SettleDataReq.Types.StatActionData other)
        : this()
      {
        this.statType_ = other.statType_;
        this.value_ = other.value_;
        this.actionType_ = other.actionType_;
        this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
      }

      [DebuggerNonUserCode]
      public C_SettleDataReq.Types.StatActionData Clone()
      {
        return new C_SettleDataReq.Types.StatActionData(this);
      }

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
      public int ActionType
      {
        get => this.actionType_;
        set => this.actionType_ = value;
      }

      [DebuggerNonUserCode]
      public override bool Equals(object other)
      {
        return this.Equals(other as C_SettleDataReq.Types.StatActionData);
      }

      [DebuggerNonUserCode]
      public bool Equals(C_SettleDataReq.Types.StatActionData other)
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
        if (this.ActionType != 0)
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
        if (this.ActionType != 0)
        {
          output.WriteRawTag((byte) 24);
          output.WriteInt32(this.ActionType);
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
        if (this.ActionType != 0)
          size += 1 + CodedOutputStream.ComputeInt32Size(this.ActionType);
        if (this._unknownFields != null)
          size += this._unknownFields.CalculateSize();
        return size;
      }

      [DebuggerNonUserCode]
      public void MergeFrom(C_SettleDataReq.Types.StatActionData other)
      {
        if (other == null)
          return;
        if (other.StatType.Length != 0)
          this.StatType = other.StatType;
        if (other.Value != 0)
          this.Value = other.Value;
        if (other.ActionType != 0)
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
              this.ActionType = input.ReadInt32();
              continue;
            default:
              this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
              continue;
          }
        }
      }
    }
  }
}

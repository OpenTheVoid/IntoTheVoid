// Decompiled with JetBrains decompiler
// Type: Protos.C_ReportAttr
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

public sealed class C_ReportAttr : 
  IMessage<C_ReportAttr>,
  IMessage,
  IEquatable<C_ReportAttr>,
  IDeepCloneable<C_ReportAttr>
{
  private static readonly MessageParser<C_ReportAttr> _parser = new MessageParser<C_ReportAttr>((Func<C_ReportAttr>) (() => new C_ReportAttr()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int AttrsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_attrs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> attrs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<C_ReportAttr> Parser => C_ReportAttr._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[32 /*0x20*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => C_ReportAttr.Descriptor;
  }

  [DebuggerNonUserCode]
  public C_ReportAttr()
  {
  }

  [DebuggerNonUserCode]
  public C_ReportAttr(C_ReportAttr other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.attrs_ = other.attrs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public C_ReportAttr Clone() => new C_ReportAttr(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> Attrs => this.attrs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as C_ReportAttr);

  [DebuggerNonUserCode]
  public bool Equals(C_ReportAttr other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.attrs_.Equals(other.attrs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.NetworkedId != 0)
      num ^= this.NetworkedId.GetHashCode();
    int hashCode = num ^ this.attrs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    this.attrs_.WriteTo(output, C_ReportAttr._repeated_attrs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.NetworkedId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    int size = num + this.attrs_.CalculateSize(C_ReportAttr._repeated_attrs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(C_ReportAttr other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    this.attrs_.Add((IEnumerable<int>) other.attrs_);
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
          this.NetworkedId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.attrs_.AddEntriesFrom(input, C_ReportAttr._repeated_attrs_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

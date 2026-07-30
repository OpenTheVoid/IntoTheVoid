// Decompiled with JetBrains decompiler
// Type: Protos.SetNodeHiddenRequest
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

public sealed class SetNodeHiddenRequest : 
  IMessage<SetNodeHiddenRequest>,
  IMessage,
  IEquatable<SetNodeHiddenRequest>,
  IDeepCloneable<SetNodeHiddenRequest>
{
  private static readonly MessageParser<SetNodeHiddenRequest> _parser = new MessageParser<SetNodeHiddenRequest>((Func<SetNodeHiddenRequest>) (() => new SetNodeHiddenRequest()));
  private UnknownFieldSet _unknownFields;
  public const int NodeIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_nodeIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> nodeIDs_ = new RepeatedField<int>();
  public const int HiddenFieldNumber = 2;
  private bool hidden_;

  [DebuggerNonUserCode]
  public static MessageParser<SetNodeHiddenRequest> Parser => SetNodeHiddenRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetNodeHiddenRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetNodeHiddenRequest()
  {
  }

  [DebuggerNonUserCode]
  public SetNodeHiddenRequest(SetNodeHiddenRequest other)
    : this()
  {
    this.nodeIDs_ = other.nodeIDs_.Clone();
    this.hidden_ = other.hidden_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetNodeHiddenRequest Clone() => new SetNodeHiddenRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> NodeIDs => this.nodeIDs_;

  [DebuggerNonUserCode]
  public bool Hidden
  {
    get => this.hidden_;
    set => this.hidden_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetNodeHiddenRequest);

  [DebuggerNonUserCode]
  public bool Equals(SetNodeHiddenRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.nodeIDs_.Equals(other.nodeIDs_) && this.Hidden == other.Hidden && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.nodeIDs_.GetHashCode();
    if (this.Hidden)
      hashCode ^= this.Hidden.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.nodeIDs_.WriteTo(output, SetNodeHiddenRequest._repeated_nodeIDs_codec);
    if (this.Hidden)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.Hidden);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.nodeIDs_.CalculateSize(SetNodeHiddenRequest._repeated_nodeIDs_codec);
    if (this.Hidden)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetNodeHiddenRequest other)
  {
    if (other == null)
      return;
    this.nodeIDs_.Add((IEnumerable<int>) other.nodeIDs_);
    if (other.Hidden)
      this.Hidden = other.Hidden;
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
        case 10:
          this.nodeIDs_.AddEntriesFrom(input, SetNodeHiddenRequest._repeated_nodeIDs_codec);
          continue;
        case 16 /*0x10*/:
          this.Hidden = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

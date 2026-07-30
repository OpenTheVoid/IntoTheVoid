// Decompiled with JetBrains decompiler
// Type: Protos.SmeltObjectRequest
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

public sealed class SmeltObjectRequest : 
  IMessage<SmeltObjectRequest>,
  IMessage,
  IEquatable<SmeltObjectRequest>,
  IDeepCloneable<SmeltObjectRequest>
{
  private static readonly MessageParser<SmeltObjectRequest> _parser = new MessageParser<SmeltObjectRequest>((Func<SmeltObjectRequest>) (() => new SmeltObjectRequest()));
  private UnknownFieldSet _unknownFields;
  public const int FrameSeqIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_frameSeqIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> frameSeqIDs_ = new RepeatedField<int>();
  public const int WeaponSeqIDsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_weaponSeqIDs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> weaponSeqIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<SmeltObjectRequest> Parser => SmeltObjectRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SmeltObjectRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SmeltObjectRequest()
  {
  }

  [DebuggerNonUserCode]
  public SmeltObjectRequest(SmeltObjectRequest other)
    : this()
  {
    this.frameSeqIDs_ = other.frameSeqIDs_.Clone();
    this.weaponSeqIDs_ = other.weaponSeqIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SmeltObjectRequest Clone() => new SmeltObjectRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> FrameSeqIDs => this.frameSeqIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<int> WeaponSeqIDs => this.weaponSeqIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SmeltObjectRequest);

  [DebuggerNonUserCode]
  public bool Equals(SmeltObjectRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.frameSeqIDs_.Equals(other.frameSeqIDs_) && this.weaponSeqIDs_.Equals(other.weaponSeqIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.frameSeqIDs_.GetHashCode() ^ this.weaponSeqIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.frameSeqIDs_.WriteTo(output, SmeltObjectRequest._repeated_frameSeqIDs_codec);
    this.weaponSeqIDs_.WriteTo(output, SmeltObjectRequest._repeated_weaponSeqIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.frameSeqIDs_.CalculateSize(SmeltObjectRequest._repeated_frameSeqIDs_codec) + this.weaponSeqIDs_.CalculateSize(SmeltObjectRequest._repeated_weaponSeqIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SmeltObjectRequest other)
  {
    if (other == null)
      return;
    this.frameSeqIDs_.Add((IEnumerable<int>) other.frameSeqIDs_);
    this.weaponSeqIDs_.Add((IEnumerable<int>) other.weaponSeqIDs_);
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
          this.frameSeqIDs_.AddEntriesFrom(input, SmeltObjectRequest._repeated_frameSeqIDs_codec);
          continue;
        case 16 /*0x10*/:
        case 18:
          this.weaponSeqIDs_.AddEntriesFrom(input, SmeltObjectRequest._repeated_weaponSeqIDs_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

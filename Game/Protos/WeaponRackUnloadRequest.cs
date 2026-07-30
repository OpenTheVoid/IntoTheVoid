// Decompiled with JetBrains decompiler
// Type: Protos.WeaponRackUnloadRequest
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

public sealed class WeaponRackUnloadRequest : 
  IMessage<WeaponRackUnloadRequest>,
  IMessage,
  IEquatable<WeaponRackUnloadRequest>,
  IDeepCloneable<WeaponRackUnloadRequest>
{
  private static readonly MessageParser<WeaponRackUnloadRequest> _parser = new MessageParser<WeaponRackUnloadRequest>((Func<WeaponRackUnloadRequest>) (() => new WeaponRackUnloadRequest()));
  private UnknownFieldSet _unknownFields;
  public const int WeaponSeqIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_weaponSeqIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> weaponSeqIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<WeaponRackUnloadRequest> Parser => WeaponRackUnloadRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameReflection.Descriptor.MessageTypes[192 /*0xC0*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeaponRackUnloadRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeaponRackUnloadRequest()
  {
  }

  [DebuggerNonUserCode]
  public WeaponRackUnloadRequest(WeaponRackUnloadRequest other)
    : this()
  {
    this.weaponSeqIDs_ = other.weaponSeqIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeaponRackUnloadRequest Clone() => new WeaponRackUnloadRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> WeaponSeqIDs => this.weaponSeqIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WeaponRackUnloadRequest);

  [DebuggerNonUserCode]
  public bool Equals(WeaponRackUnloadRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.weaponSeqIDs_.Equals(other.weaponSeqIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.weaponSeqIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.weaponSeqIDs_.WriteTo(output, WeaponRackUnloadRequest._repeated_weaponSeqIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.weaponSeqIDs_.CalculateSize(WeaponRackUnloadRequest._repeated_weaponSeqIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WeaponRackUnloadRequest other)
  {
    if (other == null)
      return;
    this.weaponSeqIDs_.Add((IEnumerable<int>) other.weaponSeqIDs_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.weaponSeqIDs_.AddEntriesFrom(input, WeaponRackUnloadRequest._repeated_weaponSeqIDs_codec);
    }
  }
}

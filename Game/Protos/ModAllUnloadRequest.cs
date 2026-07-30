// Decompiled with JetBrains decompiler
// Type: Protos.ModAllUnloadRequest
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

public sealed class ModAllUnloadRequest : 
  IMessage<ModAllUnloadRequest>,
  IMessage,
  IEquatable<ModAllUnloadRequest>,
  IDeepCloneable<ModAllUnloadRequest>
{
  private static readonly MessageParser<ModAllUnloadRequest> _parser = new MessageParser<ModAllUnloadRequest>((Func<ModAllUnloadRequest>) (() => new ModAllUnloadRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ModSeqIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_modSeqIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> modSeqIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<ModAllUnloadRequest> Parser => ModAllUnloadRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModAllUnloadRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModAllUnloadRequest()
  {
  }

  [DebuggerNonUserCode]
  public ModAllUnloadRequest(ModAllUnloadRequest other)
    : this()
  {
    this.modSeqIDs_ = other.modSeqIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModAllUnloadRequest Clone() => new ModAllUnloadRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> ModSeqIDs => this.modSeqIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModAllUnloadRequest);

  [DebuggerNonUserCode]
  public bool Equals(ModAllUnloadRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.modSeqIDs_.Equals(other.modSeqIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.modSeqIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.modSeqIDs_.WriteTo(output, ModAllUnloadRequest._repeated_modSeqIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.modSeqIDs_.CalculateSize(ModAllUnloadRequest._repeated_modSeqIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModAllUnloadRequest other)
  {
    if (other == null)
      return;
    this.modSeqIDs_.Add((IEnumerable<int>) other.modSeqIDs_);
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
        this.modSeqIDs_.AddEntriesFrom(input, ModAllUnloadRequest._repeated_modSeqIDs_codec);
    }
  }
}

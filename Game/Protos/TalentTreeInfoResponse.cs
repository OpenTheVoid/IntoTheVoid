// Decompiled with JetBrains decompiler
// Type: Protos.TalentTreeInfoResponse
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

public sealed class TalentTreeInfoResponse : 
  IMessage<TalentTreeInfoResponse>,
  IMessage,
  IEquatable<TalentTreeInfoResponse>,
  IDeepCloneable<TalentTreeInfoResponse>
{
  private static readonly MessageParser<TalentTreeInfoResponse> _parser = new MessageParser<TalentTreeInfoResponse>((Func<TalentTreeInfoResponse>) (() => new TalentTreeInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TalentIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_talentIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> talentIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<TalentTreeInfoResponse> Parser => TalentTreeInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[146];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TalentTreeInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public TalentTreeInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public TalentTreeInfoResponse(TalentTreeInfoResponse other)
    : this()
  {
    this.talentIDs_ = other.talentIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TalentTreeInfoResponse Clone() => new TalentTreeInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> TalentIDs => this.talentIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TalentTreeInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(TalentTreeInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.talentIDs_.Equals(other.talentIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.talentIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.talentIDs_.WriteTo(output, TalentTreeInfoResponse._repeated_talentIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.talentIDs_.CalculateSize(TalentTreeInfoResponse._repeated_talentIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TalentTreeInfoResponse other)
  {
    if (other == null)
      return;
    this.talentIDs_.Add((IEnumerable<int>) other.talentIDs_);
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
        this.talentIDs_.AddEntriesFrom(input, TalentTreeInfoResponse._repeated_talentIDs_codec);
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.PetFreeResponse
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

public sealed class PetFreeResponse : 
  IMessage<PetFreeResponse>,
  IMessage,
  IEquatable<PetFreeResponse>,
  IDeepCloneable<PetFreeResponse>
{
  private static readonly MessageParser<PetFreeResponse> _parser = new MessageParser<PetFreeResponse>((Func<PetFreeResponse>) (() => new PetFreeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PetSeqIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_petSeqIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> petSeqIDs_ = new RepeatedField<int>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<PetFreeResponse> Parser => PetFreeResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[13];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetFreeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetFreeResponse()
  {
  }

  [DebuggerNonUserCode]
  public PetFreeResponse(PetFreeResponse other)
    : this()
  {
    this.petSeqIDs_ = other.petSeqIDs_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetFreeResponse Clone() => new PetFreeResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> PetSeqIDs => this.petSeqIDs_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetFreeResponse);

  [DebuggerNonUserCode]
  public bool Equals(PetFreeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.petSeqIDs_.Equals(other.petSeqIDs_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.petSeqIDs_.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.petSeqIDs_.WriteTo(output, PetFreeResponse._repeated_petSeqIDs_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.petSeqIDs_.CalculateSize(PetFreeResponse._repeated_petSeqIDs_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetFreeResponse other)
  {
    if (other == null)
      return;
    this.petSeqIDs_.Add((IEnumerable<int>) other.petSeqIDs_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          this.petSeqIDs_.AddEntriesFrom(input, PetFreeResponse._repeated_petSeqIDs_codec);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

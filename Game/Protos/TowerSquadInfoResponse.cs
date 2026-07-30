// Decompiled with JetBrains decompiler
// Type: Protos.TowerSquadInfoResponse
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

public sealed class TowerSquadInfoResponse : 
  IMessage<TowerSquadInfoResponse>,
  IMessage,
  IEquatable<TowerSquadInfoResponse>,
  IDeepCloneable<TowerSquadInfoResponse>
{
  private static readonly MessageParser<TowerSquadInfoResponse> _parser = new MessageParser<TowerSquadInfoResponse>((Func<TowerSquadInfoResponse>) (() => new TowerSquadInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int CurrentSquadIdxFieldNumber = 1;
  private int currentSquadIdx_;
  public const int SquadInfoFieldNumber = 2;
  private static readonly FieldCodec<TowerSquadFormat> _repeated_squadInfo_codec = FieldCodec.ForMessage<TowerSquadFormat>(18U, TowerSquadFormat.Parser);
  private readonly RepeatedField<TowerSquadFormat> squadInfo_ = new RepeatedField<TowerSquadFormat>();

  [DebuggerNonUserCode]
  public static MessageParser<TowerSquadInfoResponse> Parser => TowerSquadInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[32 /*0x20*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TowerSquadInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public TowerSquadInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public TowerSquadInfoResponse(TowerSquadInfoResponse other)
    : this()
  {
    this.currentSquadIdx_ = other.currentSquadIdx_;
    this.squadInfo_ = other.squadInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TowerSquadInfoResponse Clone() => new TowerSquadInfoResponse(this);

  [DebuggerNonUserCode]
  public int CurrentSquadIdx
  {
    get => this.currentSquadIdx_;
    set => this.currentSquadIdx_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<TowerSquadFormat> SquadInfo => this.squadInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TowerSquadInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(TowerSquadInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CurrentSquadIdx == other.CurrentSquadIdx && this.squadInfo_.Equals(other.squadInfo_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.CurrentSquadIdx != 0)
      num ^= this.CurrentSquadIdx.GetHashCode();
    int hashCode = num ^ this.squadInfo_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CurrentSquadIdx != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CurrentSquadIdx);
    }
    this.squadInfo_.WriteTo(output, TowerSquadInfoResponse._repeated_squadInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CurrentSquadIdx != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentSquadIdx);
    int size = num + this.squadInfo_.CalculateSize(TowerSquadInfoResponse._repeated_squadInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TowerSquadInfoResponse other)
  {
    if (other == null)
      return;
    if (other.CurrentSquadIdx != 0)
      this.CurrentSquadIdx = other.CurrentSquadIdx;
    this.squadInfo_.Add((IEnumerable<TowerSquadFormat>) other.squadInfo_);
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
          this.CurrentSquadIdx = input.ReadInt32();
          continue;
        case 18:
          this.squadInfo_.AddEntriesFrom(input, TowerSquadInfoResponse._repeated_squadInfo_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

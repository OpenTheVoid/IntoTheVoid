// Decompiled with JetBrains decompiler
// Type: Protos.S_SettleStatus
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

public sealed class S_SettleStatus : 
  IMessage<S_SettleStatus>,
  IMessage,
  IEquatable<S_SettleStatus>,
  IDeepCloneable<S_SettleStatus>
{
  private static readonly MessageParser<S_SettleStatus> _parser = new MessageParser<S_SettleStatus>((Func<S_SettleStatus>) (() => new S_SettleStatus()));
  private UnknownFieldSet _unknownFields;
  public const int VoteFieldNumber = 1;
  private static readonly MapField<string, S_SettleStatus.Types.VoteType>.Codec _map_vote_codec = new MapField<string, S_SettleStatus.Types.VoteType>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForEnum<S_SettleStatus.Types.VoteType>(16U /*0x10*/, (Func<S_SettleStatus.Types.VoteType, int>) (x => (int) x), (Func<int, S_SettleStatus.Types.VoteType>) (x => (S_SettleStatus.Types.VoteType) x), S_SettleStatus.Types.VoteType.None), 10U);
  private readonly MapField<string, S_SettleStatus.Types.VoteType> vote_ = new MapField<string, S_SettleStatus.Types.VoteType>();
  public const int DeadlineFieldNumber = 2;
  private int deadline_;

  [DebuggerNonUserCode]
  public static MessageParser<S_SettleStatus> Parser => S_SettleStatus._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[22];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_SettleStatus.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_SettleStatus()
  {
  }

  [DebuggerNonUserCode]
  public S_SettleStatus(S_SettleStatus other)
    : this()
  {
    this.vote_ = other.vote_.Clone();
    this.deadline_ = other.deadline_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_SettleStatus Clone() => new S_SettleStatus(this);

  [DebuggerNonUserCode]
  public MapField<string, S_SettleStatus.Types.VoteType> Vote => this.vote_;

  [DebuggerNonUserCode]
  public int Deadline
  {
    get => this.deadline_;
    set => this.deadline_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_SettleStatus);

  [DebuggerNonUserCode]
  public bool Equals(S_SettleStatus other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Vote.Equals(other.Vote) && this.Deadline == other.Deadline && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.Vote.GetHashCode();
    if (this.Deadline != 0)
      hashCode ^= this.Deadline.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.vote_.WriteTo(output, S_SettleStatus._map_vote_codec);
    if (this.Deadline != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Deadline);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.vote_.CalculateSize(S_SettleStatus._map_vote_codec);
    if (this.Deadline != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Deadline);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_SettleStatus other)
  {
    if (other == null)
      return;
    this.vote_.Add((IDictionary<string, S_SettleStatus.Types.VoteType>) other.vote_);
    if (other.Deadline != 0)
      this.Deadline = other.Deadline;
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
          this.vote_.AddEntriesFrom(input, S_SettleStatus._map_vote_codec);
          continue;
        case 16 /*0x10*/:
          this.Deadline = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }

  [DebuggerNonUserCode]
  public static class Types
  {
    public enum VoteType
    {
      [OriginalName("none")] None,
      [OriginalName("continue")] Continue,
      [OriginalName("leave")] Leave,
    }
  }
}

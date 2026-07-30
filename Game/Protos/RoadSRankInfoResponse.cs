// Decompiled with JetBrains decompiler
// Type: Protos.RoadSRankInfoResponse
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

public sealed class RoadSRankInfoResponse : 
  IMessage<RoadSRankInfoResponse>,
  IMessage,
  IEquatable<RoadSRankInfoResponse>,
  IDeepCloneable<RoadSRankInfoResponse>
{
  private static readonly MessageParser<RoadSRankInfoResponse> _parser = new MessageParser<RoadSRankInfoResponse>((Func<RoadSRankInfoResponse>) (() => new RoadSRankInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardedRankFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_rewardedRank_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> rewardedRank_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<RoadSRankInfoResponse> Parser => RoadSRankInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => RoadSRankReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RoadSRankInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RoadSRankInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public RoadSRankInfoResponse(RoadSRankInfoResponse other)
    : this()
  {
    this.rewardedRank_ = other.rewardedRank_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RoadSRankInfoResponse Clone() => new RoadSRankInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> RewardedRank => this.rewardedRank_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RoadSRankInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(RoadSRankInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.rewardedRank_.Equals(other.rewardedRank_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.rewardedRank_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.rewardedRank_.WriteTo(output, RoadSRankInfoResponse._repeated_rewardedRank_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.rewardedRank_.CalculateSize(RoadSRankInfoResponse._repeated_rewardedRank_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RoadSRankInfoResponse other)
  {
    if (other == null)
      return;
    this.rewardedRank_.Add((IEnumerable<int>) other.rewardedRank_);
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
        this.rewardedRank_.AddEntriesFrom(input, RoadSRankInfoResponse._repeated_rewardedRank_codec);
    }
  }
}

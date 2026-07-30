// Decompiled with JetBrains decompiler
// Type: Protos.ReservationRewardInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReservationRewardInfoResponse : 
  IMessage<ReservationRewardInfoResponse>,
  IMessage,
  IEquatable<ReservationRewardInfoResponse>,
  IDeepCloneable<ReservationRewardInfoResponse>
{
  private static readonly MessageParser<ReservationRewardInfoResponse> _parser = new MessageParser<ReservationRewardInfoResponse>((Func<ReservationRewardInfoResponse>) (() => new ReservationRewardInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RewardedFieldNumber = 1;
  private bool rewarded_;

  [DebuggerNonUserCode]
  public static MessageParser<ReservationRewardInfoResponse> Parser
  {
    get => ReservationRewardInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReservationRewardInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReservationRewardInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReservationRewardInfoResponse(ReservationRewardInfoResponse other)
    : this()
  {
    this.rewarded_ = other.rewarded_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReservationRewardInfoResponse Clone() => new ReservationRewardInfoResponse(this);

  [DebuggerNonUserCode]
  public bool Rewarded
  {
    get => this.rewarded_;
    set => this.rewarded_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReservationRewardInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReservationRewardInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Rewarded == other.Rewarded && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Rewarded)
      hashCode ^= this.Rewarded.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Rewarded)
    {
      output.WriteRawTag((byte) 8);
      output.WriteBool(this.Rewarded);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Rewarded)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReservationRewardInfoResponse other)
  {
    if (other == null)
      return;
    if (other.Rewarded)
      this.Rewarded = other.Rewarded;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Rewarded = input.ReadBool();
    }
  }
}

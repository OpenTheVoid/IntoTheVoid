// Decompiled with JetBrains decompiler
// Type: Protos.GrowthRebateGetResponse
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

public sealed class GrowthRebateGetResponse : 
  IMessage<GrowthRebateGetResponse>,
  IMessage,
  IEquatable<GrowthRebateGetResponse>,
  IDeepCloneable<GrowthRebateGetResponse>
{
  private static readonly MessageParser<GrowthRebateGetResponse> _parser = new MessageParser<GrowthRebateGetResponse>((Func<GrowthRebateGetResponse>) (() => new GrowthRebateGetResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;
  public const int ClaimedLevelRewardFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_claimedLevelReward_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> claimedLevelReward_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<GrowthRebateGetResponse> Parser => GrowthRebateGetResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[30];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GrowthRebateGetResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GrowthRebateGetResponse()
  {
  }

  [DebuggerNonUserCode]
  public GrowthRebateGetResponse(GrowthRebateGetResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.claimedLevelReward_ = other.claimedLevelReward_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GrowthRebateGetResponse Clone() => new GrowthRebateGetResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> ClaimedLevelReward => this.claimedLevelReward_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GrowthRebateGetResponse);

  [DebuggerNonUserCode]
  public bool Equals(GrowthRebateGetResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.claimedLevelReward_.Equals(other.claimedLevelReward_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.claimedLevelReward_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.claimedLevelReward_.WriteTo(output, GrowthRebateGetResponse._repeated_claimedLevelReward_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.claimedLevelReward_.CalculateSize(GrowthRebateGetResponse._repeated_claimedLevelReward_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GrowthRebateGetResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this.claimedLevelReward_.Add((IEnumerable<int>) other.claimedLevelReward_);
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
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 16 /*0x10*/:
        case 18:
          this.claimedLevelReward_.AddEntriesFrom(input, GrowthRebateGetResponse._repeated_claimedLevelReward_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

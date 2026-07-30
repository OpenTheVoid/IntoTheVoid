// Decompiled with JetBrains decompiler
// Type: Protos.GamblePlayResponse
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

public sealed class GamblePlayResponse : 
  IMessage<GamblePlayResponse>,
  IMessage,
  IEquatable<GamblePlayResponse>,
  IDeepCloneable<GamblePlayResponse>
{
  private static readonly MessageParser<GamblePlayResponse> _parser = new MessageParser<GamblePlayResponse>((Func<GamblePlayResponse>) (() => new GamblePlayResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemsFieldNumber = 1;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int RewardsShowFieldNumber = 3;
  private static readonly FieldCodec<GambleRewardItem> _repeated_rewardsShow_codec = FieldCodec.ForMessage<GambleRewardItem>(26U, GambleRewardItem.Parser);
  private readonly RepeatedField<GambleRewardItem> rewardsShow_ = new RepeatedField<GambleRewardItem>();
  public const int PlayedTimesFieldNumber = 4;
  private int playedTimes_;

  [DebuggerNonUserCode]
  public static MessageParser<GamblePlayResponse> Parser => GamblePlayResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GambleReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GamblePlayResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GamblePlayResponse()
  {
  }

  [DebuggerNonUserCode]
  public GamblePlayResponse(GamblePlayResponse other)
    : this()
  {
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.rewardsShow_ = other.rewardsShow_.Clone();
    this.playedTimes_ = other.playedTimes_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GamblePlayResponse Clone() => new GamblePlayResponse(this);

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<GambleRewardItem> RewardsShow => this.rewardsShow_;

  [DebuggerNonUserCode]
  public int PlayedTimes
  {
    get => this.playedTimes_;
    set => this.playedTimes_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GamblePlayResponse);

  [DebuggerNonUserCode]
  public bool Equals(GamblePlayResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.rewardsShow_.Equals(other.rewardsShow_) && this.PlayedTimes == other.PlayedTimes && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.items_ != null)
      num ^= this.Items.GetHashCode();
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.rewardsShow_.GetHashCode();
    if (this.PlayedTimes != 0)
      hashCode ^= this.PlayedTimes.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.rewardsShow_.WriteTo(output, GamblePlayResponse._repeated_rewardsShow_codec);
    if (this.PlayedTimes != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.PlayedTimes);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.items_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.rewardsShow_.CalculateSize(GamblePlayResponse._repeated_rewardsShow_codec);
    if (this.PlayedTimes != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PlayedTimes);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GamblePlayResponse other)
  {
    if (other == null)
      return;
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this.rewardsShow_.Add((IEnumerable<GambleRewardItem>) other.rewardsShow_);
    if (other.PlayedTimes != 0)
      this.PlayedTimes = other.PlayedTimes;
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
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 26:
          this.rewardsShow_.AddEntriesFrom(input, GamblePlayResponse._repeated_rewardsShow_codec);
          continue;
        case 32 /*0x20*/:
          this.PlayedTimes = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

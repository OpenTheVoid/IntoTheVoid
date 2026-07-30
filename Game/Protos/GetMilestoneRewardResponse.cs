// Decompiled with JetBrains decompiler
// Type: Protos.GetMilestoneRewardResponse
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

public sealed class GetMilestoneRewardResponse : 
  IMessage<GetMilestoneRewardResponse>,
  IMessage,
  IEquatable<GetMilestoneRewardResponse>,
  IDeepCloneable<GetMilestoneRewardResponse>
{
  private static readonly MessageParser<GetMilestoneRewardResponse> _parser = new MessageParser<GetMilestoneRewardResponse>((Func<GetMilestoneRewardResponse>) (() => new GetMilestoneRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int PickedRewardFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_pickedReward_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> pickedReward_ = new RepeatedField<int>();
  public const int ItemsFieldNumber = 3;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;
  public const int MileTypeFieldNumber = 5;
  private int mileType_;

  [DebuggerNonUserCode]
  public static MessageParser<GetMilestoneRewardResponse> Parser
  {
    get => GetMilestoneRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[81];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetMilestoneRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetMilestoneRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetMilestoneRewardResponse(GetMilestoneRewardResponse other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.pickedReward_ = other.pickedReward_.Clone();
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.mileType_ = other.mileType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetMilestoneRewardResponse Clone() => new GetMilestoneRewardResponse(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> PickedReward => this.pickedReward_;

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
  public int MileType
  {
    get => this.mileType_;
    set => this.mileType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetMilestoneRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetMilestoneRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.pickedReward_.Equals(other.pickedReward_) && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.MileType == other.MileType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.EventID != 0)
    {
      int num3 = num1;
      num2 = this.EventID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.pickedReward_.GetHashCode();
    if (this.items_ != null)
      hashCode1 ^= this.Items.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this.MileType != 0)
    {
      int num4 = hashCode1;
      num2 = this.MileType;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    this.pickedReward_.WriteTo(output, GetMilestoneRewardResponse._repeated_pickedReward_codec);
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.MileType != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.MileType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.EventID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    int size = num + this.pickedReward_.CalculateSize(GetMilestoneRewardResponse._repeated_pickedReward_codec);
    if (this.items_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.MileType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MileType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetMilestoneRewardResponse other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    this.pickedReward_.Add((IEnumerable<int>) other.pickedReward_);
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
    if (other.MileType != 0)
      this.MileType = other.MileType;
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
          this.EventID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.pickedReward_.AddEntriesFrom(input, GetMilestoneRewardResponse._repeated_pickedReward_codec);
          continue;
        case 26:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 34:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 40:
          this.MileType = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

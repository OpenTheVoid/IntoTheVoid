// Decompiled with JetBrains decompiler
// Type: Protos.ActivityPickRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ActivityPickRewardResponse : 
  IMessage<ActivityPickRewardResponse>,
  IMessage,
  IEquatable<ActivityPickRewardResponse>,
  IDeepCloneable<ActivityPickRewardResponse>
{
  private static readonly MessageParser<ActivityPickRewardResponse> _parser = new MessageParser<ActivityPickRewardResponse>((Func<ActivityPickRewardResponse>) (() => new ActivityPickRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PickRewardsFieldNumber = 1;
  private int pickRewards_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ActivityPickRewardResponse> Parser
  {
    get => ActivityPickRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ActivityShootReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ActivityPickRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ActivityPickRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public ActivityPickRewardResponse(ActivityPickRewardResponse other)
    : this()
  {
    this.pickRewards_ = other.pickRewards_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ActivityPickRewardResponse Clone() => new ActivityPickRewardResponse(this);

  [DebuggerNonUserCode]
  public int PickRewards
  {
    get => this.pickRewards_;
    set => this.pickRewards_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ActivityPickRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(ActivityPickRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.PickRewards == other.PickRewards && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PickRewards != 0)
      hashCode ^= this.PickRewards.GetHashCode();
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
    if (this.PickRewards != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.PickRewards);
    }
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
    int size = 0;
    if (this.PickRewards != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PickRewards);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ActivityPickRewardResponse other)
  {
    if (other == null)
      return;
    if (other.PickRewards != 0)
      this.PickRewards = other.PickRewards;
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
          this.PickRewards = input.ReadInt32();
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

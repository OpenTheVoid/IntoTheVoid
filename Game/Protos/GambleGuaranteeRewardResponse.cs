// Decompiled with JetBrains decompiler
// Type: Protos.GambleGuaranteeRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GambleGuaranteeRewardResponse : 
  IMessage<GambleGuaranteeRewardResponse>,
  IMessage,
  IEquatable<GambleGuaranteeRewardResponse>,
  IDeepCloneable<GambleGuaranteeRewardResponse>
{
  private static readonly MessageParser<GambleGuaranteeRewardResponse> _parser = new MessageParser<GambleGuaranteeRewardResponse>((Func<GambleGuaranteeRewardResponse>) (() => new GambleGuaranteeRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDFieldNumber = 1;
  private int itemID_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int PlayedTimesFieldNumber = 3;
  private int playedTimes_;

  [DebuggerNonUserCode]
  public static MessageParser<GambleGuaranteeRewardResponse> Parser
  {
    get => GambleGuaranteeRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GambleReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GambleGuaranteeRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GambleGuaranteeRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public GambleGuaranteeRewardResponse(GambleGuaranteeRewardResponse other)
    : this()
  {
    this.itemID_ = other.itemID_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.playedTimes_ = other.playedTimes_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GambleGuaranteeRewardResponse Clone() => new GambleGuaranteeRewardResponse(this);

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int PlayedTimes
  {
    get => this.playedTimes_;
    set => this.playedTimes_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GambleGuaranteeRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(GambleGuaranteeRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemID == other.ItemID && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.PlayedTimes == other.PlayedTimes && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ItemID != 0)
    {
      int num2 = hashCode1;
      num1 = this.ItemID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this.PlayedTimes != 0)
    {
      int num3 = hashCode1;
      num1 = this.PlayedTimes;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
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
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemID);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.PlayedTimes != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.PlayedTimes);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.PlayedTimes != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PlayedTimes);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GambleGuaranteeRewardResponse other)
  {
    if (other == null)
      return;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
        case 8:
          this.ItemID = input.ReadInt32();
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 24:
          this.PlayedTimes = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

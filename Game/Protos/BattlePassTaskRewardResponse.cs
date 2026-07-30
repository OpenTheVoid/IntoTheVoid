// Decompiled with JetBrains decompiler
// Type: Protos.BattlePassTaskRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BattlePassTaskRewardResponse : 
  IMessage<BattlePassTaskRewardResponse>,
  IMessage,
  IEquatable<BattlePassTaskRewardResponse>,
  IDeepCloneable<BattlePassTaskRewardResponse>
{
  private static readonly MessageParser<BattlePassTaskRewardResponse> _parser = new MessageParser<BattlePassTaskRewardResponse>((Func<BattlePassTaskRewardResponse>) (() => new BattlePassTaskRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TaskIDFieldNumber = 1;
  private int taskID_;
  public const int BattlePassInfoFieldNumber = 2;
  private BattlePassInfo battlePassInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<BattlePassTaskRewardResponse> Parser
  {
    get => BattlePassTaskRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[18];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BattlePassTaskRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public BattlePassTaskRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public BattlePassTaskRewardResponse(BattlePassTaskRewardResponse other)
    : this()
  {
    this.taskID_ = other.taskID_;
    this.battlePassInfo_ = other.battlePassInfo_ != null ? other.battlePassInfo_.Clone() : (BattlePassInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BattlePassTaskRewardResponse Clone() => new BattlePassTaskRewardResponse(this);

  [DebuggerNonUserCode]
  public int TaskID
  {
    get => this.taskID_;
    set => this.taskID_ = value;
  }

  [DebuggerNonUserCode]
  public BattlePassInfo BattlePassInfo
  {
    get => this.battlePassInfo_;
    set => this.battlePassInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BattlePassTaskRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(BattlePassTaskRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TaskID == other.TaskID && object.Equals((object) this.BattlePassInfo, (object) other.BattlePassInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.TaskID != 0)
      hashCode ^= this.TaskID.GetHashCode();
    if (this.battlePassInfo_ != null)
      hashCode ^= this.BattlePassInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TaskID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.TaskID);
    }
    if (this.battlePassInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.BattlePassInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TaskID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TaskID);
    if (this.battlePassInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BattlePassInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BattlePassTaskRewardResponse other)
  {
    if (other == null)
      return;
    if (other.TaskID != 0)
      this.TaskID = other.TaskID;
    if (other.battlePassInfo_ != null)
    {
      if (this.battlePassInfo_ == null)
        this.BattlePassInfo = new BattlePassInfo();
      this.BattlePassInfo.MergeFrom(other.BattlePassInfo);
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
          this.TaskID = input.ReadInt32();
          continue;
        case 18:
          if (this.battlePassInfo_ == null)
            this.BattlePassInfo = new BattlePassInfo();
          input.ReadMessage((IMessage) this.BattlePassInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

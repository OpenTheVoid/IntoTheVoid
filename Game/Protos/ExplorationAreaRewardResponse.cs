// Decompiled with JetBrains decompiler
// Type: Protos.ExplorationAreaRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ExplorationAreaRewardResponse : 
  IMessage<ExplorationAreaRewardResponse>,
  IMessage,
  IEquatable<ExplorationAreaRewardResponse>,
  IDeepCloneable<ExplorationAreaRewardResponse>
{
  private static readonly MessageParser<ExplorationAreaRewardResponse> _parser = new MessageParser<ExplorationAreaRewardResponse>((Func<ExplorationAreaRewardResponse>) (() => new ExplorationAreaRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ExplorationAreaIDFieldNumber = 1;
  private int explorationAreaID_;
  public const int StateFieldNumber = 2;
  private RewardStateType state_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ExplorationAreaRewardResponse> Parser
  {
    get => ExplorationAreaRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ExplorationReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ExplorationAreaRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ExplorationAreaRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public ExplorationAreaRewardResponse(ExplorationAreaRewardResponse other)
    : this()
  {
    this.explorationAreaID_ = other.explorationAreaID_;
    this.state_ = other.state_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ExplorationAreaRewardResponse Clone() => new ExplorationAreaRewardResponse(this);

  [DebuggerNonUserCode]
  public int ExplorationAreaID
  {
    get => this.explorationAreaID_;
    set => this.explorationAreaID_ = value;
  }

  [DebuggerNonUserCode]
  public RewardStateType State
  {
    get => this.state_;
    set => this.state_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ExplorationAreaRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(ExplorationAreaRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ExplorationAreaID == other.ExplorationAreaID && this.State == other.State && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ExplorationAreaID != 0)
      hashCode ^= this.ExplorationAreaID.GetHashCode();
    if (this.State != RewardStateType.QuestStateInvalid)
      hashCode ^= this.State.GetHashCode();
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
    if (this.ExplorationAreaID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ExplorationAreaID);
    }
    if (this.State != RewardStateType.QuestStateInvalid)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.State);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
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
    if (this.ExplorationAreaID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ExplorationAreaID);
    if (this.State != RewardStateType.QuestStateInvalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.State);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ExplorationAreaRewardResponse other)
  {
    if (other == null)
      return;
    if (other.ExplorationAreaID != 0)
      this.ExplorationAreaID = other.ExplorationAreaID;
    if (other.State != RewardStateType.QuestStateInvalid)
      this.State = other.State;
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
          this.ExplorationAreaID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.State = (RewardStateType) input.ReadEnum();
          continue;
        case 26:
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

// Decompiled with JetBrains decompiler
// Type: Protos.SetQuestStepsResponse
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

public sealed class SetQuestStepsResponse : 
  IMessage<SetQuestStepsResponse>,
  IMessage,
  IEquatable<SetQuestStepsResponse>,
  IDeepCloneable<SetQuestStepsResponse>
{
  private static readonly MessageParser<SetQuestStepsResponse> _parser = new MessageParser<SetQuestStepsResponse>((Func<SetQuestStepsResponse>) (() => new SetQuestStepsResponse()));
  private UnknownFieldSet _unknownFields;
  public const int InteractionStateFieldNumber = 1;
  private static readonly FieldCodec<Protos.InteractionState> _repeated_interactionState_codec = FieldCodec.ForMessage<Protos.InteractionState>(10U, Protos.InteractionState.Parser);
  private readonly RepeatedField<Protos.InteractionState> interactionState_ = new RepeatedField<Protos.InteractionState>();
  public const int NodeInfosFieldNumber = 2;
  private static readonly FieldCodec<NodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<NodeInfo>(18U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> nodeInfos_ = new RepeatedField<NodeInfo>();
  public const int SquadInfoFieldNumber = 3;
  private CharacterSquadFormat squadInfo_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<SetQuestStepsResponse> Parser => SetQuestStepsResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetQuestStepsResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetQuestStepsResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetQuestStepsResponse(SetQuestStepsResponse other)
    : this()
  {
    this.interactionState_ = other.interactionState_.Clone();
    this.nodeInfos_ = other.nodeInfos_.Clone();
    this.squadInfo_ = other.squadInfo_ != null ? other.squadInfo_.Clone() : (CharacterSquadFormat) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetQuestStepsResponse Clone() => new SetQuestStepsResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.InteractionState> InteractionState => this.interactionState_;

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> NodeInfos => this.nodeInfos_;

  [DebuggerNonUserCode]
  public CharacterSquadFormat SquadInfo
  {
    get => this.squadInfo_;
    set => this.squadInfo_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetQuestStepsResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetQuestStepsResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.interactionState_.Equals(other.interactionState_) && this.nodeInfos_.Equals(other.nodeInfos_) && object.Equals((object) this.SquadInfo, (object) other.SquadInfo) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.interactionState_.GetHashCode() ^ this.nodeInfos_.GetHashCode();
    if (this.squadInfo_ != null)
      hashCode ^= this.SquadInfo.GetHashCode();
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
    this.interactionState_.WriteTo(output, SetQuestStepsResponse._repeated_interactionState_codec);
    this.nodeInfos_.WriteTo(output, SetQuestStepsResponse._repeated_nodeInfos_codec);
    if (this.squadInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.SquadInfo);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.interactionState_.CalculateSize(SetQuestStepsResponse._repeated_interactionState_codec) + this.nodeInfos_.CalculateSize(SetQuestStepsResponse._repeated_nodeInfos_codec);
    if (this.squadInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.SquadInfo);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetQuestStepsResponse other)
  {
    if (other == null)
      return;
    this.interactionState_.Add((IEnumerable<Protos.InteractionState>) other.interactionState_);
    this.nodeInfos_.Add((IEnumerable<NodeInfo>) other.nodeInfos_);
    if (other.squadInfo_ != null)
    {
      if (this.squadInfo_ == null)
        this.SquadInfo = new CharacterSquadFormat();
      this.SquadInfo.MergeFrom(other.SquadInfo);
    }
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
        case 10:
          this.interactionState_.AddEntriesFrom(input, SetQuestStepsResponse._repeated_interactionState_codec);
          continue;
        case 18:
          this.nodeInfos_.AddEntriesFrom(input, SetQuestStepsResponse._repeated_nodeInfos_codec);
          continue;
        case 26:
          if (this.squadInfo_ == null)
            this.SquadInfo = new CharacterSquadFormat();
          input.ReadMessage((IMessage) this.SquadInfo);
          continue;
        case 34:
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

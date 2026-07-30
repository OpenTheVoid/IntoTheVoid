// Decompiled with JetBrains decompiler
// Type: Protos.AddQuestPoolResponse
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

public sealed class AddQuestPoolResponse : 
  IMessage<AddQuestPoolResponse>,
  IMessage,
  IEquatable<AddQuestPoolResponse>,
  IDeepCloneable<AddQuestPoolResponse>
{
  private static readonly MessageParser<AddQuestPoolResponse> _parser = new MessageParser<AddQuestPoolResponse>((Func<AddQuestPoolResponse>) (() => new AddQuestPoolResponse()));
  private UnknownFieldSet _unknownFields;
  public const int QuestDataFieldNumber = 1;
  private static readonly FieldCodec<ShowQuestData> _repeated_questData_codec = FieldCodec.ForMessage<ShowQuestData>(10U, ShowQuestData.Parser);
  private readonly RepeatedField<ShowQuestData> questData_ = new RepeatedField<ShowQuestData>();
  public const int NodeInfosFieldNumber = 2;
  private static readonly FieldCodec<NodeInfo> _repeated_nodeInfos_codec = FieldCodec.ForMessage<NodeInfo>(18U, NodeInfo.Parser);
  private readonly RepeatedField<NodeInfo> nodeInfos_ = new RepeatedField<NodeInfo>();
  public const int TrackQuestDataFieldNumber = 3;
  private static readonly FieldCodec<Protos.TrackQuestData> _repeated_trackQuestData_codec = FieldCodec.ForMessage<Protos.TrackQuestData>(26U, Protos.TrackQuestData.Parser);
  private readonly RepeatedField<Protos.TrackQuestData> trackQuestData_ = new RepeatedField<Protos.TrackQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<AddQuestPoolResponse> Parser => AddQuestPoolResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AddQuestPoolResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public AddQuestPoolResponse()
  {
  }

  [DebuggerNonUserCode]
  public AddQuestPoolResponse(AddQuestPoolResponse other)
    : this()
  {
    this.questData_ = other.questData_.Clone();
    this.nodeInfos_ = other.nodeInfos_.Clone();
    this.trackQuestData_ = other.trackQuestData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AddQuestPoolResponse Clone() => new AddQuestPoolResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ShowQuestData> QuestData => this.questData_;

  [DebuggerNonUserCode]
  public RepeatedField<NodeInfo> NodeInfos => this.nodeInfos_;

  [DebuggerNonUserCode]
  public RepeatedField<Protos.TrackQuestData> TrackQuestData => this.trackQuestData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AddQuestPoolResponse);

  [DebuggerNonUserCode]
  public bool Equals(AddQuestPoolResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.questData_.Equals(other.questData_) && this.nodeInfos_.Equals(other.nodeInfos_) && this.trackQuestData_.Equals(other.trackQuestData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.questData_.GetHashCode() ^ this.nodeInfos_.GetHashCode() ^ this.trackQuestData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.questData_.WriteTo(output, AddQuestPoolResponse._repeated_questData_codec);
    this.nodeInfos_.WriteTo(output, AddQuestPoolResponse._repeated_nodeInfos_codec);
    this.trackQuestData_.WriteTo(output, AddQuestPoolResponse._repeated_trackQuestData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.questData_.CalculateSize(AddQuestPoolResponse._repeated_questData_codec) + this.nodeInfos_.CalculateSize(AddQuestPoolResponse._repeated_nodeInfos_codec) + this.trackQuestData_.CalculateSize(AddQuestPoolResponse._repeated_trackQuestData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AddQuestPoolResponse other)
  {
    if (other == null)
      return;
    this.questData_.Add((IEnumerable<ShowQuestData>) other.questData_);
    this.nodeInfos_.Add((IEnumerable<NodeInfo>) other.nodeInfos_);
    this.trackQuestData_.Add((IEnumerable<Protos.TrackQuestData>) other.trackQuestData_);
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
          this.questData_.AddEntriesFrom(input, AddQuestPoolResponse._repeated_questData_codec);
          continue;
        case 18:
          this.nodeInfos_.AddEntriesFrom(input, AddQuestPoolResponse._repeated_nodeInfos_codec);
          continue;
        case 26:
          this.trackQuestData_.AddEntriesFrom(input, AddQuestPoolResponse._repeated_trackQuestData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

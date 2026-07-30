// Decompiled with JetBrains decompiler
// Type: Protos.CancelTrackTaskResponse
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

public sealed class CancelTrackTaskResponse : 
  IMessage<CancelTrackTaskResponse>,
  IMessage,
  IEquatable<CancelTrackTaskResponse>,
  IDeepCloneable<CancelTrackTaskResponse>
{
  private static readonly MessageParser<CancelTrackTaskResponse> _parser = new MessageParser<CancelTrackTaskResponse>((Func<CancelTrackTaskResponse>) (() => new CancelTrackTaskResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TrackQuestDataFieldNumber = 1;
  private static readonly FieldCodec<Protos.TrackQuestData> _repeated_trackQuestData_codec = FieldCodec.ForMessage<Protos.TrackQuestData>(10U, Protos.TrackQuestData.Parser);
  private readonly RepeatedField<Protos.TrackQuestData> trackQuestData_ = new RepeatedField<Protos.TrackQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<CancelTrackTaskResponse> Parser => CancelTrackTaskResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => QuestReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CancelTrackTaskResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CancelTrackTaskResponse()
  {
  }

  [DebuggerNonUserCode]
  public CancelTrackTaskResponse(CancelTrackTaskResponse other)
    : this()
  {
    this.trackQuestData_ = other.trackQuestData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CancelTrackTaskResponse Clone() => new CancelTrackTaskResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<Protos.TrackQuestData> TrackQuestData => this.trackQuestData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CancelTrackTaskResponse);

  [DebuggerNonUserCode]
  public bool Equals(CancelTrackTaskResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.trackQuestData_.Equals(other.trackQuestData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.trackQuestData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.trackQuestData_.WriteTo(output, CancelTrackTaskResponse._repeated_trackQuestData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.trackQuestData_.CalculateSize(CancelTrackTaskResponse._repeated_trackQuestData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CancelTrackTaskResponse other)
  {
    if (other == null)
      return;
    this.trackQuestData_.Add((IEnumerable<Protos.TrackQuestData>) other.trackQuestData_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.trackQuestData_.AddEntriesFrom(input, CancelTrackTaskResponse._repeated_trackQuestData_codec);
    }
  }
}

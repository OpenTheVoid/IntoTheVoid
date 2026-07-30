// Decompiled with JetBrains decompiler
// Type: Protos.CheatGraduateResponse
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

public sealed class CheatGraduateResponse : 
  IMessage<CheatGraduateResponse>,
  IMessage,
  IEquatable<CheatGraduateResponse>,
  IDeepCloneable<CheatGraduateResponse>
{
  private static readonly MessageParser<CheatGraduateResponse> _parser = new MessageParser<CheatGraduateResponse>((Func<CheatGraduateResponse>) (() => new CheatGraduateResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;
  public const int TrackQuestDataFieldNumber = 2;
  private static readonly FieldCodec<Protos.TrackQuestData> _repeated_trackQuestData_codec = FieldCodec.ForMessage<Protos.TrackQuestData>(18U, Protos.TrackQuestData.Parser);
  private readonly RepeatedField<Protos.TrackQuestData> trackQuestData_ = new RepeatedField<Protos.TrackQuestData>();

  [DebuggerNonUserCode]
  public static MessageParser<CheatGraduateResponse> Parser => CheatGraduateResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatGraduateResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatGraduateResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatGraduateResponse(CheatGraduateResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.trackQuestData_ = other.trackQuestData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatGraduateResponse Clone() => new CheatGraduateResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<Protos.TrackQuestData> TrackQuestData => this.trackQuestData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatGraduateResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatGraduateResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.trackQuestData_.Equals(other.trackQuestData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.trackQuestData_.GetHashCode();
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
    this.trackQuestData_.WriteTo(output, CheatGraduateResponse._repeated_trackQuestData_codec);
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
    int size = num + this.trackQuestData_.CalculateSize(CheatGraduateResponse._repeated_trackQuestData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatGraduateResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 18:
          this.trackQuestData_.AddEntriesFrom(input, CheatGraduateResponse._repeated_trackQuestData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

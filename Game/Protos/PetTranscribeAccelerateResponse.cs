// Decompiled with JetBrains decompiler
// Type: Protos.PetTranscribeAccelerateResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PetTranscribeAccelerateResponse : 
  IMessage<PetTranscribeAccelerateResponse>,
  IMessage,
  IEquatable<PetTranscribeAccelerateResponse>,
  IDeepCloneable<PetTranscribeAccelerateResponse>
{
  private static readonly MessageParser<PetTranscribeAccelerateResponse> _parser = new MessageParser<PetTranscribeAccelerateResponse>((Func<PetTranscribeAccelerateResponse>) (() => new PetTranscribeAccelerateResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;
  public const int TranscribeTimestampFieldNumber = 2;
  private long transcribeTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<PetTranscribeAccelerateResponse> Parser
  {
    get => PetTranscribeAccelerateResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetTranscribeAccelerateResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetTranscribeAccelerateResponse()
  {
  }

  [DebuggerNonUserCode]
  public PetTranscribeAccelerateResponse(PetTranscribeAccelerateResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.transcribeTimestamp_ = other.transcribeTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetTranscribeAccelerateResponse Clone() => new PetTranscribeAccelerateResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public long TranscribeTimestamp
  {
    get => this.transcribeTimestamp_;
    set => this.transcribeTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as PetTranscribeAccelerateResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(PetTranscribeAccelerateResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.TranscribeTimestamp == other.TranscribeTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.TranscribeTimestamp != 0L)
      hashCode ^= this.TranscribeTimestamp.GetHashCode();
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
    if (this.TranscribeTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.TranscribeTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.TranscribeTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TranscribeTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetTranscribeAccelerateResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.TranscribeTimestamp != 0L)
      this.TranscribeTimestamp = other.TranscribeTimestamp;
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
        case 16 /*0x10*/:
          this.TranscribeTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

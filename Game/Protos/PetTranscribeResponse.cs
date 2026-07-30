// Decompiled with JetBrains decompiler
// Type: Protos.PetTranscribeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PetTranscribeResponse : 
  IMessage<PetTranscribeResponse>,
  IMessage,
  IEquatable<PetTranscribeResponse>,
  IDeepCloneable<PetTranscribeResponse>
{
  private static readonly MessageParser<PetTranscribeResponse> _parser = new MessageParser<PetTranscribeResponse>((Func<PetTranscribeResponse>) (() => new PetTranscribeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int PetSeqIDFieldNumber = 1;
  private int petSeqID_;
  public const int TranscribeTimestampFieldNumber = 2;
  private long transcribeTimestamp_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;
  public const int TranscribeStartTimestampFieldNumber = 4;
  private long transcribeStartTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<PetTranscribeResponse> Parser => PetTranscribeResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetTranscribeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetTranscribeResponse()
  {
  }

  [DebuggerNonUserCode]
  public PetTranscribeResponse(PetTranscribeResponse other)
    : this()
  {
    this.petSeqID_ = other.petSeqID_;
    this.transcribeTimestamp_ = other.transcribeTimestamp_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.transcribeStartTimestamp_ = other.transcribeStartTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetTranscribeResponse Clone() => new PetTranscribeResponse(this);

  [DebuggerNonUserCode]
  public int PetSeqID
  {
    get => this.petSeqID_;
    set => this.petSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public long TranscribeTimestamp
  {
    get => this.transcribeTimestamp_;
    set => this.transcribeTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public long TranscribeStartTimestamp
  {
    get => this.transcribeStartTimestamp_;
    set => this.transcribeStartTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetTranscribeResponse);

  [DebuggerNonUserCode]
  public bool Equals(PetTranscribeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.PetSeqID == other.PetSeqID && this.TranscribeTimestamp == other.TranscribeTimestamp && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.TranscribeStartTimestamp == other.TranscribeStartTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.PetSeqID != 0)
      hashCode1 ^= this.PetSeqID.GetHashCode();
    long num1;
    if (this.TranscribeTimestamp != 0L)
    {
      int num2 = hashCode1;
      num1 = this.TranscribeTimestamp;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this.TranscribeStartTimestamp != 0L)
    {
      int num3 = hashCode1;
      num1 = this.TranscribeStartTimestamp;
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
    if (this.PetSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.PetSeqID);
    }
    if (this.TranscribeTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.TranscribeTimestamp);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.TranscribeStartTimestamp != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.TranscribeStartTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PetSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PetSeqID);
    if (this.TranscribeTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TranscribeTimestamp);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.TranscribeStartTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TranscribeStartTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetTranscribeResponse other)
  {
    if (other == null)
      return;
    if (other.PetSeqID != 0)
      this.PetSeqID = other.PetSeqID;
    if (other.TranscribeTimestamp != 0L)
      this.TranscribeTimestamp = other.TranscribeTimestamp;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.TranscribeStartTimestamp != 0L)
      this.TranscribeStartTimestamp = other.TranscribeStartTimestamp;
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
          this.PetSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.TranscribeTimestamp = input.ReadInt64();
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 32 /*0x20*/:
          this.TranscribeStartTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

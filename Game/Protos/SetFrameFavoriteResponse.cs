// Decompiled with JetBrains decompiler
// Type: Protos.SetFrameFavoriteResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetFrameFavoriteResponse : 
  IMessage<SetFrameFavoriteResponse>,
  IMessage,
  IEquatable<SetFrameFavoriteResponse>,
  IDeepCloneable<SetFrameFavoriteResponse>
{
  private static readonly MessageParser<SetFrameFavoriteResponse> _parser = new MessageParser<SetFrameFavoriteResponse>((Func<SetFrameFavoriteResponse>) (() => new SetFrameFavoriteResponse()));
  private UnknownFieldSet _unknownFields;
  public const int FrameSeqFieldNumber = 1;
  private int frameSeq_;
  public const int IsFavoriteFieldNumber = 2;
  private bool isFavorite_;

  [DebuggerNonUserCode]
  public static MessageParser<SetFrameFavoriteResponse> Parser => SetFrameFavoriteResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[232];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetFrameFavoriteResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetFrameFavoriteResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetFrameFavoriteResponse(SetFrameFavoriteResponse other)
    : this()
  {
    this.frameSeq_ = other.frameSeq_;
    this.isFavorite_ = other.isFavorite_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetFrameFavoriteResponse Clone() => new SetFrameFavoriteResponse(this);

  [DebuggerNonUserCode]
  public int FrameSeq
  {
    get => this.frameSeq_;
    set => this.frameSeq_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsFavorite
  {
    get => this.isFavorite_;
    set => this.isFavorite_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetFrameFavoriteResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetFrameFavoriteResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FrameSeq == other.FrameSeq && this.IsFavorite == other.IsFavorite && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.FrameSeq != 0)
      hashCode ^= this.FrameSeq.GetHashCode();
    if (this.IsFavorite)
      hashCode ^= this.IsFavorite.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.FrameSeq != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.FrameSeq);
    }
    if (this.IsFavorite)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.IsFavorite);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.FrameSeq != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FrameSeq);
    if (this.IsFavorite)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetFrameFavoriteResponse other)
  {
    if (other == null)
      return;
    if (other.FrameSeq != 0)
      this.FrameSeq = other.FrameSeq;
    if (other.IsFavorite)
      this.IsFavorite = other.IsFavorite;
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
          this.FrameSeq = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.IsFavorite = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.ChangeFrameSkinResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ChangeFrameSkinResponse : 
  IMessage<ChangeFrameSkinResponse>,
  IMessage,
  IEquatable<ChangeFrameSkinResponse>,
  IDeepCloneable<ChangeFrameSkinResponse>
{
  private static readonly MessageParser<ChangeFrameSkinResponse> _parser = new MessageParser<ChangeFrameSkinResponse>((Func<ChangeFrameSkinResponse>) (() => new ChangeFrameSkinResponse()));
  private UnknownFieldSet _unknownFields;
  public const int FrameSeqIDFieldNumber = 1;
  private int frameSeqID_;
  public const int SkinIDFieldNumber = 2;
  private int skinID_;

  [DebuggerNonUserCode]
  public static MessageParser<ChangeFrameSkinResponse> Parser => ChangeFrameSkinResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[173];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChangeFrameSkinResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChangeFrameSkinResponse()
  {
  }

  [DebuggerNonUserCode]
  public ChangeFrameSkinResponse(ChangeFrameSkinResponse other)
    : this()
  {
    this.frameSeqID_ = other.frameSeqID_;
    this.skinID_ = other.skinID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChangeFrameSkinResponse Clone() => new ChangeFrameSkinResponse(this);

  [DebuggerNonUserCode]
  public int FrameSeqID
  {
    get => this.frameSeqID_;
    set => this.frameSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int SkinID
  {
    get => this.skinID_;
    set => this.skinID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ChangeFrameSkinResponse);

  [DebuggerNonUserCode]
  public bool Equals(ChangeFrameSkinResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FrameSeqID == other.FrameSeqID && this.SkinID == other.SkinID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.FrameSeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.FrameSeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.SkinID != 0)
    {
      int num3 = hashCode1;
      num1 = this.SkinID;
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
    if (this.FrameSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.FrameSeqID);
    }
    if (this.SkinID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SkinID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.FrameSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FrameSeqID);
    if (this.SkinID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SkinID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChangeFrameSkinResponse other)
  {
    if (other == null)
      return;
    if (other.FrameSeqID != 0)
      this.FrameSeqID = other.FrameSeqID;
    if (other.SkinID != 0)
      this.SkinID = other.SkinID;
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
          this.FrameSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SkinID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

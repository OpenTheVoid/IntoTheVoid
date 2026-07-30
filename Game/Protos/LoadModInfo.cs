// Decompiled with JetBrains decompiler
// Type: Protos.LoadModInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class LoadModInfo : 
  IMessage<LoadModInfo>,
  IMessage,
  IEquatable<LoadModInfo>,
  IDeepCloneable<LoadModInfo>
{
  private static readonly MessageParser<LoadModInfo> _parser = new MessageParser<LoadModInfo>((Func<LoadModInfo>) (() => new LoadModInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ModSeqIDFieldNumber = 1;
  private int modSeqID_;
  public const int ModIndexFieldNumber = 2;
  private int modIndex_;

  [DebuggerNonUserCode]
  public static MessageParser<LoadModInfo> Parser => LoadModInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[76];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LoadModInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public LoadModInfo()
  {
  }

  [DebuggerNonUserCode]
  public LoadModInfo(LoadModInfo other)
    : this()
  {
    this.modSeqID_ = other.modSeqID_;
    this.modIndex_ = other.modIndex_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LoadModInfo Clone() => new LoadModInfo(this);

  [DebuggerNonUserCode]
  public int ModSeqID
  {
    get => this.modSeqID_;
    set => this.modSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ModIndex
  {
    get => this.modIndex_;
    set => this.modIndex_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as LoadModInfo);

  [DebuggerNonUserCode]
  public bool Equals(LoadModInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ModSeqID == other.ModSeqID && this.ModIndex == other.ModIndex && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ModSeqID != 0)
    {
      int num2 = hashCode1;
      num1 = this.ModSeqID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.ModIndex != 0)
    {
      int num3 = hashCode1;
      num1 = this.ModIndex;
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
    if (this.ModSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ModSeqID);
    }
    if (this.ModIndex != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ModIndex);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ModSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ModSeqID);
    if (this.ModIndex != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ModIndex);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LoadModInfo other)
  {
    if (other == null)
      return;
    if (other.ModSeqID != 0)
      this.ModSeqID = other.ModSeqID;
    if (other.ModIndex != 0)
      this.ModIndex = other.ModIndex;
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
          this.ModSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ModIndex = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

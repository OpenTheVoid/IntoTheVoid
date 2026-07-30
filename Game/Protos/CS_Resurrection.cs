// Decompiled with JetBrains decompiler
// Type: Protos.CS_Resurrection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_Resurrection : 
  IMessage<CS_Resurrection>,
  IMessage,
  IEquatable<CS_Resurrection>,
  IDeepCloneable<CS_Resurrection>
{
  private static readonly MessageParser<CS_Resurrection> _parser = new MessageParser<CS_Resurrection>((Func<CS_Resurrection>) (() => new CS_Resurrection()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int RemainCountFieldNumber = 2;
  private int remainCount_;
  public const int OkFieldNumber = 3;
  private bool ok_;
  public const int GiveUpFieldNumber = 4;
  private bool giveUp_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_Resurrection> Parser => CS_Resurrection._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[40];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_Resurrection.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_Resurrection()
  {
  }

  [DebuggerNonUserCode]
  public CS_Resurrection(CS_Resurrection other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.remainCount_ = other.remainCount_;
    this.ok_ = other.ok_;
    this.giveUp_ = other.giveUp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_Resurrection Clone() => new CS_Resurrection(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int RemainCount
  {
    get => this.remainCount_;
    set => this.remainCount_ = value;
  }

  [DebuggerNonUserCode]
  public bool Ok
  {
    get => this.ok_;
    set => this.ok_ = value;
  }

  [DebuggerNonUserCode]
  public bool GiveUp
  {
    get => this.giveUp_;
    set => this.giveUp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_Resurrection);

  [DebuggerNonUserCode]
  public bool Equals(CS_Resurrection other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.RemainCount == other.RemainCount && this.Ok == other.Ok && this.GiveUp == other.GiveUp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NetworkedId != 0)
    {
      int num2 = hashCode1;
      num1 = this.NetworkedId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.RemainCount != 0)
    {
      int num3 = hashCode1;
      num1 = this.RemainCount;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    bool flag;
    if (this.Ok)
    {
      int num4 = hashCode1;
      flag = this.Ok;
      int hashCode4 = flag.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.GiveUp)
    {
      int num5 = hashCode1;
      flag = this.GiveUp;
      int hashCode5 = flag.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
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
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this.RemainCount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.RemainCount);
    }
    if (this.Ok)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.Ok);
    }
    if (this.GiveUp)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.GiveUp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.RemainCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RemainCount);
    if (this.Ok)
      size += 2;
    if (this.GiveUp)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_Resurrection other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.RemainCount != 0)
      this.RemainCount = other.RemainCount;
    if (other.Ok)
      this.Ok = other.Ok;
    if (other.GiveUp)
      this.GiveUp = other.GiveUp;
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
          this.NetworkedId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.RemainCount = input.ReadInt32();
          continue;
        case 24:
          this.Ok = input.ReadBool();
          continue;
        case 32 /*0x20*/:
          this.GiveUp = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

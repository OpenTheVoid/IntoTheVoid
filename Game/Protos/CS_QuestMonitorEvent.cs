// Decompiled with JetBrains decompiler
// Type: Protos.CS_QuestMonitorEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_QuestMonitorEvent : 
  IMessage<CS_QuestMonitorEvent>,
  IMessage,
  IEquatable<CS_QuestMonitorEvent>,
  IDeepCloneable<CS_QuestMonitorEvent>
{
  private static readonly MessageParser<CS_QuestMonitorEvent> _parser = new MessageParser<CS_QuestMonitorEvent>((Func<CS_QuestMonitorEvent>) (() => new CS_QuestMonitorEvent()));
  private UnknownFieldSet _unknownFields;
  public const int MonitorNameEnumFieldNumber = 1;
  private int monitorNameEnum_;
  public const int Val1FieldNumber = 2;
  private int val1_;
  public const int Val2FieldNumber = 3;
  private int val2_;
  public const int Val3FieldNumber = 4;
  private int val3_;
  public const int Val4FieldNumber = 5;
  private int val4_;
  public const int Val5FieldNumber = 6;
  private int val5_;
  public const int Val6FieldNumber = 7;
  private int val6_;
  public const int PlayerFieldNumber = 8;
  private string player_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<CS_QuestMonitorEvent> Parser => CS_QuestMonitorEvent._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[16 /*0x10*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_QuestMonitorEvent.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_QuestMonitorEvent()
  {
  }

  [DebuggerNonUserCode]
  public CS_QuestMonitorEvent(CS_QuestMonitorEvent other)
    : this()
  {
    this.monitorNameEnum_ = other.monitorNameEnum_;
    this.val1_ = other.val1_;
    this.val2_ = other.val2_;
    this.val3_ = other.val3_;
    this.val4_ = other.val4_;
    this.val5_ = other.val5_;
    this.val6_ = other.val6_;
    this.player_ = other.player_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_QuestMonitorEvent Clone() => new CS_QuestMonitorEvent(this);

  [DebuggerNonUserCode]
  public int MonitorNameEnum
  {
    get => this.monitorNameEnum_;
    set => this.monitorNameEnum_ = value;
  }

  [DebuggerNonUserCode]
  public int Val1
  {
    get => this.val1_;
    set => this.val1_ = value;
  }

  [DebuggerNonUserCode]
  public int Val2
  {
    get => this.val2_;
    set => this.val2_ = value;
  }

  [DebuggerNonUserCode]
  public int Val3
  {
    get => this.val3_;
    set => this.val3_ = value;
  }

  [DebuggerNonUserCode]
  public int Val4
  {
    get => this.val4_;
    set => this.val4_ = value;
  }

  [DebuggerNonUserCode]
  public int Val5
  {
    get => this.val5_;
    set => this.val5_ = value;
  }

  [DebuggerNonUserCode]
  public int Val6
  {
    get => this.val6_;
    set => this.val6_ = value;
  }

  [DebuggerNonUserCode]
  public string Player
  {
    get => this.player_;
    set => this.player_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_QuestMonitorEvent);

  [DebuggerNonUserCode]
  public bool Equals(CS_QuestMonitorEvent other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.MonitorNameEnum == other.MonitorNameEnum && this.Val1 == other.Val1 && this.Val2 == other.Val2 && this.Val3 == other.Val3 && this.Val4 == other.Val4 && this.Val5 == other.Val5 && this.Val6 == other.Val6 && !(this.Player != other.Player) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.MonitorNameEnum != 0)
    {
      int num2 = hashCode1;
      num1 = this.MonitorNameEnum;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Val1 != 0)
    {
      int num3 = hashCode1;
      num1 = this.Val1;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Val2 != 0)
    {
      int num4 = hashCode1;
      num1 = this.Val2;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.Val3 != 0)
    {
      int num5 = hashCode1;
      num1 = this.Val3;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.Val4 != 0)
    {
      int num6 = hashCode1;
      num1 = this.Val4;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num6 ^ hashCode6;
    }
    if (this.Val5 != 0)
    {
      int num7 = hashCode1;
      num1 = this.Val5;
      int hashCode7 = num1.GetHashCode();
      hashCode1 = num7 ^ hashCode7;
    }
    if (this.Val6 != 0)
    {
      int num8 = hashCode1;
      num1 = this.Val6;
      int hashCode8 = num1.GetHashCode();
      hashCode1 = num8 ^ hashCode8;
    }
    if (this.Player.Length != 0)
      hashCode1 ^= this.Player.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.MonitorNameEnum != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.MonitorNameEnum);
    }
    if (this.Val1 != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Val1);
    }
    if (this.Val2 != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Val2);
    }
    if (this.Val3 != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Val3);
    }
    if (this.Val4 != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.Val4);
    }
    if (this.Val5 != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.Val5);
    }
    if (this.Val6 != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.Val6);
    }
    if (this.Player.Length != 0)
    {
      output.WriteRawTag((byte) 66);
      output.WriteString(this.Player);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MonitorNameEnum != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MonitorNameEnum);
    if (this.Val1 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Val1);
    if (this.Val2 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Val2);
    if (this.Val3 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Val3);
    if (this.Val4 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Val4);
    if (this.Val5 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Val5);
    if (this.Val6 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Val6);
    if (this.Player.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Player);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_QuestMonitorEvent other)
  {
    if (other == null)
      return;
    if (other.MonitorNameEnum != 0)
      this.MonitorNameEnum = other.MonitorNameEnum;
    if (other.Val1 != 0)
      this.Val1 = other.Val1;
    if (other.Val2 != 0)
      this.Val2 = other.Val2;
    if (other.Val3 != 0)
      this.Val3 = other.Val3;
    if (other.Val4 != 0)
      this.Val4 = other.Val4;
    if (other.Val5 != 0)
      this.Val5 = other.Val5;
    if (other.Val6 != 0)
      this.Val6 = other.Val6;
    if (other.Player.Length != 0)
      this.Player = other.Player;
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
          this.MonitorNameEnum = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Val1 = input.ReadInt32();
          continue;
        case 24:
          this.Val2 = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Val3 = input.ReadInt32();
          continue;
        case 40:
          this.Val4 = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.Val5 = input.ReadInt32();
          continue;
        case 56:
          this.Val6 = input.ReadInt32();
          continue;
        case 66:
          this.Player = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Motion.SmoothRandom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Motion;

public class SmoothRandom
{
  private static SmoothRandom.FractalNoise s_Noise;
  private static Vector3 s_Result1;
  private static Vector3 s_Result2;

  private static SmoothRandom.FractalNoise Noise
  {
    get
    {
      if (SmoothRandom.s_Noise == null)
        SmoothRandom.s_Noise = new SmoothRandom.FractalNoise(1.27f, 2.04f, 8.36f);
      return SmoothRandom.s_Noise;
    }
  }

  public static Vector3 GetVector3(float speed)
  {
    float x = Time.time * 0.01f * speed;
    SmoothRandom.s_Result1.Set(SmoothRandom.Noise.HybridMultifractal(x, 15.73f, 0.58f), SmoothRandom.Noise.HybridMultifractal(x, 63.94f, 0.58f), SmoothRandom.Noise.HybridMultifractal(x, 0.2f, 0.58f));
    return SmoothRandom.s_Result1;
  }

  public static Vector3 GetVector3Centered(float speed)
  {
    float x1 = Time.time * 0.01f * speed;
    float x2 = (float) (((double) Time.time - 1.0) * 0.0099999997764825821) * speed;
    SmoothRandom.s_Result1.Set(SmoothRandom.Noise.HybridMultifractal(x1, 15.73f, 0.58f), SmoothRandom.Noise.HybridMultifractal(x1, 63.94f, 0.58f), SmoothRandom.Noise.HybridMultifractal(x1, 0.2f, 0.58f));
    SmoothRandom.s_Result2.Set(SmoothRandom.Noise.HybridMultifractal(x2, 15.73f, 0.58f), SmoothRandom.Noise.HybridMultifractal(x2, 63.94f, 0.58f), SmoothRandom.Noise.HybridMultifractal(x2, 0.2f, 0.58f));
    return SmoothRandom.s_Result1 - SmoothRandom.s_Result2;
  }

  private class Perlin
  {
    private const int B = 256 /*0x0100*/;
    private const int BM = 255 /*0xFF*/;
    private const int N = 4096 /*0x1000*/;
    private int[] p = new int[514];
    private float[,] g3 = new float[514, 3];
    private float[,] g2 = new float[514, 2];
    private float[] g1 = new float[514];

    public Perlin()
    {
      System.Random random = new System.Random();
      int index1;
      for (index1 = 0; index1 < 256 /*0x0100*/; ++index1)
      {
        this.p[index1] = index1;
        this.g1[index1] = (float) (random.Next(512 /*0x0200*/) - 256 /*0x0100*/) / 256f;
        for (int index2 = 0; index2 < 2; ++index2)
          this.g2[index1, index2] = (float) (random.Next(512 /*0x0200*/) - 256 /*0x0100*/) / 256f;
        this.Normalize2(ref this.g2[index1, 0], ref this.g2[index1, 1]);
        for (int index3 = 0; index3 < 3; ++index3)
          this.g3[index1, index3] = (float) (random.Next(512 /*0x0200*/) - 256 /*0x0100*/) / 256f;
        this.Normalize3(ref this.g3[index1, 0], ref this.g3[index1, 1], ref this.g3[index1, 2]);
      }
      while (--index1 != 0)
      {
        int num = this.p[index1];
        int index4;
        this.p[index1] = this.p[index4 = random.Next(256 /*0x0100*/)];
        this.p[index4] = num;
      }
      for (int index5 = 0; index5 < 258; ++index5)
      {
        this.p[256 /*0x0100*/ + index5] = this.p[index5];
        this.g1[256 /*0x0100*/ + index5] = this.g1[index5];
        for (int index6 = 0; index6 < 2; ++index6)
          this.g2[256 /*0x0100*/ + index5, index6] = this.g2[index5, index6];
        for (int index7 = 0; index7 < 3; ++index7)
          this.g3[256 /*0x0100*/ + index5, index7] = this.g3[index5, index7];
      }
    }

    private float SCurve(float t) => (float) ((double) t * (double) t * (3.0 - 2.0 * (double) t));

    private float Lerp(float t, float a, float b) => a + t * (b - a);

    private void Setup(float value, out int b0, out int b1, out float r0, out float r1)
    {
      float num = value + 4096f;
      b0 = (int) num & (int) byte.MaxValue;
      b1 = b0 + 1 & (int) byte.MaxValue;
      r0 = num - (float) (int) num;
      r1 = r0 - 1f;
    }

    private float At2(float rx, float ry, float x, float y)
    {
      return (float) ((double) rx * (double) x + (double) ry * (double) y);
    }

    private float At3(float rx, float ry, float rz, float x, float y, float z)
    {
      return (float) ((double) rx * (double) x + (double) ry * (double) y + (double) rz * (double) z);
    }

    public float Noise(float arg)
    {
      int b0;
      int b1;
      float r0;
      float r1;
      this.Setup(arg, out b0, out b1, out r0, out r1);
      return this.Lerp(this.SCurve(r0), r0 * this.g1[this.p[b0]], r1 * this.g1[this.p[b1]]);
    }

    public float Noise(float x, float y)
    {
      int b0_1;
      int b1_1;
      float r0_1;
      float r1_1;
      this.Setup(x, out b0_1, out b1_1, out r0_1, out r1_1);
      int b0_2;
      int b1_2;
      float r0_2;
      float r1_2;
      this.Setup(y, out b0_2, out b1_2, out r0_2, out r1_2);
      int num1 = this.p[b0_1];
      int num2 = this.p[b1_1];
      int index1 = this.p[num1 + b0_2];
      int index2 = this.p[num2 + b0_2];
      int index3 = this.p[num1 + b1_2];
      int index4 = this.p[num2 + b1_2];
      float t1 = this.SCurve(r0_1);
      float t2 = this.SCurve(r0_2);
      float a1 = this.At2(r0_1, r0_2, this.g2[index1, 0], this.g2[index1, 1]);
      float b1 = this.At2(r1_1, r0_2, this.g2[index2, 0], this.g2[index2, 1]);
      float a2 = this.Lerp(t1, a1, b1);
      float a3 = this.At2(r0_1, r1_2, this.g2[index3, 0], this.g2[index3, 1]);
      float b2 = this.At2(r1_1, r1_2, this.g2[index4, 0], this.g2[index4, 1]);
      float b3 = this.Lerp(t1, a3, b2);
      return this.Lerp(t2, a2, b3);
    }

    public float Noise(float x, float y, float z)
    {
      int b0_1;
      int b1_1;
      float r0_1;
      float r1_1;
      this.Setup(x, out b0_1, out b1_1, out r0_1, out r1_1);
      int b0_2;
      int b1_2;
      float r0_2;
      float r1_2;
      this.Setup(y, out b0_2, out b1_2, out r0_2, out r1_2);
      int b0_3;
      int b1_3;
      float r0_3;
      float r1_3;
      this.Setup(z, out b0_3, out b1_3, out r0_3, out r1_3);
      int num1 = this.p[b0_1];
      int num2 = this.p[b1_1];
      int num3 = this.p[num1 + b0_2];
      int num4 = this.p[num2 + b0_2];
      int num5 = this.p[num1 + b1_2];
      int num6 = this.p[num2 + b1_2];
      float t1 = this.SCurve(r0_1);
      float t2 = this.SCurve(r0_2);
      float t3 = this.SCurve(r0_3);
      float a1 = this.At3(r0_1, r0_2, r0_3, this.g3[num3 + b0_3, 0], this.g3[num3 + b0_3, 1], this.g3[num3 + b0_3, 2]);
      float b1 = this.At3(r1_1, r0_2, r0_3, this.g3[num4 + b0_3, 0], this.g3[num4 + b0_3, 1], this.g3[num4 + b0_3, 2]);
      float a2 = this.Lerp(t1, a1, b1);
      float a3 = this.At3(r0_1, r1_2, r0_3, this.g3[num5 + b0_3, 0], this.g3[num5 + b0_3, 1], this.g3[num5 + b0_3, 2]);
      float b2 = this.At3(r1_1, r1_2, r0_3, this.g3[num6 + b0_3, 0], this.g3[num6 + b0_3, 1], this.g3[num6 + b0_3, 2]);
      float b3 = this.Lerp(t1, a3, b2);
      float a4 = this.Lerp(t2, a2, b3);
      float a5 = this.At3(r0_1, r0_2, r1_3, this.g3[num3 + b1_3, 0], this.g3[num3 + b1_3, 2], this.g3[num3 + b1_3, 2]);
      float b4 = this.At3(r1_1, r0_2, r1_3, this.g3[num4 + b1_3, 0], this.g3[num4 + b1_3, 1], this.g3[num4 + b1_3, 2]);
      float a6 = this.Lerp(t1, a5, b4);
      float a7 = this.At3(r0_1, r1_2, r1_3, this.g3[num5 + b1_3, 0], this.g3[num5 + b1_3, 1], this.g3[num5 + b1_3, 2]);
      float b5 = this.At3(r1_1, r1_2, r1_3, this.g3[num6 + b1_3, 0], this.g3[num6 + b1_3, 1], this.g3[num6 + b1_3, 2]);
      float b6 = this.Lerp(t1, a7, b5);
      float b7 = this.Lerp(t2, a6, b6);
      return this.Lerp(t3, a4, b7);
    }

    private void Normalize2(ref float x, ref float y)
    {
      float num = (float) Math.Sqrt((double) x * (double) x + (double) y * (double) y);
      x = y / num;
      y /= num;
    }

    private void Normalize3(ref float x, ref float y, ref float z)
    {
      float num = (float) Math.Sqrt((double) x * (double) x + (double) y * (double) y + (double) z * (double) z);
      x = y / num;
      y /= num;
      z /= num;
    }
  }

  private class FractalNoise
  {
    private SmoothRandom.Perlin m_Noise;
    private float[] m_Exponent;
    private int m_IntOctaves;
    private float m_Octaves;
    private float m_Lacunarity;

    public FractalNoise(float inH, float inLacunarity, float inOctaves)
      : this(inH, inLacunarity, inOctaves, (SmoothRandom.Perlin) null)
    {
    }

    public FractalNoise(float inH, float inLacunarity, float inOctaves, SmoothRandom.Perlin noise)
    {
      this.m_Lacunarity = inLacunarity;
      this.m_Octaves = inOctaves;
      this.m_IntOctaves = (int) inOctaves;
      this.m_Exponent = new float[this.m_IntOctaves + 1];
      float num = 1f;
      for (int index = 0; index < this.m_IntOctaves + 1; ++index)
      {
        this.m_Exponent[index] = (float) Math.Pow((double) this.m_Lacunarity, -(double) inH);
        num *= this.m_Lacunarity;
      }
      if (noise == null)
        this.m_Noise = new SmoothRandom.Perlin();
      else
        this.m_Noise = noise;
    }

    public float HybridMultifractal(float x, float y, float offset)
    {
      float num1 = (this.m_Noise.Noise(x, y) + offset) * this.m_Exponent[0];
      float num2 = num1;
      x *= this.m_Lacunarity;
      y *= this.m_Lacunarity;
      int index;
      for (index = 1; index < this.m_IntOctaves; ++index)
      {
        if ((double) num2 > 1.0)
          num2 = 1f;
        float num3 = (this.m_Noise.Noise(x, y) + offset) * this.m_Exponent[index];
        num1 += num2 * num3;
        num2 *= num3;
        x *= this.m_Lacunarity;
        y *= this.m_Lacunarity;
      }
      float num4 = this.m_Octaves - (float) this.m_IntOctaves;
      return num1 + num4 * this.m_Noise.Noise(x, y) * this.m_Exponent[index];
    }
  }
}

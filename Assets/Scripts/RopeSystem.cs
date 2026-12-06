using UnityEngine;
using System.Collections.Generic;

// 绳索粒子结构体
public struct RopeParticle
{
    public Vector3 pos;
    public Vector3 oldPos;
    public bool pinned; // 是否固定不动
}

public class RopeSystem : MonoBehaviour
{
    [Header("绳索参数")]
    public int particleCount = 15;    // 粒子数量
    public float segmentLength = 0.4f; // 每段粒子间距
    public float gravity = 9.8f;
    public float damping = 0.98f;      // 阻尼，越小越容易停下
    public int constraintIter = 8;     // 约束迭代次数，越大越硬

    private List<RopeParticle> particles;
    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        InitRope();
    }

    // 初始化一串粒子
    void InitRope()
    {
        particles = new List<RopeParticle>();
        Vector3 startPos = transform.position;
        for (int i = 0; i < particleCount; i++)
        {
            RopeParticle p;
            p.pos = startPos + Vector3.down * i * segmentLength;
            p.oldPos = p.pos;
            p.pinned = i == 0; // 第一个粒子固定
            particles.Add(p);
        }
        line.positionCount = particleCount;
    }

    void FixedUpdate()
    {
        Simulate();
        DrawRope();
    }

    // Verlet积分更新粒子位置
    void Simulate()
    {
        // 1. Verlet积分 + 重力
        for (int i = 0; i < particles.Count; i++)
        {
            RopeParticle p = particles[i];
            if (p.pinned) continue;

            Vector3 vel = (p.pos - p.oldPos) * damping;
            p.oldPos = p.pos;
            p.pos += vel + Vector3.down * gravity * Time.fixedDeltaTime * Time.fixedDeltaTime;
            particles[i] = p;
        }

        // 2. 距离约束（多次迭代稳定绳索）
        for (int iter = 0; iter < constraintIter; iter++)
        {
            for (int i = 0; i < particles.Count - 1; i++)
            {
                RopeParticle a = particles[i];
                RopeParticle b = particles[i + 1];

                Vector3 delta = b.pos - a.pos;
                float dist = delta.magnitude;
                float diff = (dist - segmentLength) / dist;

                if (!a.pinned)
                {
                    a.pos += delta * diff * 0.5f;
                }
                if (!b.pinned)
                {
                    b.pos -= delta * diff * 0.5f;
                }
                particles[i] = a;
                particles[i + 1] = b;
            }
        }
    }

    // LineRenderer渲染绳索
    void DrawRope()
    {
        for (int i = 0; i < particles.Count; i++)
        {
            line.SetPosition(i, particles[i].pos);
        }
    }
}


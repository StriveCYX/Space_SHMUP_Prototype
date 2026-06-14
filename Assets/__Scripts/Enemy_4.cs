using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Part另一个可序列化的数据存储类，与WeaponDefinition类似
/// </summary>
[System.Serializable]
public class Part
{
    // 下面三个字段需要在检视面板中进行定义
    public string name;         // 组件的名称
    public float health;        // 组件的生命值
    public string[] protectedBy;    // 保护该组件的其他组件

    // 这两个字段将在Start()代码中自动设置
    // 像这样的缓存变量可以让程序更快，并且更容易访问
    [HideInInspector]       // 使变量不会在检视面板的下一行出现
    public GameObject go;       // 组件的游戏对象引用
    [HideInInspector]
    public Material mat;        // 显示伤害的材质
}

/// <summary>
/// Enemy_4最开始将出现在屏幕之外，
/// 然后在屏幕内随机选取一个运动终点
/// 到达终点之后，它会在屏幕内随机选取另外一个运动终点，直至被玩家消灭
/// </summary>
public class Enemy_4 : Enemy
{
    [Header("Set in Inspector: Enemy_4")]
    public Part[] parts;        // 存储敌机各组件的数组

    public Vector3 p0, p1;      // 插值的p0和p1
    public float timeStart;     // Enemy_4的出生时间
    public float duration = 4;      // Enemy_4每段运动的时间长度

    // Start is called before the first frame update
    void Start()
    {
        // Main.SpawnEnemy()中已经选定了一个初始位置
        // 所以把这个点作为初始的p0和p1

        p0 = p1 = pos;

        InitMovement();

        // 分别缓存每个组块的游戏对象&材质
        Transform t;
        foreach(Part prt in parts)
        {
            t = transform.Find(prt.name);
            if (t != null)
            {
                prt.go = t.gameObject;
                prt.mat = prt.go.GetComponent<Renderer>().material;
            }
        }
    }

    void InitMovement()
    {
        p0 = p1;        // 设置p0为之前的p1
        // 为p1分配新的屏幕位置
        float widMinRad = bndCheck.camWidth - bndCheck.radius;
        float hgtMinRad = bndCheck.camHeight - bndCheck.radius;
        p1.x = Random.Range(-widMinRad, widMinRad);
        p1.y = Random.Range(-hgtMinRad, hgtMinRad);
        //重置时间
        timeStart = Time.time;
    }

    public override void Move()
    {
        // 这个函数使用线性插值发彻底重写了Enemy.move()
        float u = (Time.time - timeStart) / duration;
        if (u >= 1)
        {
            InitMovement();
            u = 0;
        }

        u = 1 - Mathf.Pow(1 - u, 2);    // u值使用慢速结束的平滑过渡

        pos = (1 - u) * p0 + u * p1;    // 简单线性插值
    }

    // 下面两个函数在this.parts中按名称或游戏对象查找某个组件
    Part FindPart(string n)
    {
        foreach(Part prt in parts)
        {
            if (prt.name == n)
            {
                return (prt);
            }
        }
        return (null) ;
    }

    Part FindPart(GameObject go)
    {
        foreach(Part prt in parts)
        {
            if (prt.go == go)
            {
                return (prt);
            }
        }
        return (null);
    }

    // 下面的函数判断组件是否被摧毁，是则返回true，否则返回false
    bool Destroyed(GameObject go)
    {
        return (Destroyed(FindPart(go)));
    }

    bool Destroyed(string n)
    {
        return (Destroyed(FindPart(n)));
    }

    bool Destroyed(Part prt)
    {
        if(prt == null)     // 如果传入的参数不是真正的组件
        {
            return true;        // 返回true（表示它确实已被摧毁）
        }
        // 返回prt.health<=0的比较结果
        // 如果组件的生命值prt.health小于或等于0，则返回true（表示它确实已被摧毁）
        return (prt.health <= 0);
    }

    // 这个函数将改变组件的颜色，而非整架敌机的颜色
    void ShowLocalizedDamage(Material m)
    {
        m.color = Color.red;

        damageDoneTime = Time.time + showDamageDuration;
        showingDamage = true;
    }

    // 这个函数将重写Enemy.cs中的OnCollisionEnter
    private void OnCollisionEnter(Collision coll)
    {
        GameObject other = coll.gameObject;
        switch (other.tag)
        {
            case "ProjectileHero":
                Projectile p = other.GetComponent<Projectile>();
                // 如果敌机离开屏幕，则不会收到伤害
                if (!bndCheck.isOnScreen)
                {
                    Destroy(other);
                    break;
                }

                // 给敌机造成伤害

                GameObject goHit = coll.contacts[0].thisCollider.gameObject;
                Part prtHit = FindPart(goHit);
                if(prtHit == null)      // 如果未找到被击中的组件prtHit
                {
                    goHit = coll.contacts[0].otherCollider.gameObject;
                    prtHit = FindPart(goHit);
                }
                // 检查该组件是否收到保护
                if(prtHit.protectedBy!=null)
                {
                    foreach(string s in prtHit.protectedBy)
                    {
                        // 如果保护它的组件还未被摧毁.....
                        if (!Destroyed(s))
                        {
                            //  则暂时不对该组件造成伤害
                            Destroy(other);     // 销毁弹丸ProjectileHero
                            return;     // 在造成伤害之前返回
                        }
                    }
                }
                // 如果它未被保护，则会收到伤害
                // 根据弹丸类型Projectile.type和字典Main.W_DEFS得到伤害值
                prtHit.health -= Main.GetWeaponDefinition(p.type).damageOnHit;
                // 在该组件上显示伤害效果
                ShowLocalizedDamage(prtHit.mat);
                if (prtHit.health <= 0)
                { 
                    // 禁用被伤害的组件，而不是消灭整架敌机
                    prtHit.go.SetActive(false);
                }
                // 查看是否整架已被消灭
                bool allDestroyed = true;       // 假设它已经被消灭
                foreach(Part prt in parts)
                {
                    if (!Destroyed(prt))        // 如果有一个组件仍然存在
                    {
                        allDestroyed = false;   // 则将allDestroyed设置为false
                        break;  // 并跳出循环
                    }
                }
                if (allDestroyed)       // 如果它确实已经完全被消灭
                {
                    // 通知Main单例对象该敌机已经被消灭
                    Main.S.ShipDestroyed(this);
                    //消灭该敌机
                    Destroy(this.gameObject);
                }
                Destroy(other);     // 销毁弹丸ProjectileHero
                break;
        }
    }
}

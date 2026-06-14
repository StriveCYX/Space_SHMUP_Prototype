using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hero : MonoBehaviour
{
    static public Hero S; // Singleton
    //int index = 0;  // 我加的
    [Header("Set in Inspector")]
    // These fields control the movement of the ship
    public float speed = 30;
    public float rollMult = -45;
    public float pitchMult = 30;
    public float gameRestartDelay = 2f;
    public GameObject projectilePrefab;
    public float projectileSpeed = 40;
    public Weapon[] weapons;
    [Header("Set Dynamically")]
    [SerializeField]
    public float _shieldLevel = 1;

    //此变量用于存储最后一次触发护盾碰撞器的游戏对象
    public GameObject lastTriggerGo = null;

    //声明一个新的授权类型WeaponFireDelegate
    public delegate void WeaponFireDelegate();
    //创建一个名为fireDelegate的WeapoinFireDelegate类型字段
    public WeaponFireDelegate fireDelegate;

    // Start is called before the first frame update
    void Start() {
        if (S == null) {
            S = this; // Set the Singleton // a
        } else {
            Debug.LogError("Hero.Awake() - Attempted to assign second Hero.S!");
        }
        //fireDelegate += TempFire;

        // 重置武器，让主角飞船从1个高爆武器开始
        ClearWeapons();
        weapons[0].SetType(WeaponType.blaster);
    }

    // Update is called once per frame
    void Update() {
        // Pull in information from the Input class
        float xAxis = Input.GetAxis("Horizontal");
        float yAxis = Input.GetAxis("Vertical");
        // Change transform.position based on the axes
        Vector3 pos = transform.position;
        pos.x += xAxis * speed * Time.deltaTime;
        pos.y += yAxis * speed * Time.deltaTime;
        transform.position = pos;
        // Rotate the ship to make it feel more dynamic 
        transform.rotation = Quaternion.Euler(yAxis * pitchMult, xAxis * rollMult, 0);

        //	Allow	the	ship	to	fire	
        //	if	(	Input.GetKeyDown(KeyCode.Space)	)	{	//	c	
        //	TempFire();	//	c	
        //	}	//	c	
        //	Use	the	fireDelegate	to	fire	Weapons	
        //	First,	make	sure	the	button	is	pressed:	Axis("Jump")	
        //	Then	ensure	that	fireDelegate	isn't	null	to	avoid	an	error	
        if (Input.GetAxis("Jump") == 1 && fireDelegate != null)     //	d
        {
            fireDelegate(); //	e	
        }
    }

    void TempFire()     //	f	
    {
        GameObject projGO = Instantiate<GameObject>(projectilePrefab);
        projGO.transform.position = transform.position;
        Rigidbody rigidB = projGO.GetComponent<Rigidbody>();
        //	rigidB.velocity	=	Vector3.up	*	projectileSpeed;	//	g	
        Projectile proj = projGO.GetComponent<Projectile>();    //	h	
        proj.type = WeaponType.blaster;
        float tSpeed = Main.GetWeaponDefinition(proj.type).velocity;
        rigidB.velocity = Vector3.up * tSpeed;
    }

    void OnTriggerEnter(Collider other) {
        Transform rootT = other.gameObject.transform.root;
        GameObject go = rootT.gameObject;
        //print("触发碰撞事件："+go.name);

        //	Make	sure	it's	not	the	same	triggering	go	as	last	time
        if (go == lastTriggerGo)
        {   //	c
            return;
        }
        lastTriggerGo = go; //	d
        if (go.tag == "Enemy")
        {   //	If	the	shield	was	triggered	by	an	enemy
            shieldLevel--;  //	Decrease	the	level	of	the	shield	by	1
            Destroy(go);    //	…	and	Destroy	the	enemy	//	e
        } else if ("PowerUp" == go.tag)
        {
            //如果护盾道具触发
            AbsorbPowerUp(go);
        }
        else
        {
            print("Triggered	by	non-Enemy:	" + go.name); //	f
        }
    }

    public void AbsorbPowerUp(GameObject go)
    {
        PowerUp pu = go.GetComponent<PowerUp>();
        switch (pu.type)
        {
            case WeaponType.shield:
                shieldLevel++;
                break;
            default:
                //if (pu.type == weapons[0].type) // 如果是任何一种武器升级道具
                //{
                //    Weapon w = GetEmptyWeaponSlot();
                //    if (w != null)
                //    {
                //        // 将其赋值给pu.type
                //        w.SetType(pu.type);
                //    }
                //}
                //else    // 如果武器类型不一样
                //{
                //    ClearWeapons();
                //    //weapons[0].SetType(pu.type);
                //    foreach(Weapon w in weapons)
                //    {
                //        w.SetType(pu.type);
                //    }
                //}
                Weapon w = GetEmptyWeaponSlot();
                if (w != null)
                {
                    // 将其赋值给pu.type
                    w.SetType(pu.type);
                }
                else
                {
                    //ClearWeapons();
                    //weapons[0].SetType(pu.type);
                    for(int i = 0; i < weapons.Length; ++i)
                    {
                        if (weapons[i].type != pu.type)
                        {
                            weapons[i].SetType(pu.type);
                            break;
                        }
                    }
                    //weapons[index].SetType(pu.type);
                    //index=(index+1)%weapons.Length;
                }
                break;
        }
        pu.AbsorbedBy(this.gameObject);
    }

    public float shieldLevel{
        get {
            return (_shieldLevel);
        }
        set{
            _shieldLevel = Mathf.Min(value,4);
            //如果护盾等级小于0
            if(value<0){
                Destroy(this.gameObject);
                Main.S.DelayedRestart(gameRestartDelay);
            }
        }
    }

    Weapon GetEmptyWeaponSlot()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i].type == WeaponType.none)
            {
                return (weapons[i]);
            }
        }
        return (null);
    }

    void ClearWeapons()
    {
        foreach(Weapon w in weapons)
        {
            w.SetType(WeaponType.none);
        }
    }
}

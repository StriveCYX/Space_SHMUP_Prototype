using System.Collections;               // Required for Arrays & other Collections
using System.Collections.Generic;       // Required to use Lists or Dictionaries
using UnityEngine;                      // Required for Unity
using UnityEngine.SceneManagement;      // For loading & reloading of scenes

public class Main : MonoBehaviour {
    static public Main S; // A singleton for Main
    static Dictionary<WeaponType, WeaponDefinition> WEAP_DICT;
    [Header("Set in Inspector")]
    public GameObject[] prefabEnemies;          // Array of Enemy prefabs
    public float enemySpawnPerSecond = 0.5f;    // # Enemies/second
    public float enemyDefaultPadding = 1.5f;    // Padding for position
    public WeaponDefinition[] weaponDefinitions;
    public GameObject prefabPowerUp;
    public WeaponType[] powerUpFrequency = new WeaponType[]
    {
        WeaponType.blaster,
        WeaponType.blaster,
        WeaponType.spread,
        WeaponType.shield
    };
    private BoundsCheck bndCheck;

    public void ShipDestroyed( Enemy e)
    {
        // 掉落升级道具
        if (Random.value <= e.powerUpDropChance)
        {
            int ndx = Random.Range(0,powerUpFrequency.Length);
            WeaponType puType = powerUpFrequency[ndx];
            // 生成升级道具的概率
            GameObject go = Instantiate(prefabPowerUp) as GameObject;
            PowerUp pu = go.GetComponent<PowerUp>();
            // 将其设置为正确的武器类型
            pu.SetType(puType);

            // 将其摆放在被敌机被消灭时的位置
            pu.transform.position = e.transform.position;
        }
    }

    void Awake() {    
        S = this;

        // Set bndCheck to reference the BoundsCheck component on this GameObject
        bndCheck = GetComponent<BoundsCheck>();
        // Invoke SpawnEnemy() once (in 2 seconds, based on default values)
        Invoke( "SpawnEnemy", 1f/enemySpawnPerSecond ); // a
        WEAP_DICT=new Dictionary<WeaponType, WeaponDefinition>();
        foreach(WeaponDefinition def in weaponDefinitions)
        {
            WEAP_DICT[def.type] = def;
        }
        
    }

    public void SpawnEnemy() {
        // Pick a random Enemy prefab to instantiate
        int ndx = Random.Range(0, prefabEnemies.Length); // b
        GameObject go = Instantiate<GameObject>( prefabEnemies[ ndx ] ); // c

        // Position the Enemy above the screen with a random x position
        float enemyPadding = enemyDefaultPadding; // d
        if (go.GetComponent<BoundsCheck>() != null) { // e
            enemyPadding = Mathf.Abs( go.GetComponent<BoundsCheck>().radius );
        }

        // Set the initial position for the spawned Enemy // f
        Vector3 pos = Vector3.zero;
        float xMin = -bndCheck.camWidth + enemyPadding;
        float xMax = bndCheck.camWidth - enemyPadding;
        pos.x = Random.Range( xMin, xMax );
        pos.y = bndCheck.camHeight + enemyPadding;
        go.transform.position = pos;
        // Invoke SpawnEnemy() again
        Invoke( "SpawnEnemy", 1f/enemySpawnPerSecond ); // g

        
    }

    public void DelayedRestart(float delay){
        //延时调用Restart()方法，延时秒数为delay变量的值
        Invoke("Restart",delay);
    }

    public void Restart(){
        //重新加载场景__Scene_0，重新开始游戏
        SceneManager.LoadScene("__Scene_0");
    }

    ///	<summary>	
    ///	Static	function	that	gets	a	WeaponDefinition	from	the	WEAP_DICT static
    ///	protected	field	of	the	Main	class.	
    ///	</summary>
    ///	<returns>The	WeaponDefinition	or,	if	there	is	no	WeaponDefinition with
    ///	the	WeaponType	passed	in,	returns	a	new	WeaponDefinition	with	a	
    ///	WeaponType	of	none..</returns>	
    ///	<param	name="wt">The	WeaponType	of	the	desiredWeaponDefinition</param>	
    static public WeaponDefinition GetWeaponDefinition(WeaponType wt)   //a
    {
        //	Check	to	make	sure	that	the	key	exists	in	the	Dictionary	
        //	Attempting	to	retrieve	a	key	that	didn't	exist,	would	throw	an	error,
        //	so	the	following	if	statement	is	important.	
        if (WEAP_DICT.ContainsKey(wt))
        {   //	b	
            return (WEAP_DICT[wt]);
        }
        //	This	returns	a	new	WeaponDefinition	with	a	type	of	WeaponType.none,	
        //	which	means	it	has	failed	to	find	the	right	WeaponDefinition	
        return (new WeaponDefinition());    //	c	
    }
}

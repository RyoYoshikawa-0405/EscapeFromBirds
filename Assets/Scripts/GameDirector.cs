using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    GameObject hpGauge; 
    public GameObject player;

    public int maxHp = 100; // プレイヤーの最大HP
    private int currentHp;  // 現在のHP

    void Start()
    {
        this.hpGauge = GameObject.Find("hp_Gauge");

        this.currentHp = this.maxHp;//HPを初期化
    }

    //HPゲージの管理
    public void DecreaseHp(int damage)
    {
        this.currentHp -= damage;
        Debug.Log("Player HP: " + currentHp);

        // HPゲージのfillを管理
        float fill = (float)this.currentHp / this.maxHp;
        this.hpGauge.GetComponent<Image>().fillAmount = fill;

        if(currentHp <= 0)
        {
            Die();
        }
    }

    // 死亡したときの処理
    void Die()
    {
        Debug.Log("Player Died!");

        // プレイヤーオブジェクトを破壊する
        Destroy(player);
        SceneManager.LoadScene("GameOverScene");
        
    }
}

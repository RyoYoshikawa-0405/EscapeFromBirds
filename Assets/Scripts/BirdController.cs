using UnityEngine;

public class BirdController : MonoBehaviour
{
    [Header("鳥の速度（0.1以下が適切）")]
    public float birdSpeed = 0.05f;

    [Header("攻撃力")]
    public int attackDamage = 10;

    void Start()
    {
        
    }

    void Update()
    {
        //右から左へ移動
        transform.Translate(-birdSpeed, 0, 0);

        //画面外に出たオブジェクトを破壊
        if (transform.position.x < -9.0f)
        {
            Destroy(gameObject);
        }
    }

    public void Defeated()
    {
        // 衝突後、数秒後に破壊
        Destroy(gameObject, 0.05f);
    }
}

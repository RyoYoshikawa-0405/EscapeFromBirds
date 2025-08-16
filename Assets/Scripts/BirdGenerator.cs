using UnityEngine;

public class BirdGenerator : MonoBehaviour
{
    public GameObject birdPrefab;         //普通の鳥
    public GameObject SpecialBirdPrefab;  //特殊な、通常よりダメージの大きい鳥

    float span = 1.0f;
    float delta = 0;

    private int spawnCount = 0;

    void Update()
    {
        this.delta += Time.deltaTime;
        if(this.delta > this.span)
        {
            this.delta = 0;

            this.spawnCount++;

            GameObject prefabToSpawn;

            //10匹に1匹、色違いの鳥を生成
            if (spawnCount % 10 == 0)
            {
                prefabToSpawn = SpecialBirdPrefab;
            }
            else
            {
                prefabToSpawn = birdPrefab;
            }


            
            GameObject go = Instantiate(prefabToSpawn);
            int px = Random.Range(-2, 3);
            go.transform.position = new Vector3(9, px, 0);
        }
    }
}
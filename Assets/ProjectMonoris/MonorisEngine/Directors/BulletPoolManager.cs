using UnityEngine;using System.Collections.Generic;using MonorisEngine.Directors.Tools;
using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.MonoBeer;

namespace MonorisEngine.Directors
{

    public class BulletPoolManager : MonoBehaviour
    {
       public static BulletPoolManager Instance { get; private set; }

        Queue<GameObject> bulletPoolQueue = new(); // 白紙バレットプールキュー
        List<GameObject> onScreenBulletList = new(); // 画面上の弾リスト
        Dictionary<GameObject, IBulletMonoBeer> bulletObjToBeerDict = new(); // [Prefab]▶[Beer] 辞書
        Dictionary<TeamType, int> totalTeamBulletsDict = new(); // チーム毎の白紙弾丸必要数
        Dictionary<TeamType, int> currentTeamBulletCountDict = new(); // チーム毎の残り弾丸数


        [SerializeField] GameObject whiteBullet;


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                // DontDestroyOnLoad(gameObject); // 必要に応じて
            }
            else
            {
                Destroy(gameObject);
            }
        }

       


        public void BulletCountRequest(TeamType team, int count)
        {
            if (totalTeamBulletsDict.TryGetValue(team, out int currentMax))
            {
                // 💡 既存のチーム：大きい方の値で【上書き更新】！
                totalTeamBulletsDict[team] = Mathf.Max(currentMax, count);
            }
            else
            {
                // 💡 初めてのチーム：Dictionary に【新規追加】！
                totalTeamBulletsDict[team] = count;
            }
        }


        public void GetLeadyBulletPool(List<TeamType> allTeams)
        {
            // 白紙弾丸必要数を演算
            int totalBullet = 0;
            foreach (var team in allTeams)
            {
                if (totalTeamBulletsDict.TryGetValue(team, out int demand))
                {
                    totalBullet += demand;
                    currentTeamBulletCountDict.Add(team, demand); // チーム毎の最大数で初期化
                }
            }

            // 白紙弾丸生成
           InstantiateWhiteBullets(totalBullet);

        }


        public void InstantiateWhiteBullets(int total)
        {
            if (whiteBullet == null)
            {
                Debug.Log("BulletPoolManager : White Bullet の Prefab がアタッチされていません！");
                return;
            }

            for (int i = 0; i < total; i++)
            {
                // 自分の子オブジェクトとして白紙弾を生成
                GameObject bulletObj = Instantiate(whiteBullet, transform);
                var component = bulletObj.GetComponent<IBulletMonoBeer>();
                component.Setup(); // 弾丸のコントローラーを作ってもらう

                // [バレット] ▶ [Beer]　辞書作成
                bulletObjToBeerDict.Add(bulletObj, component);

                bulletPoolQueue.Enqueue(bulletObj); // キューに詰める
                bulletObj.SetActive(false); // 不活性化
            }
        }


        public bool Spawn(ShooterInfo shooterInfo, ShootingGunInfo gunInfo, RangedWeaponDataSO gunData)
        {
            TeamType myTeam = shooterInfo.myTeam;
            if (!currentTeamBulletCountDict.TryGetValue(myTeam, out int teamBulletCount))
            {
                Debug.LogWarning(
                    $"{this}: チーム {myTeam} の弾数プールが未登録です（CharacterDataSO.demandTotalBullets を確認してください）"
                    );
            }

            // チームの合計バレット数を超えれば弾は打たせない
            if (teamBulletCount <= 0) return false;

            // --------------------------------------------------
            // 💡 銃ごとの個数制限（上限に達していたら一番古い弾を実体ごと押し出し消滅！）
            // --------------------------------------------------
            if (!gunInfo.shootingInfo.CheckCanShoot())
            {
                GameObject oldestBullet = gunInfo.shootingInfo.GetMostOldBullet();
                if (oldestBullet != null)
                {
                    DeSpawn(oldestBullet, gunInfo.shootingInfo, myTeam);
                }
            }

            // --------------------------------------------------
            // 💡 バレットプール全体の空きチェック
            // --------------------------------------------------
            if (bulletPoolQueue.Count == 0)
            {
                Debug.LogWarning($"{this}: バレットプールが完全に枯渇しました。");
                return false;
            }

            var bulletObj = bulletPoolQueue.Dequeue(); // 白紙バレット取り出し

            // 弾丸が登録されていなければリターン
            if (!bulletObjToBeerDict.TryGetValue(bulletObj, out var bulleBeer))
            {
                Debug.LogWarning($"{this}: 未登録の弾丸を発射しようとしたため処理を中断します。");
                return false;
            }

            // マネージャーの全体リストに追加
            onScreenBulletList.Add(bulletObj);

            // チーム残弾数を1減らす
            currentTeamBulletCountDict[shooterInfo.myTeam] = teamBulletCount - 1;

            // 銃の管理リストに弾を登録
            gunInfo.shootingInfo.IncreaseNewBullet(bulletObj);

            // 弾を初期化して活性化
            bulleBeer.GetBulletController.Initialization(shooterInfo, gunInfo, gunData);
            bulletObj.SetActive(true);

            return true;
        }


        public void DeSpawn(GameObject bulletObj, ShootingInfo info, TeamType team)
        {
            bulletObj.SetActive(false); // 不活性化

            onScreenBulletList.Remove(bulletObj); // マネージャーが管理する全体リストから除外
            info.DecreaseBullet(bulletObj); // 銃ごとのリストから除外

            // チームの残弾数を1回復（枠を戻す）
            if (currentTeamBulletCountDict.ContainsKey(team))
            {
                currentTeamBulletCountDict[team]++;
            }

            bulletPoolQueue.Enqueue(bulletObj); // バレットプールに戻す
        }


        public void TickAllScreenBullets(float dt)
        {
            for (int i = onScreenBulletList.Count - 1; i >= 0; i--)
            {
                if (i >= onScreenBulletList.Count) continue;
                var bulletObj = onScreenBulletList[i];
                bulletObjToBeerDict[bulletObj].PlayControllerTickMethod(dt);
            }

            //Debug.Log($"current On Screeb Bullet Total : {onScreenBulletList.Count}");
        }



        // End Of Class
    }

    // End Of Name Space
}
using UnityEngine;
namespace MonorisEngine.Directors.Tools{
    public static class BulletAngleTable
    {
        // 💡 0〜359度に対応する単位ベクトルテーブル
        private static readonly Vector2[] DirTable = new Vector2[360]; // 角度を単位ベクトルに変換
        private static readonly float[] DotTable = new float[181]; // 角度を内積値に変換

        // ゲーム実行時、Unityが速攻で実行してくれる
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Prewarm()
        {
            // 起動時に360個分だけあらかじめ計算！
            for (int i = 0; i < 360; i++)
            {
                float rad = i * Mathf.Deg2Rad;
                DirTable[i] = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            }
            for (int i = 0; i <= 180; i++)
            {
                DotTable[i] = Mathf.Cos(i * Mathf.Deg2Rad);
            }
        }

        // 🎯 角度（整数）を渡すだけで【計算コストゼロ】で方向を取得！
        public static Vector2 DegToNormalizedDir(int degree)
        {
            // マイナス角度や360度以上も 0〜359 の範囲に安全に収める
            int index = (degree % 360 + 360) % 360;
            return DirTable[index];
        }

        // 内積から角度の近似値（int 0~180°）を割り出す
        public static int DotToAngleDeg(float dot)
        {
            dot = Mathf.Clamp(dot, -1f, 1f);

            int low = 0;
            int high = 180;

            // 二分探索　ー　範囲を半分ずつ絞り込む（最大8回で終わる！）
            while (low < high)
            {
                int mid = (low + high) >> 1;
                if (DotTable[mid] > dot)
                    low = mid + 1;
                else
                    high = mid;
            }

            // low と low - 1 のうち、より dot に近い方を返す
            if (low > 0 && Mathf.Abs(DotTable[low - 1] - dot) < Mathf.Abs(DotTable[low] - dot))
            {
                return low - 1;
            }

            return low;
        }


        /// <summary>
        /// 2つの単位ベクトル間の符号付き角度差（-180〜180°）を返す（2D外積 + DotToAngleDeg）
        /// </summary>
        public static int SignedAngleDeg(Vector2 fromDir, Vector2 toDir)
        {
            float dot = Vector2.Dot(fromDir, toDir);
            int diffDeg = DotToAngleDeg(dot);
            float crossZ = fromDir.x * toDir.y - fromDir.y * toDir.x;
            return crossZ >= 0f ? diffDeg : -diffDeg;
        }

        /// <summary>
        /// 単位ベクトルからワールド角度（-180〜180°）を返す
        /// </summary>
        public static int NormalizedDirToAngleDeg(Vector2 dir)
        {
            int deg = DotToAngleDeg(dir.x);
            return dir.y >= 0f ? deg : -deg;
        }



        // End Of Class
    }

    // End Of Name Space
}


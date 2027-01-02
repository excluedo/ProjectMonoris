using UnityEngine;using MonorisEngine.Directors;using MonorisEngine.Core;
using MonorisEngine.Defines;
using MonorisEngine.States.Base.Actions;


namespace MonorisEngine.States.Base.Actions.Attack
{
    public class Attack_ComboReception : ActionState
    {

        int frameCounter;


        public Attack_ComboReception(IController controller, ref CharacterContext ctx)
            : base(controller, ref ctx)
        {

        }



        public override void Enter(ref CharacterContext ctx)
        {
            base.Enter(ref ctx);
            // Enterと同時に、他のステートフラグを折る。
            PurifyAndSetState(ref ctx, StateType.AttackComboReception);
            SetControlState_LockAll_NonReserve(ref ctx);
            Debug.Log($"⚔️{ctx.myName}:　コンボ受付に入りました。　先行入力をチェックします。 " +
                $"reserve - {ctx.reservation.reservedAction} : H - {ctx.reservation.reservedHInput} " +
                $": V - {ctx.reservation.reservedVInput} AttackData={ctx.currentAttackData}" +
                $" Frame:{GameDirector.Instance.currentTotalFrame}");


            if (HasComboReception(ref ctx))
            {
                return; // 先行入力が入っていれば１Fで即座にコンボ派生！
            }

            Debug.Log($"⚔️{ctx.myName}:　先行入力チェック終了。　コンボ受付を継続します。" +
                $" Frame:{GameDirector.Instance.currentTotalFrame}");

            frameCounter = 0;

        }



        public override void Execute(ref CharacterContext ctx)
        {
            base.Execute(ref ctx);

            // ステートの切り替わりがあればReturn
            if (ctx.charaCtx.hasStateTransitioned) return;

            // 物理物理！！
            ctx.Systems.Moving.CalculateBaseMove(ref ctx);

            frameCounter++;

            // 攻撃ステートはジャンプ・ドッジ・ガード・スコープでいつでもキャンセルできる。
            if (ImmediateAttackCancel(ref ctx)) return;

            // 攻擊入力があれば実行して即終了
            if (HasComboReception(ref ctx))
            {
                return;
            }


            // 15F経過で、移動でもキャンセルできる（移動しなければMikiriタイムは続くー　という仕様）
            // ただし……AttackLw_4（下入力）でもMikiriができるように、スティック入力の閾値は高く設定させていただく
            if (frameCounter >= 15 && Mathf.Abs(ctx.charaCtx.moveInput.x) >= 0.9f)
            {
                Debug.Log($"⚔️{ctx.myName}:　経過フレーム[{frameCounter} >= 15] につき移動入力にてコンボ受付（攻擊）終了。" +
                    $" Frame:{GameDirector.Instance.currentTotalFrame}");
                PurifyAndSetState(ref ctx, StateType.AttackWindDown); // 最終処理へ
                Broadcast(ref ctx, StateType.AttackWindDown);
                return;
            }


            // コンボ受付ステート終了　▶　フォロースルーに移ります
            if (ctx.attack.currentTotalFrames >= ctx.attack.comboReceptionEndFrame)
            {
                Debug.Log($"⚔️{ctx.myName}:　コンボ受付終了。　フォロースルーに入ります！" +
                    $" Frame:{GameDirector.Instance.currentTotalFrame}");
                PurifyAndSetState(ref ctx, StateType.AttackFollowThrough);
                Broadcast(ref ctx, StateType.AttackFollowThrough);
                return;
            }

        }



        bool HasComboReception(ref CharacterContext ctx)
        {
            bool isSmash = ctx.charaCtx.isSmashDown || ctx.reservation.reservedAction == ReservedAction.Smash;
            bool isAttack = ctx.charaCtx.isAttackDown || ctx.reservation.reservedAction == ReservedAction.Attack;

            // 攻擊または攻擊リザーブがあればコンボを確認し実行
            if (isAttack || isSmash)
            {
                // コンボ派生データを取得
                if (ctx.Systems.AttackHandler.GetNextComboData(ref ctx))
                {
                    // コンボ派生が見つかればコンボ実行
                    if (ctx.currentAttackData != null)
                    {
                        if (isAttack)
                        {
                            PurifyAndSetState(ref ctx, StateType.Attacking);
                            Broadcast(ref ctx, StateType.Attacking); // 即実行！
                            Debug.Log($"⚔️{ctx.myName}:　コンボアタックが実行されました！　コンボ受付終了します。 " +
                                $"Frame = {GameDirector.Instance.currentTotalFrame}");
                            return true;
                        }
                        else if (isSmash)
                        {
                            var smashData = ctx.currentAttackData; // 一旦データをバックアップしといて
                            Debug.Log($"{ctx.myName}: AttackData = {ctx.currentAttackData}");
                            ctx.Systems.Attack.FinalizeAttack(ref ctx); // 攻擊終了でAttackDataもなくなるから
                            ctx.currentAttackData = smashData; // コンボデータを戻してあげる
                            Debug.Log($"{ctx.myName}: AttackData = {ctx.currentAttackData}");
                            PurifyAndSetState(ref ctx, StateType.SmashStartup);
                            Broadcast(ref ctx, StateType.SmashStartup);
                            Debug.Log($"⚔️{ctx.myName}:　コンボスマッシュスタートアップ{ctx.currentAttackData}が実行されました！" +
                                $"　コンボ受付終了します。 Frame = {GameDirector.Instance.currentTotalFrame}");
                            return true;
                        }
                    }
                }
                else
                {
                    // コンボ派生がなければ、イニシャルアタック！
                    if (ctx.currentAttackData != null)
                    {
                        if (isAttack)
                        {
                            PurifyAndSetState(ref ctx, StateType.Attacking);
                            Broadcast(ref ctx, StateType.Attacking); // 即実行！
                            Debug.Log($"⚔️{ctx.myName}:　イニシャルアタックが実行されました！　コンボ受付終了します。");
                            return true;
                        }
                        if (isSmash)
                        {
                            ctx.Systems.Attack.FinalizeAttack(ref ctx);
                            Debug.Log($"{ctx.myName}: AttackData = {ctx.currentAttackData}");
                            PurifyAndSetState(ref ctx, StateType.SmashStartup);
                            Broadcast(ref ctx, StateType.SmashStartup); // 即実行！
                            Debug.Log($"⚔️{ctx.myName}:　スマッシュスタートアップステートへ遷移。　コンボ受付終了します。");
                            return true;
                        }
                    }
                }
            }

            //if (ctx.reservation.reservedAction == ReservedAction.Scope)
            //{
            //    ctx.Systems.Attack.StopAttackRequest(ref ctx);
            //    PurifyAndSetState(ref ctx, StateType.RangedWPScoping);
            //    return true;
            //}

            return false;
        }

        // End Of Class
    }

    // End Of Name Space
}

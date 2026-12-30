using UnityEngine;
using MonorisEngine.Core;


namespace MonorisEngine.States
{
    public abstract class AssamState
    {

        protected AssamState(IController controller, ref CharacterContext ctx)
        {

        }

        // Executeはステートの切り替えをするところ
        public abstract void Execute(ref CharacterContext ctx);

        // Enterは1度だけ実行する初期化の場所
        public abstract void Enter(ref CharacterContext ctx);

    }

}

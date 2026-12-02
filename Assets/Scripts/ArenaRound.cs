using UnityEngine;
using UnityEngine.SceneManagement;

namespace OrbitRoll
{
    public sealed class ArenaRound : MonoBehaviour
    {
        [SerializeField] private RollPlayer player;
        [SerializeField] private OrbitPursuer pursuer;
        [SerializeField] private ArenaHud hud;
        [SerializeField] private Transform pickups;
        [SerializeField, Min(1f)] private float timeLimit = 75f;

        private enum Phase { Ready, Running, Finished, Restarting }

        private Phase phase;
        private float remaining;
        private int collected;
        private int total;

        public bool AllowsMovement => phase == Phase.Ready || phase == Phase.Running;

        private void Start()
        {
            total = pickups.GetComponentsInChildren<OrbitPickup>().Length;
            remaining = timeLimit;
            hud.SetScore(collected, total);
            hud.SetTime(remaining, timeLimit);
        }

        private void Update()
        {
            if (phase != Phase.Running)
                return;

            remaining = Mathf.Max(0f, remaining - Time.deltaTime);
            hud.SetTime(remaining, timeLimit);
            if (remaining <= 0f)
                Finish("Waktu habis", "Kumpulkan semua kristal sebelum 00:00.", false);
        }

        public void Begin()
        {
            if (phase != Phase.Ready)
                return;

            phase = Phase.Running;
            hud.StartRound();
            pursuer.StartChasing();
        }

        public void Collect(OrbitPickup pickup)
        {
            if (phase != Phase.Running || !pickup.gameObject.activeSelf)
                return;

            pickup.gameObject.SetActive(false);
            collected++;
            hud.SetScore(collected, total);

            if (collected == total)
                Finish("Arena bersih!", "Semua kristal berhasil dikumpulkan.", true);
        }

        public void Caught()
        {
            if (phase == Phase.Running)
                Finish("Tertangkap!", "Penjaga menyentuh bola.", false);
        }

        public void Restart()
        {
            if (phase == Phase.Restarting)
                return;

            phase = Phase.Restarting;
            SceneManager.LoadSceneAsync(gameObject.scene.buildIndex);
        }

        private void Finish(string title, string detail, bool won)
        {
            phase = Phase.Finished;
            player.Stop();
            pursuer.StopChasing();
            hud.ShowResult(title, detail, won);
        }
    }
}

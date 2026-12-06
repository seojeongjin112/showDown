using UnityEngine;

namespace ArenaBreak.Core
{
    // 보스가 나오면 보스방 입구를 닫는다. 열어 두면 플레이어는 문밖에서 쏠 수 있는데 보스는 방을 못 벗어나 일방적으로 맞기만 한다
    public class BossRoomLock : MonoBehaviour
    {
        [SerializeField] private EncounterZone _bossZone;
        [SerializeField] private WaveGate _entranceGate;

        private bool _locked;

        private void Awake()
        {
            if (_bossZone == null || _entranceGate == null)
            {
                Debug.LogError("BossRoomLock: 보스 구역 또는 입구 문이 비어 있다.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_bossZone != null)
            {
                _bossZone.EnemySpawned += OnEnemySpawned;
            }
        }

        private void OnDisable()
        {
            if (_bossZone != null)
            {
                _bossZone.EnemySpawned -= OnEnemySpawned;
            }
        }

        // 보스 구역은 플레이어가 문에서 충분히 안쪽으로 들어와야 적을 내므로, 이때 닫아야 문에 끼이지 않는다
        private void OnEnemySpawned(Health enemy)
        {
            if (_locked)
            {
                return;
            }

            _locked = true;
            _entranceGate.Close();
        }
    }
}

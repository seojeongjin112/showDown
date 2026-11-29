using System;
using UnityEngine;

namespace ArenaBreak.Core
{
    // 조우 구역이 낸 적을 모두 쓰러뜨려야 열리는 문. 보스 구역의 출구에 두어 보스를 지나쳐 도착 지역으로 가지 못하게 막는다
    public class EncounterClearGate : MonoBehaviour
    {
        [SerializeField] private EncounterZone _zone;
        [SerializeField] private WaveGate _gate;

        public bool IsOpened { get; private set; }

        public event Action Opened;

        private void Awake()
        {
            if (_zone == null || _gate == null)
            {
                Debug.LogError("EncounterClearGate: 조우 구역 또는 문이 비어 있다.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_zone == null)
            {
                return;
            }

            _zone.Cleared += OnZoneCleared;

            // 이 컴포넌트가 늦게 켜져 이미 정리된 뒤라면 이벤트를 놓쳤으므로 바로 연다
            if (_zone.IsCleared)
            {
                OnZoneCleared();
            }
        }

        private void OnDisable()
        {
            if (_zone != null)
            {
                _zone.Cleared -= OnZoneCleared;
            }
        }

        private void OnZoneCleared()
        {
            if (IsOpened)
            {
                return;
            }

            IsOpened = true;
            _gate.Open();
            Opened?.Invoke();
        }
    }
}

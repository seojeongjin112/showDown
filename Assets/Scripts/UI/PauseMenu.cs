using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ArenaBreak.UI
{
    // 판 도중에 P로 게임을 멈추고 계속하기·다시 시작·타이틀로를 고르게 한다. 강화 화면과 같은 방식으로 멈추고 되돌린다
    public class PauseMenu : MonoBehaviour
    {
        // 입력 에셋의 Player 맵에는 일시정지 액션이 없어서 여기서 직접 바인딩한다
        private const string PauseBinding = "<Keyboard>/p";

        [SerializeField] private GameObject _root;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _titleButton;
        [SerializeField] private string _titleSceneName = "Title";
        // 시점·이동·공격 입력을 꺼야 한다. 시점 스크립트는 끄면 커서가 풀리고 다시 켜면 잠긴다
        [SerializeField] private Behaviour[] _disableWhileOpen;
        // 커서가 풀린 동안 화면 중앙에 조준점이 남으면 마우스 포인터와 겹쳐 보인다
        [SerializeField] private GameObject[] _hideWhileOpen;

        private InputAction _pauseAction;
        private bool _isOpen;
        // 다른 화면이 먼저 꺼 둔 조작을 닫으면서 다시 켜지 않도록, 열 때 켜져 있던 것만 기억한다
        private readonly System.Collections.Generic.List<Behaviour> _disabledByMe = new System.Collections.Generic.List<Behaviour>();

        private void Awake()
        {
            _root.SetActive(false);
            _pauseAction = new InputAction("Pause", InputActionType.Button, PauseBinding);
        }

        private void OnEnable()
        {
            _pauseAction.Enable();
            _resumeButton.onClick.AddListener(Close);
            _retryButton.onClick.AddListener(Retry);
            _titleButton.onClick.AddListener(GoToTitle);
        }

        private void OnDisable()
        {
            _pauseAction.Disable();
            _resumeButton.onClick.RemoveListener(Close);
            _retryButton.onClick.RemoveListener(Retry);
            _titleButton.onClick.RemoveListener(GoToTitle);

            // 열린 채로 꺼지면 시간이 멈추고 커서가 풀린 채로 남는다
            if (_isOpen)
            {
                Close();
            }
        }

        private void OnDestroy()
        {
            _pauseAction?.Dispose();
        }

        // timeScale이 0이어도 Update는 돌기 때문에 멈춘 동안에도 P로 다시 닫을 수 있다
        private void Update()
        {
            if (!_pauseAction.WasPressedThisFrame())
            {
                return;
            }

            if (_isOpen)
            {
                Close();
            }
            else
            {
                TryOpen();
            }
        }

        private void TryOpen()
        {
            // 강화·게임오버·승리 화면이 이미 시간을 멈춰 두었으면 그 화면의 흐름을 끊지 않도록 열지 않는다
            if (Time.timeScale <= 0f)
            {
                return;
            }

            _isOpen = true;

            _disabledByMe.Clear();
            foreach (Behaviour behaviour in _disableWhileOpen)
            {
                if (behaviour != null && behaviour.enabled)
                {
                    behaviour.enabled = false;
                    _disabledByMe.Add(behaviour);
                }
            }

            foreach (GameObject target in _hideWhileOpen)
            {
                if (target != null)
                {
                    target.SetActive(false);
                }
            }

            _root.SetActive(true);
            Time.timeScale = 0f;
        }

        private void Close()
        {
            if (!_isOpen)
            {
                return;
            }

            _isOpen = false;
            _root.SetActive(false);
            Time.timeScale = 1f;

            // 열린 채로 플레이를 끝내면 대상이 먼저 파괴되어 있을 수 있어서 비어 있는지 본다
            foreach (GameObject target in _hideWhileOpen)
            {
                if (target != null)
                {
                    target.SetActive(true);
                }
            }

            foreach (Behaviour behaviour in _disabledByMe)
            {
                if (behaviour != null)
                {
                    behaviour.enabled = true;
                }
            }

            _disabledByMe.Clear();
        }

        private void Retry()
        {
            SceneReloader.Reload(this);
        }

        private void GoToTitle()
        {
            SceneReloader.Load(_titleSceneName, this);
        }
    }
}

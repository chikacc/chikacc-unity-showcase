using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Chikacc.Showcase.Mvp {
    [AddComponentMenu("Chikacc/Showcase/MVP/UGUI Dialogue View")]
    [DisallowMultipleComponent]
    public sealed class UGUIDialogueViewComponent : MonoBehaviour, IDialogueView {
        [SerializeField] TextMeshProUGUI _speakerNameText;
        [SerializeField] TextMeshProUGUI _contentText;
        [SerializeField] Button _nextButton;
        [SerializeField] Button _previousButton;

        public event Action? OnNextClicked;
        public event Action? OnPreviousClicked;

        void Start() {
            if (_nextButton) _nextButton.onClick.AddListener(OnNextButtonClicked);
            if (_previousButton) _previousButton.onClick.AddListener(OnPreviousButtonClicked);
        }

        void OnDestroy() {
            if (_nextButton) _nextButton.onClick.RemoveListener(OnNextButtonClicked);
            if (_previousButton) _previousButton.onClick.RemoveListener(OnPreviousButtonClicked);
        }

        public void UpdateDisplay(string speakerName, string content) {
            _speakerNameText.text = speakerName;
            _contentText.text = content;
        }

        void OnNextButtonClicked() {
            OnNextClicked?.Invoke();
        }

        void OnPreviousButtonClicked() {
            OnPreviousClicked?.Invoke();
        }
    }
}

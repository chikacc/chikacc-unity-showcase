using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chikacc.Showcase.Mvp {
    [AddComponentMenu("Chikacc/Showcase/MVP/UI Toolkit Dialogue View")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UIDocument))]
    public sealed class UIToolkitDialogueViewComponent : MonoBehaviour, IDialogueView {
        [SerializeField] string _speakerNameTextName;
        [SerializeField] string _contentTextName;
        [SerializeField] string _nextButtonName;
        [SerializeField] string _previousButtonName;

        TextElement _speakerNameText;
        TextElement _contentText;
        Button? _nextButton;
        Button? _previousButton;

        public event Action? OnNextClicked;
        public event Action? OnPreviousClicked;

#if UNITY_EDITOR
        void Reset() {
            _speakerNameTextName = "speaker-name";
            _contentTextName = "content";
            _nextButtonName = "next-button";
            _previousButtonName = "previous-button";
        }
#endif

        void OnEnable() {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _speakerNameText = root.Q<TextElement>(_speakerNameTextName);
            _contentText = root.Q<TextElement>(_contentTextName);
            _nextButton = root.Q<Button>(_nextButtonName);
            _previousButton = root.Q<Button>(_previousButtonName);
            if (_nextButton is not null) _nextButton.clicked += OnNextButtonClicked;
            if (_previousButton is not null) _previousButton.clicked += OnPreviousButtonClicked;
        }

        void OnDisable() {
            if (_nextButton is not null) _nextButton.clicked -= OnNextButtonClicked;
            if (_previousButton is not null) _previousButton.clicked -= OnPreviousButtonClicked;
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

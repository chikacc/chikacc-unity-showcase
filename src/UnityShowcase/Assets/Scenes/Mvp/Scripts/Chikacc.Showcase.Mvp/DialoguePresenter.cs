using System;

namespace Chikacc.Showcase.Mvp {
    public sealed class DialoguePresenter : IDisposable {
        readonly IDialogueModel _model;
        readonly IDialogueView _view;

        public DialoguePresenter(IDialogueModel model, IDialogueView view) {
            _model = model;
            _view = view;
        }

        public void Initialize() {
            _model.OnUpdated += OnModelUpdated;
            _view.OnNextClicked += OnNextClicked;
            _view.OnPreviousClicked += OnPreviousClicked;
            UpdateView();
        }

        public void Dispose() {
            _model.OnUpdated -= OnModelUpdated;
            _view.OnNextClicked -= OnNextClicked;
            _view.OnPreviousClicked -= OnPreviousClicked;
        }

        void UpdateView() {
            _view.UpdateDisplay(_model.CurrentSpeakerName, _model.CurrentContent);
        }

        void OnModelUpdated(DialogueModelUpdateType updateType) {
            UpdateView();
        }

        void OnNextClicked() {
            _model.GoToNext();
        }

        void OnPreviousClicked() {
            _model.GoToPrevious();
        }
    }
}

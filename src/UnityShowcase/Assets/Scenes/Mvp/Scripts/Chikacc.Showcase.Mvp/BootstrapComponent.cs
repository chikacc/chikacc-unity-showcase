using UnityEngine;
using Object = UnityEngine.Object;

namespace Chikacc.Showcase.Mvp {
    [AddComponentMenu("Chikacc/Showcase/MVP/Bootstrap")]
    [DisallowMultipleComponent]
    public sealed class BootstrapComponent : MonoBehaviour {
        [SerializeField] Object _model;
        [SerializeField] Object _view;
        DialoguePresenter? _presenter;

        void Start() {
            var model = GetInterface<IDialogueModel>(_model);
            var view = GetInterface<IDialogueView>(_view);
            if (model is null || view is null) {
                Debug.LogError(
                    $"[{nameof(BootstrapComponent)}] Initialization aborted due to missing dependencies on '{name}'.",
                    this);
                return;
            }

            _presenter = new DialoguePresenter(model, view);
            _presenter.Initialize();
        }

        void OnDestroy() {
            if (_presenter is not null) {
                _presenter.Dispose();
                _presenter = null;
            }
        }

        static TInterface? GetInterface<TInterface>(Object source) =>
            source switch {
                TInterface target => target,
                Component component => component.GetComponent<TInterface>(),
                GameObject gameObject => gameObject.GetComponent<TInterface>(),
                _ => default
            };
    }
}

using UnityEngine;
using UnityEngine.UIElements;

namespace Helltaker.Stage
{
    public sealed class StageEditorContext : MonoBehaviour
    {
        [SerializeField]
        private StageData stageData;

        [SerializeField]
        private SpriteRenderer backgroundRenderer;

        public StageData StageData => stageData;

        public SpriteRenderer BackgroundRenderer => backgroundRenderer;

        public void RefreshBackground()
        {
            if(backgroundRenderer == null)
            {
                return;
            }

            backgroundRenderer.sprite = stageData != null ? stageData.BackgroundSprite : null;
        }
    }
}
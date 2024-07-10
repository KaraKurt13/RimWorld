using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class ActionBarComponent : ComponentBase
    {
        public GameObject ActionBar;

        public RectTransform ProgressBar;

        private void Update()
        {
            Refresh();
        }

        public void SetProgess(float progress)
        {
            Debug.Log(progress);
            ProgressBar.localScale = new Vector2(progress, 1);
        }

        protected override void Draw()
        {
        }

        protected override void Refresh()
        {
            SetProgess(Engine.Player.NormalizedActionProgress);
        }

        protected override void Undraw()
        {
        }
    }
}


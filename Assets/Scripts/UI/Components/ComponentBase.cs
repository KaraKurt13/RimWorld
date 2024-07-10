using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public abstract class ComponentBase : MonoBehaviour
    {
        public Engine Engine;

        public void Show()
        {
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
                Undraw();
            }
            Draw();
            Refresh();
            gameObject.SetActive(true);
        }

        public void ShowIf(bool condition)
        {
            if (condition)
                Show();
            else
                Hide();
        }

        public void Hide()
        {
            Undraw();
            gameObject.SetActive(false);
        }

        protected abstract void Draw();

        protected abstract void Refresh();

        protected abstract void Undraw();
    }
}

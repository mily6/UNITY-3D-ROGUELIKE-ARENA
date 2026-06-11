using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoguelikeArena.Upgrades
{
    public sealed class UpgradeSelectionUI : MonoBehaviour
    {
        [SerializeField] private string title = "Choose an upgrade";
        [SerializeField] private string subtitle = "Pick one reward for clearing the room.";

        private IReadOnlyList<UpgradeData> options;
        private Action<UpgradeData> selected;
        private bool isVisible;

        public void Show(IReadOnlyList<UpgradeData> upgradeOptions, Action<UpgradeData> onSelected)
        {
            options = upgradeOptions;
            selected = onSelected;
            isVisible = true;
        }

        public void Hide()
        {
            isVisible = false;
            options = null;
            selected = null;
        }

        private void OnGUI()
        {
            if (!isVisible || options == null)
            {
                return;
            }

            DrawOverlay();
            DrawSelectionWindow();
        }

        private static void DrawOverlay()
        {
            var previousColor = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.72f);
            GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), GUIContent.none);
            GUI.color = previousColor;
        }

        private void DrawSelectionWindow()
        {
            var width = Mathf.Min(760f, Screen.width - 40f);
            var height = Mathf.Min(430f, Screen.height - 40f);
            var rect = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);

            var titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 26,
                fontStyle = FontStyle.Bold
            };

            var subtitleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 15,
                wordWrap = true
            };

            var buttonStyle = new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
                wordWrap = true
            };

            GUILayout.BeginArea(rect, GUI.skin.window);
            GUILayout.Space(12f);
            GUILayout.Label(title, titleStyle);
            GUILayout.Label(subtitle, subtitleStyle);
            GUILayout.Space(16f);

            for (var i = 0; i < options.Count; i++)
            {
                var option = options[i];
                if (option == null)
                {
                    continue;
                }

                var buttonText = $"{option.DisplayName}\n{option.Description}";
                if (GUILayout.Button(buttonText, buttonStyle, GUILayout.Height(82f)))
                {
                    selected?.Invoke(option);
                    GUILayout.EndArea();
                    return;
                }

                GUILayout.Space(8f);
            }

            GUILayout.EndArea();
        }
    }
}

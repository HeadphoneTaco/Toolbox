#nullable enable
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>
    /// Window that forces assets to be resaved in the current format. Choosing the paths lives in
    /// <see cref="ResaveCollector"/> and the saving in <see cref="ResaveRunner"/>; this window only starts a job.
    /// </summary>
    public class ResaveWindow : EditorWindow
    {
        private RadioButtonGroup? _action;
        private HelpBox? _info;
        private Button? _resave;

        [MenuItem("Tools/Toolbox/Resave Assets...")]
        private static void Open()
        {
            ResaveWindow window = GetWindow<ResaveWindow>();
            window.titleContent = new GUIContent("Asset Resaver");
            window.minSize = new Vector2(200, 200);
            window.Show();
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingLeft = 6;
            root.style.paddingRight = 6;
            root.style.paddingTop = 6;
            root.style.paddingBottom = 6;

            _action = new RadioButtonGroup(null, new List<string> { "Resave All", "Resave Selection" }) { value = 1 };
            _action.RegisterValueChangedCallback(_ => Refresh());
            root.Add(_action);

            _info = new HelpBox("", HelpBoxMessageType.Info);
            root.Add(_info);

            _resave = new Button(StartResave) { text = "Resave" };
            _resave.style.marginTop = 6;
            root.Add(_resave);
            Refresh();
        }

        private void OnSelectionChange()
        {
            Refresh();
        }

        private bool ResaveAll => _action != null && _action.value == 0;

        private void Refresh()
        {
            if (_info == null || _resave == null)
            {
                return;
            }

            bool hasSelection = Selection.objects.Length > 0;
            if (ResaveAll)
            {
                _info.messageType = HelpBoxMessageType.Warning;
                _info.text = "Resaving everything will take a looooong time";
            }
            else if (hasSelection)
            {
                _info.messageType = HelpBoxMessageType.Info;
                _info.text = Selection.objects.Length + " objects selected";
            }
            else
            {
                _info.messageType = HelpBoxMessageType.Warning;
                _info.text = "Nothing Selected";
            }

            _resave.SetEnabled(ResaveAll || hasSelection);
        }

        private void StartResave()
        {
            ResaveOptions options = ResaveSettings.instance.ToOptions();
            List<string> paths;
            if (ResaveAll)
            {
                if (!EditorUtility.DisplayDialog("Asset Resaver",
                        "Do you want to attempt to resave EVERY asset in the project?  It will take a long time.", "Ok",
                        "Nononononono, get me out of here"))
                {
                    return;
                }

                paths = ResaveCollector.CollectAll(options);
            }
            else
            {
                paths = ResaveCollector.CollectSelection(Selection.objects.Select(AssetDatabase.GetAssetPath), options);
            }

            if (ResaveJob.Start(paths, options) == null)
            {
                Debug.LogWarning("Asset Resaver: a resave is already running.");
            }
        }
    }
}

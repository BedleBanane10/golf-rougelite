using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Golf
{
    internal sealed class CourseHud
    {
        private readonly Canvas canvas;
        private readonly RectTransform panel;
        private readonly Text title, count, angleValue, powerValue, actionText, brakeText;
        private readonly GameObject choiceControls, shotControls;
        private readonly Button brake;
        private readonly Slider angle, power;
        private readonly Button action, left, right;
        private readonly Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        private readonly Color paper = new Color32(246, 242, 219, 255);
        private readonly Color ink = new Color32(32, 62, 53, 255);
        private readonly Color accent = new Color32(234, 174, 93, 255);
        private Rect safe;
        private Vector2Int resolution;
        private Phase? previousState;
        private int previousRemaining = -1, previousAngle = int.MinValue, previousPower = -1;
        public Rect Viewport { get; private set; }

        public CourseHud(Transform parent, Round round, Action confirm, Action<float> orbit)
        {
            canvas = new GameObject("Bedienung", typeof(RectTransform), typeof(Canvas),
                typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.transform.SetParent(parent, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var events = new GameObject("Eingabe", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.transform.SetParent(parent, false);
            events.GetComponent<EventSystem>().sendNavigationEvents = false;

            panel = Image("Schlagpult", canvas.transform, paper).rectTransform;
            Label("BAHN  01", panel, 15, true, 18, 22);
            count = Label("", panel, 16, false, 18, 22, true);
            title = Label("", panel, 36, true, 45, 50);
            choiceControls = MakeGroup("Build-Auswahl");
            ChoiceButton("Abprall-Ball", "Mehr Tempo an der Bande", 112, StartBuild.BounceBall, round);
            ChoiceButton("Bremshandschuh", "Einmal pro Bahn bremsen", 219, StartBuild.BrakeGlove, round);
            Label("1 / 2 oder Steuerkreuz ← / →", choiceControls.transform, 16, false, 334, 32);

            shotControls = MakeGroup("Schlagsteuerung");
            Label("Richtung", shotControls.transform, 19, true, 108, 26);
            angleValue = Label("", shotControls.transform, 19, false, 108, 26, true);
            angle = MakeSlider("Richtung", 133, -180, 180, n => round.Aim(n, round.Power));
            Label("Schlagkraft", shotControls.transform, 19, true, 190, 26);
            powerValue = Label("", shotControls.transform, 19, false, 190, 26, true);
            power = MakeSlider("Schlagkraft", 215, 0, 100, n => round.Aim(round.Angle, n / 100.0));

            Label("Kamera", shotControls.transform, 18, false, 265, 42);
            left = SmallButton("Links", -114, () => orbit(-15));
            right = SmallButton("Rechts", -54, () => orbit(15));
            action = MakeButton("Bestätigen", ink, confirm);
            TopRow((RectTransform)action.transform, 366, 48);
            actionText = ButtonText(action, "Schlagen", 23, paper);
            brake = MakeButton("Bremse", accent, () => round.TryBrake());
            TopRow((RectTransform)brake.transform, 313, 46);
            brakeText = ButtonText(brake, "", 19, ink);
            Layout();
            Refresh(round);
        }

        public void Layout()
        {
            Rect area = Screen.safeArea;
            if (area.width < 1 || area.height < 1) area = new Rect(0, 0, Screen.width, Screen.height);
            var size = new Vector2Int(Screen.width, Screen.height);
            if (safe == area && size == resolution) return;
            safe = area;
            resolution = size;
            bool wide = area.width >= area.height;
            float scale = wide ? Mathf.Min(area.height / 430, area.width / 790)
                               : Mathf.Min(area.width / 370, area.height / 900);
            canvas.scaleFactor = Mathf.Max(.01f, scale);
            float panelWidth = wide ? Mathf.Clamp(area.width / scale * .34f, 294, 390) : area.width / scale;
            float panelHeight = wide ? area.height / scale : 418;
            panel.anchorMin = panel.anchorMax = panel.pivot = Vector2.zero;
            panel.sizeDelta = new Vector2(panelWidth, panelHeight);
            float x = area.xMax - panelWidth * scale;
            panel.anchoredPosition = new Vector2(x, area.yMin) / scale;
            Viewport = wide ? Rect.MinMaxRect(area.xMin, area.yMin, x, area.yMax)
                : Rect.MinMaxRect(area.xMin, area.yMin + panelHeight * scale, area.xMax, area.yMax);
        }

        public void Refresh(Round r)
        {
            bool choosing = r.State == Phase.ChoosingBuild;
            choiceControls.SetActive(choosing);
            shotControls.SetActive(!choosing);
            bool glove = r.Build == StartBuild.BrakeGlove;
            brake.gameObject.SetActive(glove);
            if (glove)
            {
                brake.interactable = r.BrakeReady && r.State == Phase.Rolling;
                brakeText.text = r.BrakeReady ? "Bremsen · bereit" : "Bremse · verbraucht";
            }
            bool aiming = r.State == Phase.Aiming;
            int degrees = Mathf.RoundToInt((float)r.Angle);
            int percent = r.Power > 0 ? Mathf.Max(1, Mathf.RoundToInt((float)r.Power * 100)) : 0;
            if (previousRemaining != r.Remaining)
            {
                count.text = r.Remaining == 1 ? "1 Schlag übrig" : r.Remaining + " Schläge übrig";
                previousRemaining = r.Remaining;
            }
            if (previousState != r.State)
            {
                title.text = r.State switch
                {
                    Phase.ChoosingBuild => "Build wählen",
                    Phase.Aiming => r.Strokes == 0 ? "Am Abschlag" : "Am Ball",
                    Phase.Rolling => "Ball rollt",
                    Phase.Holed => "Eingelocht!",
                    _ => "Vorrat leer"
                };
                actionText.text = r.Finished ? "Neu starten" : "Schlagen";
                angle.interactable = power.interactable = left.interactable = right.interactable = aiming;
                previousState = r.State;
            }
            action.interactable = r.Finished || (aiming && r.Power > 0);
            if (previousAngle != degrees)
            {
                angleValue.text = degrees + "°";
                angle.SetValueWithoutNotify(degrees);
                previousAngle = degrees;
            }
            if (previousPower != percent)
            {
                powerValue.text = percent + " %";
                power.SetValueWithoutNotify(percent);
                previousPower = percent;
            }
        }

        private GameObject MakeGroup(string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(panel, false);
            Span(rect, Vector2.zero, Vector2.one, 0, 0);
            return rect.gameObject;
        }

        private void ChoiceButton(string name, string description, float y, StartBuild build, Round round)
        {
            var button = MakeButton(name, accent, () => round.ChooseBuild(build), choiceControls.transform);
            TopRow((RectTransform)button.transform, y, 54);
            ButtonText(button, name, 23, ink);
            Label(description, choiceControls.transform, 18, false, y + 57, 30);
        }

        private Slider MakeSlider(string name, float y, int min, int max, Action<float> changed)
        {
            var hit = Image(name, shotControls.transform, new Color(0, 0, 0, 0));
            TopRow(hit.rectTransform, y, 50);
            var slider = hit.gameObject.AddComponent<Slider>();
            var track = Image("Spur", hit.transform, new Color32(174, 190, 163, 255));
            Span(track.rectTransform, new Vector2(0, .45f), new Vector2(1, .55f), 12, -12);
            var area = new GameObject("Griffbereich", typeof(RectTransform)).GetComponent<RectTransform>();
            area.SetParent(hit.transform, false);
            Span(area, Vector2.zero, Vector2.one, 12, -12);
            var handle = Image("Griff", area, ink);
            handle.rectTransform.anchorMin = handle.rectTransform.anchorMax = new Vector2(0, .5f);
            handle.rectTransform.sizeDelta = new Vector2(23, -18);
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.minValue = min;
            slider.maxValue = max;
            slider.wholeNumbers = true;
            slider.onValueChanged.AddListener(v => changed(v));
            return slider;
        }

        private Button SmallButton(string name, float offset, Action click)
        {
            var b = MakeButton(name, accent, click);
            var rect = (RectTransform)b.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
            rect.sizeDelta = new Vector2(54, 46);
            rect.anchoredPosition = new Vector2(offset + 32, -263);
            ButtonText(b, name, 15, ink);
            return b;
        }

        private Button MakeButton(string name, Color color, Action click, Transform parent = null)
        {
            var img = Image(name, parent ?? shotControls.transform, color);
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.onClick.AddListener(() => click());
            return b;
        }

        private Text ButtonText(Button b, string value, int size, Color color)
        {
            var t = MakeText(b.transform, value, size, true);
            Span(t.rectTransform, Vector2.zero, Vector2.one, 0, 0);
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            return t;
        }

        private Text Label(string value, Transform parent, int size, bool bold, float y, float height, bool right = false)
        {
            var t = MakeText(parent, value, size, bold);
            TopRow(t.rectTransform, y, height);
            t.alignment = right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
            return t;
        }

        private Text MakeText(Transform parent, string value, int size, bool bold)
        {
            var t = new GameObject("Text", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(parent, false);
            t.font = font;
            t.fontSize = size;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.color = ink;
            t.text = value;
            t.raycastTarget = false;
            return t;
        }

        private static Image Image(string name, Transform parent, Color color)
        {
            var img = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            img.transform.SetParent(parent, false);
            img.color = color;
            return img;
        }

        private static void TopRow(RectTransform rect, float y, float height)
        {
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(22, -y - height);
            rect.offsetMax = new Vector2(-22, -y);
        }

        private static void Span(RectTransform rect, Vector2 min, Vector2 max, float left, float right)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = new Vector2(left, 0);
            rect.offsetMax = new Vector2(right, 0);
        }
    }
}

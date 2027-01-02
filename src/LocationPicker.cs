using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppScheduleOne;
using Il2CppScheduleOne.DevUtilities;
using Il2CppScheduleOne.Economy;
using Il2CppScheduleOne.Map;
using Il2CppScheduleOne.UI.Phone;
using Il2CppScheduleOne.UI.Phone.Messages;
using Il2CppTMPro;
using S1API.UI;
using UnityEngine;
using UnityEngine.UI;
using DeliveryLocation = S1API.Map.DeliveryLocation;

namespace ChooseDealLocationsContinued
{
    /// <summary>The location list shown over the conversation in the phone's Messages app.</summary>
    internal static class LocationPicker
    {
        private static readonly Color Accent = new(0.27f, 0.5f, 0.69f); // the blue of the game's time selector
        private static readonly Color Ink = new(0.2f, 0.22f, 0.25f);
        private static readonly Color Muted = new(0.5f, 0.53f, 0.57f);
        private static readonly Color RowColor = new(0.92f, 0.94f, 0.96f);
        private static readonly Color RowHover = new(0.76f, 0.87f, 0.95f);
        private static readonly Color Amber = new(0.89f, 0.6f, 0.2f);

        private static GameObject? _root;
        private static RectTransform? _list;
        private static ScrollRect? _scroll;
        private static UIScreen? _screen; // the game's controller navigation
        private static UIContentPanel? _panel;
        private static UISelectable? _customersPickButton;
        private static TextMeshProUGUI? _title;
        private static TextMeshProUGUI? _subtitle;
        private static TextMeshProUGUI? _customersPickLabel;
        private static TextMeshProUGUI? _customersPick;
        private static Sprite? _rounded;
        private static Customer? _customer;

        // The rows are kept between openings, because building them all takes a few frames.
        private static readonly List<Row> _rows = new();
        private static string? _rowsBuiltFor;

        private sealed class Row
        {
            internal DeliveryLocation Location = null!;
            internal TextMeshProUGUI Name = null!;
            internal GameObject? Tag;
            internal TextMeshProUGUI? TagText;
            internal int Deals;
        }

        // Unity's null check also covers a phone destroyed by a scene change.
        private static bool IsOpen => _root != null && _root.activeSelf;

        internal static void Open(Customer customer)
        {
            try
            {
                if (_root == null)
                    Build();

                // Shown before it is filled: text created while hidden loses its size settings once it appears.
                _root!.transform.SetAsLastSibling();
                _root.SetActive(true);

                _customer = customer;
                string? language = Mod.Language; // read each time: it can change while playing
                var text = Strings.For(language);
                _title!.text = text.Title;
                _subtitle!.text = string.Format(text.ChooseFor, customer.NPC.FirstName);
                _customersPickLabel!.text = text.CustomersPick;
                _customersPick!.text = DeliveryLocation.GetByGuid(customer.OfferedContractInfo.DeliveryLocationGUID)?.Name
                    ?? text.LetCustomerChoose;
                string wanted = Layout(language);
                if (_rowsBuiltFor != wanted)
                {
                    BuildRows(text);
                    _rowsBuiltFor = wanted;
                }
                foreach (var row in _rows)
                    ShowDeals(row, text);
                _scroll!.verticalNormalizedPosition = 1f;

                // Controllers start on the customer's pick. A panel opened for the first time reads _lastSelected, later the current one.
                _panel!._lastSelected = _customersPickButton;
                _panel.SelectSelectable(_customersPickButton, false);
                Singleton<UIScreenManager>.Instance.AddScreen(_screen);
            }
            catch
            {
                // Never leave a half-built list on the phone.
                if (_root != null)
                    UnityEngine.Object.Destroy(_root);
                _root = null;
                throw;
            }
        }

        internal static void Close()
        {
            _customer = null;
            if (_root == null)
                return;
            Singleton<UIScreenManager>.Instance.RemoveScreen(_screen);
            _root.SetActive(false);
        }

        /// <summary>Closes the list once the phone, the conversation or the offer it belongs to is gone.</summary>
        internal static void CloseIfStale()
        {
            if (!IsOpen)
                return;
            if (_customer == null || _customer.OfferedContractInfo == null
                || !PlayerSingleton<Phone>.Instance.IsOpen
                || PlayerSingleton<MessagesApp>.Instance.currentConversation?.Pointer != _customer.NPC.MSGConversation?.Pointer)
                Close();
        }

        private static void Pick(DeliveryLocation? location)
        {
            var customer = _customer;
            Close();
            if (customer != null)
                Deal.Continue(customer, location);
        }

        private static void Build()
        {
            var parent = PlayerSingleton<MessagesApp>.Instance.DealWindowSelector.transform.parent;
            var root = UIFactory.Panel("ChooseDealLocations", parent, new Color(0f, 0f, 0f, 0.6f), fullAnchor: true);
            _root = root;
            _screen = root.AddComponent<UIScreen>();
            _panel = root.AddComponent<UIContentPanel>();
            _screen.AddPanel(_panel);

            _rounded = CreateRoundedSprite();
            _rowsBuiltFor = null;

            var card = AddBox("Card", root.transform, Color.white);
            Place(card, 0.05f, 0.95f, 0.06f, 0.94f);

            _title = AddText(card.transform, "", 36f, Ink, TextAlignmentOptions.Center);
            Place(_title, 0.14f, 0.86f, 0.93f, 0.985f);
            _subtitle = AddText(card.transform, "", 23f, Muted, TextAlignmentOptions.Center);
            Place(_subtitle, 0.05f, 0.95f, 0.89f, 0.93f);

            var cancel = AddButton("Cancel", card.transform, Color.white, RowColor, Close);
            Place(cancel, 0.88f, 0.98f, 0.93f, 0.985f);
            Place(AddText(cancel.transform, "X", 30f, Muted, TextAlignmentOptions.Center), 0f, 1f, 0f, 1f);

            var pick = AddButton("CustomersPick", card.transform, Accent, new Color(0.35f, 0.6f, 0.79f), () => Pick(null));
            Place(pick, 0.04f, 0.96f, 0.785f, 0.88f);
            _customersPickButton = pick.GetComponent<UISelectable>();
            _customersPickLabel = AddText(pick.transform, "", 21f, new Color(1f, 1f, 1f, 0.8f), TextAlignmentOptions.Center);
            Place(_customersPickLabel, 0.04f, 0.96f, 0.56f, 0.92f);
            _customersPick = AddText(pick.transform, "", 29f, Color.white, TextAlignmentOptions.Center);
            _customersPick.enableWordWrapping = true;
            _customersPick.fontSizeMin = 13f; // the longest translated names still fit, on two lines
            Place(_customersPick, 0.04f, 0.96f, 0.1f, 0.58f);

            _list = UIFactory.ScrollableVerticalList("Locations", card.transform, out _scroll);
            _list.sizeDelta = Vector2.zero; // Unity's default leaves the list 100 units wider than the card
            _panel.scrollRect = _scroll; // follows the row a controller is on
            _scroll.scrollSensitivity = 40f;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            Place(_scroll, 0.023f, 0.95f, 0.02f, 0.775f);
            AddScrollbar(card.transform);

            // One above the time selector's priority, so right-click/Escape closes this list first.
            GameInput.RegisterExitListener((Action<ExitAction>)OnExit, 5);
        }

        private static void OnExit(ExitAction action)
        {
            if (action.Used || !IsOpen)
                return;
            action.Used = true;
            Close();
        }

        /// <summary>Everything that decides which rows there are, and their order and names.</summary>
        private static string Layout(string? language)
        {
            string layout = $"{language} {Mod.HideLockedRegions.Value} {DeliveryLocation.GetAll().Length}";
            foreach (var region in Singleton<Map>.Instance.Regions)
                layout += region.IsUnlocked ? " 1" : " 0";
            return layout;
        }

        private static void BuildRows(Strings text)
        {
            UIFactory.ClearChildren(_list!);
            _rows.Clear();

            // Some locations belong to two regions: list them once, under an unlocked region if there is one.
            var regionOf = new Dictionary<string, MapRegionData>();
            foreach (var region in Singleton<Map>.Instance.Regions.OrderBy(r => !r.IsUnlocked))
                foreach (var location in region.RegionDeliveryLocations)
                    if (location != null)
                        regionOf.TryAdd(location.GUID.ToString(), region);

            var groups = DeliveryLocation.GetAll()
                .Where(l => l.ToS1() != null)
                .GroupBy(l => regionOf.TryGetValue(l.GUID, out var region) ? region : null)
                .Where(g => g.Key == null || g.Key.IsUnlocked || !Mod.HideLockedRegions.Value)
                .OrderBy(g => g.Key == null ? int.MaxValue : (int)g.Key.Region)
                .ToList();
            if (groups.Count == 0)
                throw new InvalidOperationException("no delivery locations found");

            foreach (var group in groups)
            {
                var header = AddText(_list!, group.Key?.Name ?? text.OtherRegion, 24f, Accent, TextAlignmentOptions.BottomLeft);
                header.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
                SetHeight(header.gameObject, 46f);

                foreach (var location in group)
                {
                    var button = AddButton(location.Name, _list!, RowColor, RowHover, () => Pick(location));
                    SetHeight(button, 66f);
                    var name = AddText(button.transform, location.Name, 26f, Ink, TextAlignmentOptions.Left);
                    name.enableWordWrapping = true; // some translated names need two lines
                    Place(name, 0.04f, 0.96f, 0.06f, 0.94f);
                    _rows.Add(new Row { Location = location, Name = name });
                }
            }
        }

        private static void ShowDeals(Row row, Strings text)
        {
            int deals = CountDeals(row.Location.ToS1()!);
            if (deals == row.Deals)
                return;
            row.Deals = deals;

            if (row.Tag == null)
            {
                row.Tag = AddBox("Deals", row.Name.transform.parent, Amber);
                Place(row.Tag, 0.77f, 0.97f, 0.2f, 0.8f);
                row.TagText = AddText(row.Tag.transform, "", 21f, Color.white, TextAlignmentOptions.Center);
                Place(row.TagText, 0.05f, 0.95f, 0f, 1f);
            }
            row.Tag.SetActive(deals > 0);
            row.TagText!.text = deals == 1 ? text.OneDeal : string.Format(text.Deals, deals);
            Place(row.Name, 0.04f, deals == 0 ? 0.96f : 0.75f, 0.06f, 0.94f);
        }

        /// <summary>The player's own deals at a spot. The game's list also holds the ones hired dealers handle.</summary>
        private static int CountDeals(Il2CppScheduleOne.Economy.DeliveryLocation location)
        {
            int count = 0;
            foreach (var contract in location.ScheduledContracts)
                if (contract != null && contract.Dealer == null)
                    count++;
            return count;
        }

        private static GameObject AddBox(string name, Transform parent, Color color)
        {
            var box = UIFactory.Panel(name, parent, color);
            var image = box.GetComponent<Image>();
            image.sprite = _rounded;
            image.type = Image.Type.Sliced;
            return box;
        }

        private static GameObject AddButton(string name, Transform parent, Color color, Color hover, Action onClick)
        {
            // The button tints a white box, so hovering can lighten as well as darken.
            var box = AddBox(name, parent, Color.white);
            var button = box.AddComponent<Button>();
            button.targetGraphic = box.GetComponent<Image>();
            var colors = button.colors;
            colors.normalColor = color;
            colors.selectedColor = hover; // where a controller is
            colors.highlightedColor = hover;
            colors.pressedColor = hover * 0.9f;
            button.colors = colors;
            button.onClick.AddListener((UnityEngine.Events.UnityAction)onClick);

            var selectable = box.AddComponent<UISelectable>();
            // The game fills this in its own prefabs and crashes on a direction press when it is missing.
            selectable.navigationOverride = new NavigationOverride<UISelectable>
            {
                Up = new(), Down = new(), Left = new(), Right = new()
            };
            _panel!.AddSelectable(selectable);
            return box;
        }

        private static TextMeshProUGUI AddText(Transform parent, string content, float size, Color color, TextAlignmentOptions alignment)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.font = PlayerSingleton<MessagesApp>.Instance.DealWindowSelector.CurrentTimeLabel.font;
            text.text = content;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.enableAutoSizing = true; // long or translated names shrink a little before they are cut off
            text.fontSizeMax = size;
            text.fontSizeMin = size * 0.65f;
            return text;
        }

        private static void AddScrollbar(Transform parent)
        {
            var track = AddBox("Scrollbar", parent, RowColor);
            Place(track, 0.96f, 0.975f, 0.03f, 0.765f);
            var handle = AddBox("Handle", track.transform, Muted);
            Place(handle, 0f, 1f, 0f, 1f);

            var bar = track.AddComponent<Scrollbar>();
            bar.handleRect = handle.GetComponent<RectTransform>();
            bar.targetGraphic = handle.GetComponent<Image>();
            bar.direction = Scrollbar.Direction.BottomToTop;
            _scroll!.verticalScrollbar = bar;
        }

        private static Sprite CreateRoundedSprite()
        {
            const int size = 32;
            const float radius = 12f;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++)
                {
                    float dx = Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius), 0f);
                    float dy = Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius), 0f);
                    float alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * radius);
        }

        private static void SetHeight(GameObject go, float height)
        {
            var layout = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            layout.minHeight = height;
            layout.preferredHeight = height;
        }

        private static void Place(Component component, float left, float right, float bottom, float top) =>
            Place(component.gameObject, left, right, bottom, top);

        private static void Place(GameObject go, float left, float right, float bottom, float top)
        {
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(left, bottom);
            rect.anchorMax = new Vector2(right, top);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppScheduleOne;
using Il2CppScheduleOne.DevUtilities;
using Il2CppScheduleOne.Economy;
using Il2CppScheduleOne.Map;
using Il2CppScheduleOne.UI.Phone;
using Il2CppScheduleOne.UI.Phone.Messages;
using S1API.UI;
using UnityEngine;
using UnityEngine.UI;
using DeliveryLocation = S1API.Map.DeliveryLocation;

namespace ChooseDealLocationsContinued
{
    /// <summary>The location list shown over the conversation in the phone's Messages app.</summary>
    internal static class LocationPicker
    {
        // The original mod's button colour.
        private static readonly Color Blue = new(74 / 255f, 175 / 255f, 224 / 255f);
        private static readonly Color Grey = new(0.55f, 0.55f, 0.55f);
        private static readonly Color Dark = new(0.15f, 0.15f, 0.15f);

        private static GameObject? _root;
        private static RectTransform? _list;
        private static ScrollRect? _scroll;
        private static Customer? _customer;

        // Unity's null check also covers a phone destroyed by a scene change.
        private static bool IsOpen => _root != null && _root.activeSelf;

        internal static void Open(Customer customer)
        {
            if (_root == null)
                Build();

            _customer = customer;
            Fill();
            _root!.transform.SetAsLastSibling();
            _root.SetActive(true);
            _scroll!.verticalNormalizedPosition = 1f;
        }

        internal static void Close()
        {
            _customer = null;
            if (_root != null)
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
            root.SetActive(false);

            var card = UIFactory.Panel("Card", root.transform, Color.white);
            Place(card, 0.06f, 0.94f, 0.08f, 0.92f);

            var title = UIFactory.Text("Title", "Where do you want to meet?", card.transform, 32, TextAnchor.MiddleCenter, FontStyle.Bold);
            title.color = Dark;
            Place(title.gameObject, 0.04f, 0.96f, 0.91f, 0.99f);

            Place(AddButton(card.transform, "Let the customer choose", Dark, () => Pick(null)), 0.04f, 0.96f, 0.84f, 0.905f);
            Place(AddButton(card.transform, "Cancel", Grey, Close), 0.04f, 0.96f, 0.02f, 0.08f);

            _list = UIFactory.ScrollableVerticalList("Locations", card.transform, out _scroll);
            _list.sizeDelta = Vector2.zero; // Unity's default leaves the list 100 units wider than the card
            _scroll.scrollSensitivity = 40f;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            Place(_scroll.gameObject, 0.02f, 0.98f, 0.09f, 0.83f);

            // One above the time selector's priority, so right-click/Escape closes this list first.
            GameInput.RegisterExitListener((Action<ExitAction>)OnExit, 5);
            _root = root;
        }

        private static void OnExit(ExitAction action)
        {
            if (action.Used || !IsOpen)
                return;
            action.Used = true;
            Close();
        }

        private static void Fill()
        {
            UIFactory.ClearChildren(_list!);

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
                var header = UIFactory.Text("Region", group.Key?.Name ?? "Other", _list!, 26, TextAnchor.LowerLeft, FontStyle.Bold);
                header.color = Dark;
                SetHeight(header.gameObject, 44f);

                foreach (var location in group)
                {
                    int deals = location.ToS1()!.ScheduledContracts.Count;
                    string label = deals == 0 ? location.Name : $"{location.Name}  ({deals} deal{(deals == 1 ? "" : "s")})";
                    SetHeight(AddButton(_list!, label, deals == 0 ? Blue : Grey, () => Pick(location)), 64f);
                }
            }
        }

        private static GameObject AddButton(Transform parent, string label, Color color, Action onClick)
        {
            var (go, button, text) = UIFactory.ButtonWithLabel("Button", label, parent, color, 0f, 0f);
            text.fontSize = 24;
            text.color = Color.white;
            button.onClick.AddListener((UnityEngine.Events.UnityAction)onClick);
            return go;
        }

        private static void SetHeight(GameObject go, float height)
        {
            var layout = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            layout.minHeight = height;
            layout.preferredHeight = height;
        }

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

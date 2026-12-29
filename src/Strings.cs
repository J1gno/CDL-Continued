namespace ChooseDealLocationsContinued
{
    /// <summary>The mod's own text in the game's languages. Spot, region and customer names come from the game.</summary>
    internal sealed record Strings(
        string Title, string ChooseFor, string CustomersPick, string LetCustomerChoose,
        string OneDeal, string Deals, string OtherRegion,
        string Enabled, string EnabledHint, string HideLocked, string HideLockedHint)
    {
        private static readonly Strings English = new(
            "Where to meet?", "Choose a spot for {0}", "Customer's pick", "Let the customer choose",
            "1 deal", "{0} deals", "Other",
            "Choose deal locations", "Ask where to meet when you accept a deal. Off: the customer decides, as in the normal game.",
            "Hide locked regions", "Only list locations in regions you have unlocked.");

        /// <summary>Text for a game language code such as "de" or "pt-BR". Unknown languages get English.</summary>
        internal static Strings For(string? code) => code switch
        {
            "de" => new(
                "Wo trefft ihr euch?", "Wähle einen Ort für {0}", "Wunsch des Kunden", "Kunden entscheiden lassen",
                "1 Deal", "{0} Deals", "Sonstiges",
                "Deal-Orte auswählen", "Beim Annehmen eines Deals nach dem Treffpunkt fragen. Aus: Der Kunde entscheidet, wie im normalen Spiel.",
                "Gesperrte Gebiete ausblenden", "Nur Orte in freigeschalteten Gebieten anzeigen."),
            "es" => new(
                "¿Dónde quedáis?", "Elige un lugar para {0}", "Elección del cliente", "Que elija el cliente",
                "1 trato", "{0} tratos", "Otros",
                "Elegir lugar de los tratos", "Preguntar dónde quedar al aceptar un trato. Desactivado: decide el cliente, como en el juego normal.",
                "Ocultar zonas bloqueadas", "Mostrar solo lugares de las zonas que has desbloqueado."),
            "fr" => new(
                "Où se retrouver ?", "Choisis un lieu pour {0}", "Choix du client", "Laisser le client choisir",
                "1 deal", "{0} deals", "Autre",
                "Choisir le lieu des deals", "Demander où se retrouver quand tu acceptes un deal. Désactivé : le client décide, comme dans le jeu normal.",
                "Masquer les zones verrouillées", "N'afficher que les lieux des zones que tu as débloquées."),
            "it" => new(
                "Dove incontrarsi?", "Scegli un luogo per {0}", "Scelta del cliente", "Lascia scegliere al cliente",
                "1 affare", "{0} affari", "Altro",
                "Scegli il luogo degli affari", "Chiedi dove incontrarsi quando accetti un affare. Disattivato: decide il cliente, come nel gioco normale.",
                "Nascondi zone bloccate", "Mostra solo i luoghi nelle zone che hai sbloccato."),
            "pt-BR" => new(
                "Onde se encontrar?", "Escolha um local para {0}", "Escolha do cliente", "Deixar o cliente escolher",
                "1 negócio", "{0} negócios", "Outros",
                "Escolher local dos negócios", "Perguntar onde se encontrar ao aceitar um negócio. Desativado: o cliente decide, como no jogo normal.",
                "Ocultar regiões bloqueadas", "Mostrar apenas locais nas regiões que você desbloqueou."),
            "ja" => new(
                "どこで会う？", "{0}と会う場所を選択", "客の希望", "客に任せる",
                "取引1件", "取引{0}件", "その他",
                "取引場所を選ぶ", "取引を受けるときに会う場所を選びます。オフ：通常のゲームと同じく客が決めます。",
                "未解放の地域を隠す", "解放済みの地域の場所だけを表示します。"),
            "zh-Hans" => new(
                "在哪里见面？", "为{0}选择地点", "顾客的选择", "让顾客决定",
                "1笔交易", "{0}笔交易", "其他",
                "选择交易地点", "接受交易时询问见面地点。关闭：由顾客决定，与原版游戏相同。",
                "隐藏未解锁区域", "只显示已解锁区域内的地点。"),
            _ => English,
        };
    }
}

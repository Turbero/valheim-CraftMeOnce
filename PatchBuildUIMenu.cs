using System.Collections.Generic;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CraftMeOnce
{
    [HarmonyPatch(typeof(BuildUiPieceButton), "Setup")]
    public class BuildUiPieceButtonPatch
    {
        private static GameObject hammerHintButtonGo;
        public static Button hammerHintButton;
        private static TextMeshProUGUI hammerButtonText;

        public static void Postfix(BuildUiPieceButton __instance, Piece pieceInfo, BuildUi buildUi)
        {
            Logger.Log("BuildUiPieceButtonPatch - Postfix");
            if (hammerHintButtonGo == null || hammerHintButton == null || hammerButtonText == null)
            {
                createHammerHintButton();
            }
            updateHammerHintButton();

            string pieceName = pieceInfo.name.Replace("(Clone)", "");
            Logger.Log("Piece name: " + pieceName);
            Logger.Log("Piece m_name: " + pieceInfo.m_name);
            if (pieceName.Equals("piece_repair")) return;

            GameObject buildPieceSelectButtonClone = __instance.gameObject;
            GameObject hintMarkInBuildPiece = buildPieceSelectButtonClone.transform.Find("Hint Mark")?.gameObject;
            if (hintMarkInBuildPiece == null)
            {
                hintMarkInBuildPiece = new GameObject("Hint Mark", typeof(RectTransform), typeof(TextMeshProUGUI));
                hintMarkInBuildPiece.transform.SetParent(buildPieceSelectButtonClone.transform, false);
                hintMarkInBuildPiece.transform.SetAsLastSibling();
                hintMarkInBuildPiece.GetComponent<RectTransform>().anchoredPosition = new Vector2(-20, -20);
                hintMarkInBuildPiece.GetComponent<RectTransform>().sizeDelta = new Vector2(50, 50);
                TextMeshProUGUI enrichedText = hintMarkInBuildPiece.GetComponent<TextMeshProUGUI>();
                enrichedText.font = GameManager.getFontAsset("Valheim-AveriaSerifLibre");
                enrichedText.fontStyle = FontStyles.Normal;
                enrichedText.fontSize = 16;
                enrichedText.fontSizeMax = 16;
                enrichedText.fontSizeMin = 1;
                enrichedText.alignment = TextAlignmentOptions.Center;
                Logger.Log("hintMarkInBuildPiece created for " + pieceName);
            }

            if (ConfigurationFile.modEnabled.Value == ConfigurationFile.Toggle.Off || 
                ConfigurationFile.hammerHintMode.Value == ConfigurationFile.HintMode.Off || 
                ConfigurationFile.hammerPieceNamesExcluded.Value.Contains(pieceName) || //Pieces not applicable
                hideHintWithActiveList(buildUi)) { //build uis not applicable
                hintMarkInBuildPiece.GetComponent<TextMeshProUGUI>().text = "";
                return;
            }

            var hint = hintMarkInBuildPiece.GetComponent<TextMeshProUGUI>();
            if (GameManager.HasPieceEverBeenCrafted(pieceInfo.m_name))
            {
                hint.text = "";
                return;
            }

            string color = DiscoverBuildPiecesPatch.HasDiscoveredPiece(Player.m_localPlayer, pieceInfo)
                ? GameManager.LightGreyHintColor
                : "yellow";
            hint.text = "<color=" + color + ">" + ConfigurationFile.hammerCharacterForNotObtainedItems.Value + "</color>";
        }

        private static bool hideHintWithActiveList(BuildUi buildUi)
        {
            if (ConfigurationFile.hammerMenuMode.Value == ConfigurationFile.HammerMenuMode.ExclusionList)
                return ConfigurationFile.hammerExclusions.Value.Contains(((PieceTable)GameManager.GetPrivateValue(buildUi, "m_currentBuildTool")).name);
            return !ConfigurationFile.hammerInclusions.Value.Contains(((PieceTable)GameManager.GetPrivateValue(buildUi, "m_currentBuildTool")).name);
        }

        private static void createHammerHintButton()
        {
            Transform copyButton = InventoryGui.instance.m_skillsDialog.transform.Find("SkillsFrame/Closebutton");
            Transform parent = Hud.instance.m_buildUi.gameObject.transform;
            hammerHintButtonGo = Object.Instantiate(copyButton.gameObject, parent);
            hammerHintButtonGo.name = "HammerHintButton";
            
            hammerButtonText = hammerHintButtonGo.GetComponentInChildren<TextMeshProUGUI>();
            hammerButtonText.font = GameManager.getFontAsset("Valheim-AveriaSerifLibre");
            hammerButtonText.fontStyle = FontStyles.Normal;
            hammerButtonText.alignment = TextAlignmentOptions.Center;

            hammerHintButton = hammerHintButtonGo.GetComponent<Button>();
            hammerHintButton.onClick = new Button.ButtonClickedEvent();
            hammerHintButton.onClick.AddListener(() =>
            {
                ConfigurationFile.hammerHintMode.Value =
                    ConfigurationFile.hammerHintMode.Value == ConfigurationFile.HintMode.Off
                        ? ConfigurationFile.HintMode.On
                        : ConfigurationFile.HintMode.Off;
                //The config reload will run the reload after the previous line
            });
        }
        
        public static void updateHammerHintButton()
        {
            hammerHintButton.GetComponent<RectTransform>().anchoredPosition = ConfigurationFile.hammerBtnPosition.Value;
            hammerHintButton.GetComponent<RectTransform>().sizeDelta = ConfigurationFile.hammerBtnSize.Value;
            hammerButtonText.text = ConfigurationFile.hammerCharacterForNotObtainedItems.Value;
            hammerButtonText.color = ConfigurationFile.hammerHintMode.Value != ConfigurationFile.HintMode.Off ? Color.yellow : Color.gray;
            GameManager.BindGamePad(hammerHintButton.gameObject.transform, ConfigurationFile.hammerBtnGamepadKey.Value, new Vector2(ConfigurationFile.hammerBtnSize.Value.x - 1, 0));
            
            hammerHintButton.gameObject.SetActive(
                ConfigurationFile.modEnabled.Value == ConfigurationFile.Toggle.On &&
                ConfigurationFile.hammerHintMode.Value != ConfigurationFile.HintMode.Always);
        }
    }
    
    [HarmonyPatch(typeof(CraftingStation), "UpdateKnownStationsInRange")]
    public static class DiscoverBuildPiecesPatch
    {
        private const float PieceDiscoveryRange = 4f;
        private const string DiscoveredPieceKeyPrefix = "CraftMeOnce_DiscoveredPiece_";
        private static readonly List<Piece> nearbyPieces = new List<Piece>();
        private static readonly Collider[] nearbyColliders = new Collider[512];
        private static readonly HashSet<Piece> scannedPieces = new HashSet<Piece>();
        private static int pieceLayerMask;
        private static readonly AccessTools.FieldRef<Player, Dictionary<string, int>> knownStations =
            AccessTools.FieldRefAccess<Player, Dictionary<string, int>>("m_knownStations");

        static void Postfix(Player player)
        {
            if (ConfigurationFile.modEnabled.Value == ConfigurationFile.Toggle.Off ||
                player == null || player != Player.m_localPlayer)
                return;

            if (pieceLayerMask == 0)
                pieceLayerMask = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "piece_nonsolid", "vehicle");

            // A physics query only visits nearby colliders. Piece.GetAllPiecesInRadius walks every
            // loaded piece, which costs milliseconds per scan in large bases.
            Vector3 position = player.transform.position;
            int count = Physics.OverlapSphereNonAlloc(position, PieceDiscoveryRange, nearbyColliders, pieceLayerMask, QueryTriggerInteraction.Collide);
            if (count < nearbyColliders.Length)
            {
                for (int i = 0; i < count; i++)
                {
                    Piece piece = nearbyColliders[i].GetComponentInParent<Piece>();
                    nearbyColliders[i] = null;
                    if (piece != null && scannedPieces.Add(piece))
                        TryDiscover(player, piece);
                }
                scannedPieces.Clear();
                return;
            }

            // Too many colliders for the buffer: fall back to Valheim's complete scan.
            System.Array.Clear(nearbyColliders, 0, nearbyColliders.Length);
            nearbyPieces.Clear();
            Piece.GetAllPiecesInRadius(position, PieceDiscoveryRange, nearbyPieces);
            foreach (Piece piece in nearbyPieces)
                TryDiscover(player, piece);
            nearbyPieces.Clear();
        }

        private static void TryDiscover(Player player, Piece piece)
        {
            if (!piece.m_enabled || piece.m_repairPiece || piece.m_removePiece)
                return;

            string key = GetDiscoveryKey(piece);
            if (!player.m_customData.ContainsKey(key) &&
                piece.TryGetComponent(out ZNetView view) && view.IsValid() &&
                piece.GetComponentInChildren<CraftingStation>() == null)
                player.m_customData.Add(key, "");
        }

        internal static bool HasDiscoveredPiece(Player player, Piece piece)
        {
            if (player == null) return false;

            // Use Valheim's saved discovery state and per-station ranges for crafting stations.
            var station = piece.GetComponentInChildren<CraftingStation>();
            return station != null
                ? knownStations(player).ContainsKey(station.m_name)
                : player.m_customData.ContainsKey(GetDiscoveryKey(piece));
        }

        private static string GetDiscoveryKey(Piece piece)
        {
            return DiscoveredPieceKeyPrefix + Utils.GetPrefabName(piece.gameObject.name);
        }
    }

    [HarmonyPatch(typeof(Player), "TryPlacePiece")]
    public class TryPlacePiecePatch
    {
        static void Postfix(Player __instance, Piece piece, bool __result)
        {
            Logger.Log("TryPlacePiecePatch - Postfix");
            
            if (__result && __instance == Player.m_localPlayer)
                GameManager.SetPieceEverBeenCrafted(piece.m_name);
        }
    }
}
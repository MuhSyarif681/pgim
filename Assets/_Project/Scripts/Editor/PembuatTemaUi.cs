using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace TheSending.EditorTools
{
    // Membuat aset UI Toolkit: tiga FontAsset SDF dinamis dan PanelSending. Aset yang sudah ada tidak ditimpa (hapus untuk membuat ulang).
    public static class PembuatTemaUi
    {
        const string Folder = "Assets/_Project/UI/Resources";
        const string FolderFont = "Assets/_Project/Art/Fonts/Resources";
        const string JalurTema = "Assets/_Project/UI/TemaRuntime.tss";
        const string JalurUss = Folder + "/TemaSending.uss";

        [MenuItem("The Sending/Buat Tema UI")]
        public static void Buat()
        {
            BuatFont("SyneMono-Regular", "Font_SyneMono");
            BuatFont("PlayfairDisplay-Regular", "Font_Playfair");
            BuatFont("Kalam-Regular", "Font_Kalam");
            AssetDatabase.SaveAssets();

            // USS merujuk FontAsset lewat url(); impor ulang supaya rujukan terbaca setelah aset dibuat.
            AssetDatabase.ImportAsset(JalurUss, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(JalurTema, ImportAssetOptions.ForceUpdate);

            var jalurPanel = Folder + "/PanelSending.asset";
            if (AssetDatabase.LoadAssetAtPath<PanelSettings>(jalurPanel) == null)
            {
                var ps = ScriptableObject.CreateInstance<PanelSettings>();
                ps.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(JalurTema);
                if (ps.themeStyleSheet == null) Debug.LogError($"Tema runtime tidak terbaca: {JalurTema}");
                ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                ps.referenceResolution = new Vector2Int(1920, 1080);
                ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
                ps.match = 0.5f;
                AssetDatabase.CreateAsset(ps, jalurPanel);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("Tema UI siap di " + Folder);
        }

        static void BuatFont(string ttf, string nama)
        {
            var jalur = $"{Folder}/{nama}.asset";
            if (AssetDatabase.LoadAssetAtPath<FontAsset>(jalur) != null) return;
            var font = AssetDatabase.LoadAssetAtPath<Font>($"{FolderFont}/{ttf}.ttf");
            if (font == null) { Debug.LogError($"Font tidak ada: {FolderFont}/{ttf}.ttf"); return; }

            var fa = FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            fa.name = nama;
            AssetDatabase.CreateAsset(fa, jalur);
            // Atlas dan material harus ikut tersimpan sebagai sub-aset, kalau tidak hilang saat editor dibuka ulang.
            foreach (var t in fa.atlasTextures)
            {
                t.name = nama + " Atlas";
                AssetDatabase.AddObjectToAsset(t, fa);
            }
            fa.material.name = nama + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
            EditorUtility.SetDirty(fa);
        }
    }
}

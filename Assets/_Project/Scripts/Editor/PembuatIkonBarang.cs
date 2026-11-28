using System.Collections.Generic;
using System.IO;
using TheSending.Core;
using TheSending.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace TheSending.EditorTools
{
    // Ikon inventaris: setiap barang dirender dari prefabnya (Asli, selain itu Pengganti) ke Art/UI/Ikon/<IdBarang>.png.
    // PNG yang sudah ada tidak ditimpa, jadi tim boleh menggantinya dengan gambar sendiri.
    public static class PembuatIkonBarang
    {
        public const string Folder = "Assets/_Project/Art/UI/Ikon";
        const int Ukuran = 256;

        static readonly string[,] Tabel =
        {
            { Inventaris.Linggis, "Linggis" },
            { Inventaris.Tang, "Tang" },
            { Inventaris.TanggaBambu, "TanggaBambu" },
            { Inventaris.Pacul, "Pacul" },
            { Inventaris.Galah, "Galah" },
            { Inventaris.TaliTambang, "TaliTambang" },
            { Inventaris.Pengait, "PengaitBesi" },
            { Inventaris.SisaMakanan, "SisaMakanan" },
            { Inventaris.TehHangat, "GelasTeh" },
            { Inventaris.BukuHarianAyah, "BukuCatatan" },
        };

        // Barang tanpa prefab: pengganti dari primitif (lihat docs/aset/ikon-barang.md).
        static readonly string[] TanpaPrefab = { Inventaris.ObatIbu, Inventaris.MapSertifikat, Inventaris.KunciGudang, Inventaris.KunciLaci };

        static IEnumerable<string> SemuaId()
        {
            for (int i = 0; i < Tabel.GetLength(0); i++) yield return Tabel[i, 0];
            foreach (var id in TanpaPrefab) yield return id;
        }

        static string Jalur(string id) => $"{Folder}/{id}.png";

        [MenuItem("The Sending/Buat Ikon Barang")]
        public static void Buat()
        {
            var perlu = new List<string>();
            foreach (var id in SemuaId())
                if (!File.Exists(Jalur(id))) perlu.Add(id);
            if (perlu.Count == 0) return;
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory(Folder);
            var setelan = EditorSceneManager.GetSceneManagerSetup();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            try
            {
                SiapkanSuasana();
                foreach (var id in perlu) Render(id);
            }
            finally
            {
                if (setelan.Length > 0 && System.Array.TrueForAll(setelan, s => !string.IsNullOrEmpty(s.path)))
                    EditorSceneManager.RestoreSceneManagerSetup(setelan);
            }

            AssetDatabase.Refresh();   // PrasetelTeksturPsx: Point, tanpa mipmap, maks 256
            foreach (var id in perlu)
            {
                if (!(AssetImporter.GetAtPath(Jalur(id)) is TextureImporter imp)) continue;
                imp.textureType = TextureImporterType.Default;
                imp.alphaIsTransparency = true;
                imp.SaveAndReimport();
            }
            Debug.Log($"Ikon barang dibuat: {string.Join(", ", perlu)}");
        }

        // PembuatRig: isi field idIkon/ikon PanelInventaris dengan ikon yang ada.
        internal static void Pasang(PanelInventaris panel)
        {
            var id = new List<string>();
            var tex = new List<Texture2D>();
            foreach (var i in SemuaId())
            {
                var t = AssetDatabase.LoadAssetAtPath<Texture2D>(Jalur(i));
                if (t == null) continue;
                id.Add(i);
                tex.Add(t);
            }
            var so = new SerializedObject(panel);
            var pId = so.FindProperty("idIkon");
            var pTex = so.FindProperty("ikon");
            pId.arraySize = pTex.arraySize = id.Count;
            for (int i = 0; i < id.Count; i++)
            {
                pId.GetArrayElementAtIndex(i).stringValue = id[i];
                pTex.GetArrayElementAtIndex(i).objectReferenceValue = tex[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SiapkanSuasana()
        {
            RenderSettings.fog = false;
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.40f, 0.38f);
        }

        static string PrefabUntuk(string id)
        {
            for (int i = 0; i < Tabel.GetLength(0); i++)
            {
                if (Tabel[i, 0] != id) continue;
                foreach (var f in new[] { "Asli", "Pengganti" })
                {
                    var j = $"Assets/_Project/Prefabs/{f}/{Tabel[i, 1]}.prefab";
                    if (File.Exists(j)) return j;
                }
            }
            return null;
        }

        static void Render(string id)
        {
            var jalurPrefab = PrefabUntuk(id);
            GameObject benda;
            if (jalurPrefab != null)
                benda = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(jalurPrefab));
            else
            {
                if (System.Array.IndexOf(TanpaPrefab, id) < 0) Debug.LogWarning($"Prefab ikon untuk {id} tidak ada; memakai kotak pengganti.");
                benda = Primitif(id);
            }

            var batas = new List<Bounds>();
            foreach (var r in benda.GetComponentsInChildren<Renderer>())
                if (r.enabled && (r is MeshRenderer || r is SkinnedMeshRenderer)) batas.Add(r.bounds);
            if (batas.Count == 0)
            {
                Debug.LogWarning($"Ikon {id}: prefab tanpa renderer; memakai kotak pengganti.");
                Object.DestroyImmediate(benda);
                benda = Primitif(null);
                batas.Add(benda.GetComponentInChildren<Renderer>().bounds);
            }

            var cam = new GameObject("KameraIkon").AddComponent<Camera>();
            cam.cameraType = CameraType.Preview;   // tanpa efek layar PSX dan pasca-proses
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.clear;
            cam.aspect = 1f;

            // Putaran kamera: tegak, kecuali miring membuat benda jelas lebih besar (benda panjang di diagonal).
            Quaternion terbaik = Quaternion.identity;
            float ukuranTerbaik = float.MaxValue;
            Vector3 pusat = default;
            float dalam = 0f;
            foreach (int roll in new[] { 0, -15, 15, -30, 30, -45, 45 })
            {
                var rot = Quaternion.Euler(28f, -35f, roll);
                Ukur(batas, rot, out var p, out float w, out float h, out float d);
                float u = Mathf.Max(w, h);
                if (u < ukuranTerbaik * 0.85f) { ukuranTerbaik = u; terbaik = rot; pusat = p; dalam = d; }
            }
            cam.transform.rotation = terbaik;
            cam.transform.position = pusat - terbaik * Vector3.forward * (dalam + 1f);
            cam.orthographicSize = Mathf.Max(ukuranTerbaik * 0.55f, 0.01f);
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = dalam * 2f + 3f;

            var cahaya = new GameObject("CahayaIkon").AddComponent<Light>();
            cahaya.type = LightType.Directional;
            cahaya.color = new Color(1f, 0.86f, 0.66f);
            cahaya.intensity = 1.4f;
            cahaya.shadows = LightShadows.None;
            // Dari kiri atas layar menuju kanan bawah.
            cahaya.transform.rotation = Quaternion.LookRotation(terbaik * new Vector3(0.6f, -0.7f, 0.5f));

            var rt = new RenderTexture(Ukuran, Ukuran, 24, GraphicsFormat.R8G8B8A8_SRGB);
            cam.targetTexture = rt;
            cam.Render();
            var lama = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(Ukuran, Ukuran, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, Ukuran, Ukuran), 0, 0);
            tex.Apply();
            RenderTexture.active = lama;
            File.WriteAllBytes(Jalur(id), tex.EncodeToPNG());

            cam.targetTexture = null;
            Object.DestroyImmediate(tex);
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(cam.gameObject);
            Object.DestroyImmediate(cahaya.gameObject);
            Object.DestroyImmediate(benda);
        }

        // Lebar, tinggi, dan dalam semua batas renderer dilihat dari arah kamera rot.
        static void Ukur(List<Bounds> batas, Quaternion rot, out Vector3 pusat, out float w, out float h, out float d)
        {
            var inv = Quaternion.Inverse(rot);
            Vector3 min = Vector3.positiveInfinity, max = Vector3.negativeInfinity;
            foreach (var b in batas)
                for (int i = 0; i < 8; i++)
                {
                    var sudut = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var c = inv * sudut;
                    min = Vector3.Min(min, c);
                    max = Vector3.Max(max, c);
                }
            pusat = rot * ((min + max) * 0.5f);
            w = max.x - min.x;
            h = max.y - min.y;
            d = max.z - min.z;
        }

        static GameObject Primitif(string id)
        {
            var akar = new GameObject("IkonPengganti");
            switch (id)
            {
                case Inventaris.ObatIbu:
                    Bagian(akar, PrimitiveType.Cylinder, new Vector3(0, 0.045f, 0), new Vector3(0.06f, 0.045f, 0.06f), Vector3.zero, new Color(0.55f, 0.28f, 0.08f), 0.6f);
                    Bagian(akar, PrimitiveType.Cylinder, new Vector3(0, 0.1f, 0), new Vector3(0.035f, 0.01f, 0.035f), Vector3.zero, new Color(0.92f, 0.92f, 0.88f), 0.2f);
                    Bagian(akar, PrimitiveType.Cube, new Vector3(0.08f, 0.004f, -0.02f), new Vector3(0.08f, 0.006f, 0.11f), new Vector3(0, 25, 0), new Color(0.95f, 0.6f, 0.15f), 0.3f);
                    break;
                case Inventaris.MapSertifikat:
                    Bagian(akar, PrimitiveType.Cube, Vector3.zero, new Vector3(0.24f, 0.32f, 0.012f), new Vector3(-20, 0, 0), new Color(0.55f, 0.4f, 0.22f), 0.1f);
                    Bagian(akar, PrimitiveType.Cube, new Vector3(0.006f, 0.012f, -0.03f), new Vector3(0.21f, 0.29f, 0.004f), new Vector3(-20, 0, 0), new Color(0.9f, 0.88f, 0.8f), 0.1f);
                    break;
                case Inventaris.KunciGudang:
                case Inventaris.KunciLaci:
                    var warna = id == Inventaris.KunciGudang ? new Color(0.72f, 0.56f, 0.2f) : new Color(0.5f, 0.47f, 0.43f);
                    float s = id == Inventaris.KunciGudang ? 1f : 0.7f;
                    Bagian(akar, PrimitiveType.Cylinder, new Vector3(0.05f * s, 0, 0), new Vector3(0.012f * s, 0.04f * s, 0.012f * s), new Vector3(0, 0, 90), warna, 0.8f);
                    Bagian(akar, PrimitiveType.Cube, new Vector3(0.08f * s, -0.012f * s, 0), new Vector3(0.012f * s, 0.022f * s, 0.008f * s), Vector3.zero, warna, 0.8f);
                    Bagian(akar, PrimitiveType.Cube, new Vector3(0.062f * s, -0.01f * s, 0), new Vector3(0.008f * s, 0.016f * s, 0.008f * s), Vector3.zero, warna, 0.8f);
                    for (int i = 0; i < 12; i++)   // cincin dari potongan kecil
                    {
                        float a = i * Mathf.PI * 2f / 12f;
                        Bagian(akar, PrimitiveType.Cube, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * 0.024f * s,
                            new Vector3(0.014f, 0.008f, 0.008f) * s, new Vector3(0, 0, a * Mathf.Rad2Deg + 90f), warna, 0.8f);
                    }
                    break;
                default:
                    Bagian(akar, PrimitiveType.Cube, Vector3.zero, Vector3.one * 0.2f, Vector3.zero, new Color(0.5f, 0.45f, 0.4f), 0f);
                    break;
            }
            return akar;
        }

        static void Bagian(GameObject induk, PrimitiveType jenis, Vector3 posisi, Vector3 ukuran, Vector3 putar, Color warna, float logam)
        {
            var g = GameObject.CreatePrimitive(jenis);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(induk.transform, false);
            g.transform.localPosition = posisi;
            g.transform.localScale = ukuran;
            g.transform.localEulerAngles = putar;
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = warna };
            m.SetFloat("_Metallic", logam);
            m.SetFloat("_Smoothness", 0.45f);
            g.GetComponent<Renderer>().sharedMaterial = m;
        }
    }
}

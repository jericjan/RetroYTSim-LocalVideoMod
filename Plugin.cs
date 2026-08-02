using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace LocalVideoLoader
{
    [BepInPlugin("com.modder.localvideoloader", "Local Video Loader", "1.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            // Automatically finds and activates all [HarmonyPatch] classes in this DLL
            var harmony = new Harmony("com.modder.localvideoloader");
            harmony.PatchAll();

            Logger.LogInfo("Local Video Loader initialized!");
        }
    }

    // ==========================================
    // PATCH 1: VCRSlot.LoadMovie
    // ==========================================
    [HarmonyPatch(typeof(VCRSlot), "LoadMovie")]
    public class VCRSlot_LoadMovie_Patch
    {
        [HarmonyPrefix]
        public static bool Prefix(VCRSlot __instance, string filename)
        {
            Debug.Log("Loading file... <" + filename + ">");

            string encodedFilename = Uri.EscapeDataString(filename);
            string uri;

            string filePath = Application.streamingAssetsPath + "/.videos/" + filename;
            if (Path.GetExtension(filePath).Equals(".stream", StringComparison.OrdinalIgnoreCase))
            {
                uri = File.ReadAllText(filePath).Trim();
                Debug.Log("Found URI: " + uri);
            }
            else
            {
                uri = string.Concat(new string[]
                {
                    "file:///",
                    Application.streamingAssetsPath,
                    "/.videos/",
                    encodedFilename,
                });
            }

            var videoField = Traverse.Create(__instance).Field("video").GetValue();
            Traverse.Create(videoField).Method("Setup", uri, 0, 0).GetValue();
            Traverse.Create(videoField).Method("Play").GetValue();

            return false; // Skip original method
        }
    }

    // ==========================================
    // PATCH 2: CommandSearch.Search
    // ==========================================
    [HarmonyPatch(typeof(CommandSearch), "Search")]
    public class CommandSearch_Search_Patch
    {
        [HarmonyPrefix]
        public static bool Prefix(CommandSearch __instance, string search, TextEntry te, ref IEnumerator __result)
        {
            __result = ReplacementSearch(__instance, search, te);
            return false; // Skip original method
        }

        private static IEnumerator ReplacementSearch(CommandSearch instance, string search, TextEntry te)
        {
            string path = Application.streamingAssetsPath + "/.videos/";
            if (!Directory.Exists(path))
            {
                te.AddString("Search: Video directory not found.");
                yield break;
            }
            List<string> fileList = new List<string>();
            fileList.AddRange(Directory.GetFiles(path, "*.mp4"));
            fileList.AddRange(Directory.GetFiles(path, "*.stream"));
            string[] files = fileList.ToArray();
            List<string> filteredFiles = new List<string>();

            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                if (string.IsNullOrEmpty(search) || search == "*" || fileName.ToLower().Contains(search.ToLower()))
                {
                    filteredFiles.Add(file);
                }
            }

            if (filteredFiles.Count == 0)
            {
                te.AddString("Search: No results found");
            }
            else
            {
                var traverseVM = Traverse.Create(instance).Field("vm");
                int maxResults = traverseVM.Field("maxResults").GetValue<int>();

                VCRData[] searchResults = new VCRData[maxResults];
                int i = 0;

                foreach (string file2 in filteredFiles)
                {
                    if (i >= maxResults)
                        break;

                    VCRData data = new VCRData();
                    data.index = i;
                    data.title = Path.GetFileNameWithoutExtension(file2);
                    data.description = "lmao2";
                    data.duration = "6:07";
                    data.author = "lmao";
                    data.URL = "=" + Path.GetFileName(file2) ;

                    searchResults[i] = data;
                    i++;
                }

                traverseVM.Field("searchResults").SetValue(searchResults);
                Traverse.Create(instance).Method("DoList", te).GetValue();
            }

            yield break;
        }
    }
}
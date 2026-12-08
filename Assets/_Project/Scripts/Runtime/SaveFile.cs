using System;
using System.IO;
using Game.Core;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Game.Runtime
{
    // O save em JSON num arquivo (design, seção 8). As regras de leitura (estragado vira "sem save", fora da faixa é
    // corrigido) moram no SaveData, no Core; aqui fica só o que precisa do Unity: o JsonUtility e o disco.
    public static class SaveFile
    {
        public static string Path => System.IO.Path.Combine(Application.persistentDataPath, "save.json");

        public static void Write(SaveData data)
        {
            // Grava ao lado e troca: uma queda no meio não apaga o save que já existia (SF-02).
            AtomicFile.Write(Path, JsonUtility.ToJson(data));
#if UNITY_WEBGL && !UNITY_EDITOR
            // No navegador o arquivo fica num disco em memória até sincronizar com o IndexedDB; sem isto o save some
            // no F5 (teste de 2026-12-02, EN-00).
            SyncSaveFiles();
#endif
        }

        // Null quando não há save que se aproveite: o menu mostra só "Novo jogo".
        public static SaveData Read(Predicate<char> drawable, SaveCatalog known)
        {
            string json;
            try
            {
                json = File.Exists(Path) ? File.ReadAllText(Path) : null;
            }
            // Arquivo preso por outro programa ou sem permissão conta como sem save, e não trava o menu.
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
            return SaveData.Load(json, JsonUtility.FromJson<SaveData>, drawable, known);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        static extern void SyncSaveFiles();
#endif
    }
}

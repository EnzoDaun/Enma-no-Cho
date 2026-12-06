// Leva o disco em memória do navegador para o IndexedDB depois de gravar o save (SaveFile.Write); sem isto, o
// save some no F5. false = da memória para o IndexedDB.
mergeInto(LibraryManager.library, {
  SyncSaveFiles: function () {
    FS.syncfs(false, function (err) {
      if (err) console.warn("save: a sincronização com o IndexedDB falhou: " + err);
    });
  }
});

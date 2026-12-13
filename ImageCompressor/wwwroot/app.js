const qualityStorageKey = "image-compressor.quality";

window.imageCompressorPreferences = {
    getQuality: () => {
        const saved = Number(localStorage.getItem(qualityStorageKey));
        return Number.isInteger(saved) && saved >= 1 && saved <= 100 ? saved : null;
    },
    setQuality: quality => localStorage.setItem(qualityStorageKey, String(quality))
};
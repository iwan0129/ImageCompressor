const qualityStorageKey = "image-compressor.quality";

interface ImageCompressorWebView {
    postMessage(message: unknown): void;
    postMessageWithAdditionalObjects?(message: string, additionalObjects: File[]): void;
}

interface ImageCompressorPreferences {
    getQuality(): number | null;
    setQuality(quality: number): void;
}

interface Window {
    chrome?: { webview?: ImageCompressorWebView };
    imageCompressorPreferences?: ImageCompressorPreferences;
}

window.imageCompressorPreferences = {
    getQuality: (): number | null => {
        const saved = Number(localStorage.getItem(qualityStorageKey));
        return Number.isInteger(saved) && saved >= 1 && saved <= 100 ? saved : null;
    },
    setQuality: (quality: number): void => localStorage.setItem(qualityStorageKey, String(quality))
};

const imageFilePattern = /\.(jpg|jpeg|png|bmp|gif|tif|tiff)$/i;
let dragDepth = 0;

function hasFileEntries(dataTransfer: DataTransfer): boolean {
    return Array.from(dataTransfer.types || []).includes("Files");
}

function firstImageFile(dataTransfer: DataTransfer): File | undefined {
    return Array.from(dataTransfer.files).find(
        file => file.type.startsWith("image/") || imageFilePattern.test(file.name));
}

function setDropOverlay(visible: boolean): void {
    document.body.classList.toggle("drop-active", visible);
}

function sendDroppedImage(file: File): void {
    const webview = window.chrome?.webview;
    if (!webview) {
        return;
    }

    try {
        if (typeof webview.postMessageWithAdditionalObjects === "function") {
            webview.postMessageWithAdditionalObjects("imageDropped", [file]);
            return;
        }
    } catch {
        // Fall through to the base64 payload path below.
    }

    const reader = new FileReader();
    reader.onload = () => {
        const base64 = String(reader.result).split(",")[1];
        webview.postMessage({ type: "imageDroppedBytes", name: file.name, data: base64 });
    };
    reader.readAsDataURL(file);
}

document.addEventListener("dragenter", (event: DragEvent) => {
    if (!event.dataTransfer || !hasFileEntries(event.dataTransfer)) {
        return;
    }

    event.preventDefault();
    dragDepth++;
    setDropOverlay(true);
});

document.addEventListener("dragover", (event: DragEvent) => {
    if (!event.dataTransfer || !hasFileEntries(event.dataTransfer)) {
        return;
    }

    event.preventDefault();
    event.dataTransfer.dropEffect = "copy";
});

document.addEventListener("dragleave", () => {
    dragDepth = Math.max(0, dragDepth - 1);
    if (dragDepth === 0) {
        setDropOverlay(false);
    }
});

document.addEventListener("drop", (event: DragEvent) => {
    if (!event.dataTransfer || !hasFileEntries(event.dataTransfer)) {
        return;
    }

    event.preventDefault();
    dragDepth = 0;
    setDropOverlay(false);

    const file = firstImageFile(event.dataTransfer);
    if (file) {
        sendDroppedImage(file);
    }
});
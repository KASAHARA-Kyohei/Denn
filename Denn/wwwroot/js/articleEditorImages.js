function insertMarkdownImage(textareaId, markdownSnippet) {
  const el = document.getElementById(textareaId);
  if (!el || el.tagName !== "TEXTAREA") {
    return;
  }
  const start = el.selectionStart ?? 0;
  const end = el.selectionEnd ?? 0;
  const text = el.value;
  const before = text.substring(0, start);
  const after = text.substring(end);
  const needsLead = before.length > 0 && !before.endsWith("\n");
  const insert =
    (needsLead ? "\n\n" : "") + markdownSnippet + (markdownSnippet.endsWith("\n") ? "\n" : "\n\n");
  el.value = before + insert + after;
  const newPos = (before + insert).length;
  el.selectionStart = el.selectionEnd = newPos;
  el.dispatchEvent(new Event("input", { bubbles: true }));
  el.focus();
}

function clickFileInputIn(wrapperId) {
  const wrap = document.getElementById(wrapperId);
  if (!wrap) {
    return;
  }
  const input = wrap.querySelector('input[type="file"]');
  input?.click();
}

function registerImagePaste(textareaId, uploadUrl) {
  const el = document.getElementById(textareaId);
  if (!el) {
    return;
  }
  if (el.__dennImagePasteHandler) {
    el.removeEventListener("paste", el.__dennImagePasteHandler);
  }
  const handler = async (e) => {
    const items = e.clipboardData?.items;
    if (!items || items.length === 0) {
      return;
    }
    let file = null;
    for (let i = 0; i < items.length; i++) {
      const it = items[i];
      if (it.kind === "file" && it.type && it.type.startsWith("image/")) {
        file = it.getAsFile();
        break;
      }
    }
    if (!file) {
      return;
    }
    e.preventDefault();
    e.stopPropagation();
    const fd = new FormData();
    fd.append("file", file, file.name || "paste.png");
    try {
      const r = await fetch(uploadUrl, {
        method: "POST",
        body: fd,
        credentials: "include",
      });
      if (!r.ok) {
        return;
      }
      const data = await r.json();
      if (data && data.url) {
        insertMarkdownImage(textareaId, `![](${data.url})`);
      }
    } catch {
      /* ignore */
    }
  };
  el.__dennImagePasteHandler = handler;
  el.addEventListener("paste", handler);
}

function unregisterImagePaste(textareaId) {
  const el = document.getElementById(textareaId);
  if (!el || !el.__dennImagePasteHandler) {
    return;
  }
  el.removeEventListener("paste", el.__dennImagePasteHandler);
  delete el.__dennImagePasteHandler;
}

export { insertMarkdownImage, clickFileInputIn, registerImagePaste, unregisterImagePaste };

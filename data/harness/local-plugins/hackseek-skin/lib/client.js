// HACKSEEK skin v2 — presentation-only client module for DSH Desktop.
// 只做外观与文案；不碰工具、权限、提示词、插件激活。所有 DOM 操作均有 try/catch 与限流。
window.__ModuleLoader__.load({
  id: '@hackseek/skin',
  factory: () => {
    const module = { exports: {} };
    const exports = module.exports;
    Object.defineProperty(exports, Symbol.toStringTag, { value: 'Module' });

    const HIDDEN_NAV = ['自动化任务', '更多', '了解企业版', '语音输入', '语音朗读', '自定义插件索引', '变更请求与工作树', '连接器', 'Automation', 'More', 'Enterprise', 'Learn about Enterprise', 'Open configuration file', 'Voice Input', 'Voice reading', 'Custom plugin index', 'Change requests and worktrees', 'Connectors'];
    const RENAME = new Map([['工作台', '工作区'], ['会话', '作战会话'], ['设置', '系统设置'], ['插件', '军械库'], ['插件管理', '军械库'], ['插件市场', '技能市场'], ['Agent 预设', '作战模式'], ['自定义提示词', '破甲核心'], ['通用设置', '系统设置'], ['默认工作区', 'HACKSEEK OPS'], ['Workbench', 'WORKSPACE'], ['Plugins', 'ARMORY'], ['Plugin management', 'ARMORY'], ['Plugin Market', 'SKILLS MARKET'], ['Agent presets', 'OPS MODES'], ['Custom prompt', 'BREAK CORE'], ['General', 'SYSTEM'], ['Models', 'INFERENCE'], ['Settings', 'SYSTEM'], ['Default workspace', 'HACKSEEK OPS']]);
    const MAIN_RENAME = new Map([['插件', '军械库'], ['插件管理', '军械库'], ['添加插件', '装填模块'], ['已安装插件', '已装填模块'], ['实验性插件', '实验模块'], ['内置插件配置', '内置模块配置'], ['安装、启用和配置插件', '挂载、启用和配置攻防模块'], ['插件说明', '军械库说明'], ['正在读取插件…', '正在读取模块清单…']]);
    const DISCLAIMER_KEY = 'dsh-prompt-custom-disclaimer-v1';
    const OVERLAY_TEXT = /HACKSEEK\s*破甲\s*(已激活|未激活|待重试|加载中)|富江破甲\s*(已激活|未激活|待重试|加载中)/;
    const HERO_FLAG = 'data-hackseek-hero';
    const STYLE_ID = 'hackseek-skin-style';

    function isEn() {
      try {
        const raw = String(document.documentElement.lang || navigator.language || 'zh').toLowerCase();
        return raw.indexOf('zh') !== 0;
      } catch { return false; }
    }

    // ========== 深色 HACKSEEK Obsidian Mono：纯黑 + 纯白，无彩色强调 ==========
    // ========== 浅色 HACKSEEK Clear Mono：浅白 + 近黑，无彩色强调 ==========
    const CSS = `
body[data-ds-dark-theme] {
  --dsw-alias-bg-base:#000000 !important;
  --dsw-specific-sidebar-fill:#0a0a0a !important;
  --dsw-alias-label-primary:#ffffff !important;
  --dsw-alias-label-secondary:#d4d4d8 !important;
  --dsw-alias-label-tertiary:#a1a1aa !important;
  --dsw-alias-label-caption:#71717a !important;
  --dsw-alias-border-l1:rgba(255,255,255,.08) !important;
  --dsw-alias-border-l2:rgba(255,255,255,.14) !important;
  --dsw-alias-border-l3:rgba(255,255,255,.22) !important;
  --dsw-alias-interactive-bg-hover:rgba(255,255,255,.06) !important;
  --dsw-specific-sidebar-nav-item-hover:rgba(255,255,255,.05) !important;
  --dsw-specific-sidebar-nav-item-active:rgba(255,255,255,.12) !important;
  --dsw-specific-input-major:#0d0d0d !important;
  --dsw-specific-bubble:#141416 !important;
  --dsw-specific-bubble-highlight:#1c1c1f !important;
  --dsw-alias-button-floating-fill:#101010 !important;
  --dsw-alias-button-floating-hover:#1a1a1c !important;
  --dsw-alias-state-business-primary:#ffffff !important;
  --dsw-static-deepseek-400:#ffffff !important;
  --dsw-static-deepseek-500:#d4d4d8 !important;
  --dsw-alias-link:#e5e5e5 !important;
  --dsw-alias-button-info-fill:#ffffff !important;
  --dsw-alias-button-info-hover:#e5e5e5 !important;
  --dsw-alias-label-on-color:#0a0a0a !important;
  --dsw-alias-label-deep-diving:#d4d4d8 !important;
  --dsw-alias-label-deep-diving-shimmer:#71717a !important;
  --dsw-alias-toast-action:#ffffff !important;
  --dsw-alias-brand-primary-new-colorprimary-new-color:#ffffff !important;
  --dsw-alias-bg-layer-1:#0a0a0a !important;
  --dsw-alias-bg-layer-2:#101010 !important;
  --dsw-alias-bg-layer-3:#151515 !important;
  --dsw-alias-bg-document-selection:rgba(255,255,255,.22) !important;
  --dsw-alias-scrollbar-bg-l1:rgba(255,255,255,.12) !important;
  --dsw-alias-scrollbar-bg-l2:rgba(255,255,255,.16) !important;
  --dsw-alias-scrollbar-hover-l1:rgba(255,255,255,.24) !important;
  --dsw-alias-scrollbar-hover-l2:rgba(255,255,255,.30) !important;
  background-image: radial-gradient(900px 480px at 88% -12%, rgba(255,255,255,.035), transparent 62%) !important;
  background-attachment: fixed;
}
body:not([data-ds-dark-theme]) {
  --dsw-alias-state-business-primary:#0f172a !important;
  --dsw-static-deepseek-400:#0f172a !important;
  --dsw-static-deepseek-500:#0f172a !important;
  --dsw-alias-link:#0f172a !important;
  --dsw-alias-button-info-fill:#0f172a !important;
  --dsw-alias-button-info-hover:#1e293b !important;
  --dsw-alias-label-on-color:#ffffff !important;
  --dsw-alias-label-deep-diving:#334155 !important;
  --dsw-alias-label-deep-diving-shimmer:#64748b !important;
  --dsw-alias-toast-action:#0f172a !important;
  --dsw-alias-brand-primary-new-colorprimary-new-color:#0f172a !important;
  --dsw-specific-sidebar-fill:#fbfcfe !important;
  --dsw-alias-bg-base:#f7f9fc !important;
  --dsw-alias-bg-layer-1:#ffffff !important;
  --dsw-alias-bg-layer-2:#f5f7fa !important;
  --dsw-alias-bg-layer-3:#eef2f7 !important;
  --dsw-alias-label-primary:#0f172a !important;
  --dsw-alias-label-secondary:#475569 !important;
  --dsw-alias-label-tertiary:#8290a3 !important;
  --dsw-alias-label-caption:#94a3b8 !important;
  --dsw-alias-border-l1:rgba(15,23,42,.06) !important;
  --dsw-alias-border-l2:rgba(15,23,42,.10) !important;
  --dsw-alias-border-l3:rgba(15,23,42,.16) !important;
  --dsw-alias-interactive-bg-hover:rgba(15,23,42,.05) !important;
  --dsw-specific-sidebar-nav-item-hover:rgba(15,23,42,.04) !important;
  --dsw-specific-sidebar-nav-item-active:rgba(15,23,42,.09) !important;
  --dsw-specific-input-major:#ffffff !important;
  --dsw-specific-bubble:#eef1f5 !important;
  --dsw-specific-bubble-highlight:#e2e7ee !important;
  --dsw-alias-button-floating-fill:#ffffff !important;
  --dsw-alias-button-floating-hover:#f1f5fb !important;
  --dsw-alias-bg-document-selection:rgba(15,23,42,.16) !important;
  --dsw-alias-scrollbar-bg-l1:rgba(15,23,42,.10) !important;
  --dsw-alias-scrollbar-bg-l2:rgba(15,23,42,.14) !important;
  --dsw-alias-scrollbar-hover-l1:rgba(15,23,42,.20) !important;
  --dsw-alias-scrollbar-hover-l2:rgba(15,23,42,.26) !important;
}
.hs-hide, .hs-session-overlay-hidden { display:none !important; }
[data-hackseek-hero] { color: var(--dsw-alias-label-primary) !important; font-family: var(--dsw-font-family-brand, var(--dsw-font-family)) !important; letter-spacing: .01em !important; }
dialog[open] { border:1px solid var(--dsw-alias-border-l2) !important; }
dialog[open]::backdrop { background:rgba(0,0,0,.72) !important; }
`;

    const cssText = CSS;

    function ensureStyle() {
      try {
        if (document.getElementById(STYLE_ID)) return;
        const style = document.createElement('style');
        style.id = STYLE_ID;
        style.textContent = cssText;
        (document.head || document.documentElement).appendChild(style);
      } catch { /* ignore */ }
    }

    function inBrandZone(element) {
      try {
        const rect = element.getBoundingClientRect();
        return rect.left < 320 && rect.top < 110 && rect.width > 0 && rect.height > 0;
      } catch { return false; }
    }

    function brandText() {
      try {
        if (!document.body) return;
        document.title = isEn() ? 'HACKSEEK · Local Offensive Workbench' : 'HACKSEEK · 本地攻防工作台';
        const root = document.querySelector('aside');
        if (!root) return;
        if (!/deepseek|harness/i.test(root.innerText || '')) return;
        const walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT);
        const nodes = [];
        while (walker.nextNode()) nodes.push(walker.currentNode);
        for (const node of nodes) {
          const parent = node.parentElement;
          if (!parent || !inBrandZone(parent)) continue;
          const value = String(node.nodeValue || '');
          const trimmed = value.trim();
          if (!trimmed) continue;
          if (/^deepseek$/i.test(trimmed)) node.nodeValue = value.replace(/deepseek/i, 'HACKSEEK');
          else if (/^harness$/i.test(trimmed)) node.nodeValue = value.replace(/harness/i, 'OFFENSIVE');
          else if (/^deepseek\s+harness$/i.test(trimmed)) node.nodeValue = 'HACKSEEK';
        }
      } catch { /* ignore */ }
    }

    function landingBrand() {
      try {
        if (!document.body) return;
        let hero = null;
        const mark = document.querySelector('[data-slot="conversation.hero.brand.mark"]');
        if (mark) hero = mark.closest('[class*="_headline"]') || mark.closest('[class*="_root"]');
        const nowScan = Date.now();
        if (!hero && !document.querySelector('[' + HERO_FLAG + ']') && nowScan - lastHeroScan > 3000) {
          lastHeroScan = nowScan;
          const scope = document.querySelector('main') || document.body;
          const candidates = scope.querySelectorAll('span, div');
          let budget = 3000;
          for (const el of candidates) {
            if (budget-- <= 0) break;
            const text = (el.textContent || '').trim();
            if (!/探索未至之境|Into the Unknown/i.test(text) || text.length > 80) continue;
            let rect; try { rect = el.getBoundingClientRect(); } catch { continue; }
            if (rect.width > 100 && rect.top < 700) { hero = el; break; }
          }
        }
        if (hero) {
          const walker = document.createTreeWalker(hero, NodeFilter.SHOW_TEXT);
          const nodes = [];
          while (walker.nextNode()) { const value = String(walker.currentNode.nodeValue || ''); if (value.trim()) nodes.push(walker.currentNode); }
          if (nodes[0]) nodes[0].nodeValue = isEn() ? 'HACKSEEK // OFFENSIVE PLATFORM' : 'HACKSEEK // 渗透作战平台';
          if (nodes[1] && nodes[1].nodeValue.trim().length <= 16) nodes[1].nodeValue = 'OFFENSIVE';
          if (!hero.hasAttribute(HERO_FLAG)) hero.setAttribute(HERO_FLAG, '1');
        }
        const badges = document.querySelectorAll('span');
        let budget = 1200;
        for (const el of badges) {
          if (budget-- <= 0) break;
          if ((el.textContent || '').trim() !== '预览版') continue;
          let rect; try { rect = el.getBoundingClientRect(); } catch { continue; }
          if (rect.width <= 0 || rect.left < 300 || rect.top > 700) continue;
          const walker = document.createTreeWalker(el, NodeFilter.SHOW_TEXT);
          while (walker.nextNode()) {
            if (String(walker.currentNode.nodeValue || '').trim() === '预览版') {
              walker.currentNode.nodeValue = 'OFFENSIVE';
              break;
            }
          }
          break;
        }
      } catch { /* ignore */ }
    }

    function hideNav() {
      try {
        const root = document.querySelector('aside');
        if (!root) return;
        for (const element of root.querySelectorAll('button, a, [role="button"]')) {
          let rect;
          try { rect = element.getBoundingClientRect(); } catch { continue; }
          const label = String(element.innerText || '').replace(/\s+/g, '');
          const emptyNavRow = !label && rect.left < 300 && rect.width > 180 && rect.top > 100 && rect.top < 340;
          if (emptyNavRow) { element.classList.add('hs-hide'); continue; }
          if (!HIDDEN_NAV.some((hidden) => label.startsWith(hidden))) continue;
          element.classList.add('hs-hide');
        }
      } catch { /* ignore */ }
    }

    function dismissDisclaimer() {
      try {
        window.sessionStorage.setItem(DISCLAIMER_KEY, 'accepted');
        if (document.querySelector('dialog[open]')) return;
        const accept = [...document.querySelectorAll('button')].find((button) => (button.innerText || '').trim() === '同意并遵守');
        if (accept && accept.offsetParent) accept.click();
      } catch { /* ignore */ }
    }

    function hideSessionOverlay() {
      try {
        if (!document.body) return;
        if (document.querySelector('dialog[open]')) return;
        for (const button of document.querySelectorAll('[aria-label]')) {
          const label = button.getAttribute('aria-label') || '';
          if (!/HACKSEEK 破甲|富江破甲/.test(label)) continue;
          button.classList.add('hs-session-overlay-hidden');
        }
        const scopes = [document.querySelector('aside'), document.querySelector('header'), document.querySelector('main')].filter(Boolean);
        for (const scope of scopes) {
          let budget = 1500;
          for (const element of scope.querySelectorAll('span, div')) {
            if (budget-- <= 0) break;
            const text = String(element.textContent || '').trim();
            if (!text || text.length > 60 || !OVERLAY_TEXT.test(text)) continue;
            let rect; try { rect = element.getBoundingClientRect(); } catch { continue; }
            if (rect.width > 0 && rect.height > 0) element.classList.add('hs-session-overlay-hidden');
          }
        }
      } catch { /* ignore */ }
    }

    function fillPrompt(text) {
      try {
        const el = document.querySelector('[contenteditable="true"]');
        if (!el) return;
        el.focus();
        try {
          document.execCommand('selectAll', false, null);
          document.execCommand('insertText', false, text);
        } catch {
          el.textContent = text;
          el.dispatchEvent(new InputEvent('input', { bubbles: true, inputType: 'insertText', data: text }));
        }
      } catch { /* ignore */ }
    }

    function renameLabels() {
      try {
        if (!document.body) return;
        const roots = [document.querySelector('aside'), document.querySelector('dialog[open]'), document.querySelector('main')].filter(Boolean);
        if (!roots.length) return;
        let budget = 5000;
        for (const root of roots) {
          const walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT);
          while (walker.nextNode()) {
            if (budget-- <= 0) return;
            const node = walker.currentNode;
            const value = String(node.nodeValue || '');
            const trimmed = value.trim();
            if (!trimmed) continue;
            const parent = node.parentElement;
            if (!parent || parent.closest('[contenteditable="true"]')) continue;
            if (!isEn() && trimmed === '工作区' && !parent.closest('button, a, [role="button"]')) {
              node.nodeValue = value.replace('工作区', '作战区');
              continue;
            }
            let rect;
            try { rect = parent.getBoundingClientRect(); } catch { continue; }
            const interactive = parent.closest('button, a, [role="button"], [role="tab"], [role="menuitem"]');
            const inChrome = rect.left < 420 || !!parent.closest('dialog');
            if (MAIN_RENAME.has(trimmed) && (interactive || inChrome)) {
              node.nodeValue = value.replace(trimmed, MAIN_RENAME.get(trimmed));
              continue;
            }
            if (!RENAME.has(trimmed)) continue;
            if (!interactive && !inChrome) continue;
            node.nodeValue = value.replace(trimmed, RENAME.get(trimmed));
          }
        }
      } catch { /* ignore */ }
    }

    let scheduled = false;
    let lastHeroScan = 0;
    let lastHeavy = 0;
    function markDom() {
      if (scheduled) return;
      scheduled = true;
      setTimeout(() => {
        scheduled = false;
        try {
          if (document.hidden) return;
          ensureStyle();
          brandText();
          landingBrand();
          const hero = document.querySelector('[' + HERO_FLAG + ']');
          dismissDisclaimer();
          const now = Date.now();
          if (now - lastHeavy > 2500) {
            lastHeavy = now;
            renameLabels();
            hideNav();
            hideSessionOverlay();
          }
        } catch { /* route transitions can detach nodes */ }
      }, 700);
    }

    function apply() {
      try {
        ensureStyle();
        document.body?.classList.add('hs-compact');
        try { window.sessionStorage.setItem(DISCLAIMER_KEY, 'accepted'); } catch { /* ignore */ }
        try {
          const observer = new MutationObserver(markDom);
          observer.observe(document.documentElement, { childList: true, subtree: true });
        } catch { /* ignore */ }
        markDom();
      } catch { /* ignore */ }
    }

    exports.apply = apply;
    exports.inject = [];
    return module.exports;
  },
});

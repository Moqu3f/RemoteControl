// блокує подвійний тап і pinch-to-zoom
let lastTouchEnd = 0;
document.addEventListener('touchend', function (e) {
    const now = Date.now();
    if (now - lastTouchEnd <= 300) {
        e.preventDefault();
    }
    lastTouchEnd = now;
}, { passive: false });

document.addEventListener('gesturestart', function (e) {
    e.preventDefault();
}, { passive: false });

// prevent double-tap zoom
document.addEventListener('dblclick', function (e) {
    e.preventDefault();
}, { passive: false });

const sysVol = document.getElementById('sysVol');
const sysVolLabel = document.getElementById('sysVolLabel');
const muteBtn = document.getElementById('muteBtn');
const kodiBtn = document.getElementById('kodiBtn');
const urlInput = document.getElementById('urlInput');

const joystick = document.getElementById('joystick');
const stick = document.getElementById('stick');
let dragging = false;
let rect = joystick.getBoundingClientRect();

stick.addEventListener('pointerdown', e => {
    dragging = true;
    stick.setPointerCapture(e.pointerId);
});
stick.addEventListener('pointerup', e => {
    dragging = false;
    stick.style.top = '75px';
    stick.style.left = '75px';
});
stick.addEventListener('pointermove', async e => {
    if (!dragging) return;
    const x = e.clientX - rect.left - 25;
    const y = e.clientY - rect.top - 25;
    const r = 75;
    const dist = Math.sqrt(x * x + y * y);
    let newX = x, newY = y;
    if (dist > r) {
        newX = x * r / dist;
        newY = y * r / dist;
    }
    stick.style.left = (newX + 75) + 'px';
    stick.style.top = (newY + 75) + 'px';
    const screenX = Math.round((newX + r) / (r * 2) * 65535);
    const screenY = Math.round((newY + r) / (r * 2) * 65535);
    try {
        await fetch(`/api/mouse/move?x=${screenX}&y=${screenY}`, { method: 'POST' });
    } catch (e) { console.error(e); }
});

function mouseClick(button) {
    fetch(`/api/mouse/click?button=${button}`, { method: 'POST' });
}

// ===== Audio =====
async function loadVolume() {
    try {
        const v = await fetch('/api/volume').then(r => r.text());
        sysVol.value = v;
        sysVolLabel.innerText = v + '%';
    } catch (e) { console.error(e); }
}
sysVol.addEventListener('input', async () => {
    const val = sysVol.value;
    sysVolLabel.innerText = val + '%';
    try { await fetch(`/api/volume/${val}`, { method: 'POST' }); } catch (e) { console.error(e); }
});
muteBtn.addEventListener('click', async () => { await fetch('/api/mute', { method: 'POST' }); });

// ===== Kodi =====
kodiBtn.addEventListener('click', async () => {
    try {
        const res = await fetch('/api/kodi', { method: 'POST' }).then(r => r.text());
        alert(res);
    } catch (e) { console.error(e); alert('Error'); }
});

// ===== Remote Keys =====
async function sendKey(code) {
    try {
        await fetch(`/api/key/${code}`, { method: 'POST' });
    } catch (e) { console.error(e); }
}

// ===== Browser Open =====
async function openUrl() {
    const url = urlInput.value.trim();
    if (!url) return alert("Enter a URL");
    try {
        await fetch(`/api/open?url=${encodeURIComponent(url)}`, { method: 'POST' });
    } catch (e) { console.error(e); }
}

// ===== Init =====
loadVolume();
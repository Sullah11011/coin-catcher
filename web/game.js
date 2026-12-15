// Coin Catcher - HTML5 port of the Unity game (GameManager, PlayerController, Spawner, FallingObject).
(() => {
const cv = document.getElementById('game'), ctx = cv.getContext('2d');
const W = 1280, H = 720, PPU = 72;            // orthographic size 5 -> 10 units tall = 720 px
const halfW = W / PPU / 2, halfH = 5;          // world half extents
const keys = new Set();
cv.addEventListener('keydown', e => { keys.add(e.key.toLowerCase()); if (state === 'over' && ['r', ' '].includes(e.key.toLowerCase())) start(); });
cv.addEventListener('keyup', e => keys.delete(e.key.toLowerCase()));
let pointerDown = false, pointerX = 0;
const toWorldX = e => { const r = cv.getBoundingClientRect(); return ((e.clientX - r.left) / r.width * W - W / 2) / PPU; };
cv.addEventListener('pointerdown', e => { pointerDown = true; pointerX = toWorldX(e); if (state === 'over') start(); });
cv.addEventListener('pointermove', e => { pointerX = toWorldX(e); });
window.addEventListener('pointerup', () => pointerDown = false);

// --- tiny synth for feedback sounds
let ac = null;
function beep(f, d, type = 'square', vol = .15, slide = 0) {
  try {
    ac = ac || new (window.AudioContext || window.webkitAudioContext)();
    const o = ac.createOscillator(), g = ac.createGain(), t = ac.currentTime;
    o.type = type; o.frequency.setValueAtTime(f, t); if (slide) o.frequency.exponentialRampToValueAtTime(slide, t + d);
    g.gain.setValueAtTime(vol, t); g.gain.exponentialRampToValueAtTime(.001, t + d);
    o.connect(g).connect(ac.destination); o.start(t); o.stop(t + d);
  } catch (e) {}
}

// --- game state
let score, lives, difficulty, state, timer, objects, best = 0;
try { best = +localStorage.getItem('CoinCatcher_HighScore') || 0; } catch (e) {}
const player = { x: 0, y: -halfH + 1, w: 2, h: .4 };
function start() { score = 0; lives = 3; difficulty = 0; state = 'play'; timer = 0; objects = []; player.x = 0; }
start();

function spawn() {
  const x = (Math.random() * 2 - 1) * (halfW - .5);
  const bomb = Math.random() < Math.min(.45, .2 + difficulty * .05);
  objects.push({ x, y: halfH + 1, bomb, speed: 3 + Math.random() * 2 + difficulty * 1.5, rot: 0 });
}

function update(dt) {
  if (state !== 'play') return;
  difficulty += dt * .05;
  // player: keyboard first, otherwise follow the pointer
  let h = 0;
  if (keys.has('a') || keys.has('arrowleft')) h -= 1;
  if (keys.has('d') || keys.has('arrowright')) h += 1;
  if (h) player.x += h * 10 * dt;
  else if (pointerDown) { const d = pointerX - player.x, s = 20 * dt; player.x += Math.abs(d) <= s ? d : Math.sign(d) * s; }
  const lim = halfW - player.w / 2; player.x = Math.max(-lim, Math.min(lim, player.x));
  // spawner
  timer -= dt;
  if (timer <= 0) { timer = Math.max(.3, 1 - difficulty * .4); spawn(); }
  // falling objects
  for (const o of objects) {
    o.y -= o.speed * dt; if (o.bomb) o.rot += Math.PI / 2 * dt;
    const r = .35;
    if (Math.abs(o.x - player.x) < player.w / 2 + r && Math.abs(o.y - player.y) < player.h / 2 + r) {
      o.dead = true;
      if (o.bomb) { lives--; beep(110, .35, 'sawtooth', .2, 40); if (lives <= 0) { lives = 0; state = 'over'; beep(220, .6, 'triangle', .2, 55); } }
      else { score += 10; beep(880, .08, 'square', .1); beep(1320, .1, 'square', .08); if (score > best) { best = score; try { localStorage.setItem('CoinCatcher_HighScore', best); } catch (e) {} } }
    }
    if (o.y < -halfH - 1) o.dead = true;
  }
  objects = objects.filter(o => !o.dead);
}

const sx = x => W / 2 + x * PPU, sy = y => H / 2 - y * PPU;
function draw() {
  ctx.fillStyle = 'rgb(20,26,46)'; ctx.fillRect(0, 0, W, H);
  // paddle
  ctx.fillStyle = 'rgb(77,204,255)';
  ctx.fillRect(sx(player.x - player.w / 2), sy(player.y + player.h / 2), player.w * PPU, player.h * PPU);
  // coins and bombs
  for (const o of objects) {
    ctx.save(); ctx.translate(sx(o.x), sy(o.y)); ctx.rotate(-o.rot);
    ctx.fillStyle = o.bomb ? 'rgb(230,51,51)' : 'rgb(255,217,26)';
    ctx.beginPath(); ctx.arc(0, 0, .35 * PPU, 0, Math.PI * 2); ctx.fill();
    if (o.bomb) { ctx.fillStyle = '#2a0b0b'; ctx.fillRect(-3, -.35 * PPU - 8, 6, 10); }
    else { ctx.fillStyle = 'rgba(255,255,255,.45)'; ctx.fillRect(-3, -14, 6, 28); }
    ctx.restore();
  }
  // HUD
  ctx.fillStyle = '#fff'; ctx.font = '24px system-ui,sans-serif'; ctx.textBaseline = 'top';
  ctx.textAlign = 'left'; ctx.fillText('Score: ' + score, 15, 10); ctx.fillText('Best: ' + best, 15, 45);
  ctx.textAlign = 'right'; ctx.fillText('Lives: ' + lives, W - 15, 10);
  if (state === 'over') {
    ctx.fillStyle = 'rgba(0,0,0,.45)'; ctx.fillRect(0, 0, W, H);
    ctx.fillStyle = '#fff'; ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
    ctx.font = 'bold 48px system-ui,sans-serif'; ctx.fillText('GAME OVER', W / 2, H / 2 - 45);
    ctx.font = '24px system-ui,sans-serif'; ctx.fillText('Final score: ' + score, W / 2, H / 2 + 10);
    ctx.fillText('Press R / Space / Click to restart', W / 2, H / 2 + 50);
  }
}

let last = performance.now();
function frame(t) { const dt = Math.min(.05, (t - last) / 1000); last = t; update(dt); draw(); requestAnimationFrame(frame); }
requestAnimationFrame(frame);
})();

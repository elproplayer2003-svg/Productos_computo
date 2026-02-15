window.PC = (() => {
  function qs(sel){ return document.querySelector(sel); }

  function initMovingTitle(){
    const el = qs('#movingTitle');
    if(!el) return;

    let dir = 1;
    let x = 0;
    const max = () => Math.max(0, Math.min(220, (window.innerWidth * 0.35)));

    let isDown = false;
    let startX = 0;
    let baseX = 0;

    el.addEventListener('mousedown', (e) => {
      isDown = true;
      startX = e.clientX;
      baseX = x;
      el.style.transition = 'none';
    });

    window.addEventListener('mouseup', () => {
      if(!isDown) return;
      isDown = false;
      el.style.transition = '';
    });

    window.addEventListener('mousemove', (e) => {
      if(!isDown) return;
      const dx = e.clientX - startX;
      x = Math.max(0, Math.min(max(), baseX + dx));
      el.style.transform = `translateX(${x}px)`;
    });

    function tick(){
      if(!isDown){
        x += dir * 0.55;
        if(x >= max()){ x = max(); dir = -1; }
        if(x <= 0){ x = 0; dir = 1; }
        el.style.transform = `translateX(${x}px)`;
      }
      requestAnimationFrame(tick);
    }
    tick();
  }

  function initSalesSummary(){
    const sel = qs('#productId');
    const qty = qs('#quantity');
    const stock = qs('#sumStock');
    const price = qs('#sumPrice');
    const total = qs('#sumTotal');
    if(!sel || !qty) return;

    function update(){
      const opt = sel.options[sel.selectedIndex];
      if(!opt || !opt.dataset) {
        stock.textContent = '—';
        price.textContent = '—';
        total.textContent = '—';
        return;
      }
      const s = parseInt(opt.dataset.stock || '0', 10);
      const p = parseFloat(opt.dataset.price || '0');
      const q = parseInt(qty.value || '0', 10);
      stock.textContent = isFinite(s) ? String(s) : '—';
      price.textContent = isFinite(p) ? '$' + p.toFixed(2) : '—';
      total.textContent = (isFinite(p) && isFinite(q)) ? '$' + (p*q).toFixed(2) : '—';
    }

    sel.addEventListener('change', update);
    qty.addEventListener('input', update);
    update();
  }

  document.addEventListener('DOMContentLoaded', () => {
    initMovingTitle();
  });

  return { initSalesSummary };
})();

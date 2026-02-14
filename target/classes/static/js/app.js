(() => {
  // Movible + animación del título
  const brand = document.getElementById('brand');
  if (brand) {
    const wrap = brand.parentElement;
    let dragging = false;
    let startX = 0;
    let startLeft = 0;
    let raf = null;
    let t0 = performance.now();
    let pausedUntil = 0;

    const clamp = (v, min, max) => Math.max(min, Math.min(max, v));

    const getMaxLeft = () => Math.max(0, (wrap?.clientWidth || 0) - brand.offsetWidth);

    const setLeft = (px) => {
      const max = getMaxLeft();
      brand.style.left = clamp(px, 0, max) + 'px';
    };

    const tick = (now) => {
      raf = requestAnimationFrame(tick);
      if (dragging) return;
      if (now < pausedUntil) return;

      const max = getMaxLeft();
      const speed = 0.0011; // ajusta aquí
      const phase = (now - t0) * speed;
      // ping-pong 0..1
      const x = 0.5 + 0.5 * Math.sin(phase * Math.PI * 2);
      setLeft(x * max);
    };

    const onDown = (e) => {
      dragging = true;
      pausedUntil = performance.now() + 1200;
      const rect = brand.getBoundingClientRect();
      startX = (e.touches ? e.touches[0].clientX : e.clientX);
      startLeft = rect.left - wrap.getBoundingClientRect().left;
      brand.style.transition = 'none';
    };

    const onMove = (e) => {
      if (!dragging) return;
      const x = (e.touches ? e.touches[0].clientX : e.clientX);
      const dx = x - startX;
      setLeft(startLeft + dx);
    };

    const onUp = () => {
      if (!dragging) return;
      dragging = false;
      brand.style.transition = '';
      pausedUntil = performance.now() + 900;
    };

    brand.addEventListener('mousedown', onDown);
    window.addEventListener('mousemove', onMove);
    window.addEventListener('mouseup', onUp);

    brand.addEventListener('touchstart', onDown, { passive: true });
    window.addEventListener('touchmove', onMove, { passive: true });
    window.addEventListener('touchend', onUp);

    // inicial
    brand.style.left = '0px';
    raf = requestAnimationFrame(tick);
  }

  // Ventas: resumen (stock/price/total)
  const productSel = document.getElementById('productId');
  const qty = document.getElementById('quantity');
  const stockView = document.getElementById('stockView');
  const priceView = document.getElementById('priceView');
  const totalView = document.getElementById('totalView');

  const money = (n) => {
    if (n === null || n === undefined || n === '' || Number.isNaN(Number(n))) return '—';
    try {
      return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(Number(n));
    } catch {
      return '$' + Number(n).toFixed(2);
    }
  };

  const updateSummary = () => {
    if (!productSel || !qty) return;
    const opt = productSel.options[productSel.selectedIndex];
    if (!opt || !opt.dataset) {
      if (stockView) stockView.textContent = '—';
      if (priceView) priceView.textContent = '—';
      if (totalView) totalView.textContent = '—';
      return;
    }
    const stock = opt.dataset.stock;
    const price = opt.dataset.price;
    const q = Number(qty.value || 0);

    if (stockView) stockView.textContent = stock ?? '—';
    if (priceView) priceView.textContent = money(price);

    const total = q > 0 ? Number(price) * q : NaN;
    if (totalView) totalView.textContent = money(total);

    // hint visual si excede stock
    if (q > 0 && stock !== undefined && stock !== null && stock !== '') {
      const s = Number(stock);
      if (!Number.isNaN(s) && q > s) {
        qty.style.borderColor = 'rgba(255,77,109,.55)';
      } else {
        qty.style.borderColor = '';
      }
    }
  };

  if (productSel) productSel.addEventListener('change', updateSummary);
  if (qty) qty.addEventListener('input', updateSummary);
  updateSummary();
})();

import { Injectable } from '@angular/core';

export interface StampanjeMeta {
  nazivTurnira: string;
  datum?: string;
  lokacija?: string;
  tipKategorije: string;
  nazivKategorije: string;
  brojTakmicara: number;
}

@Injectable({ providedIn: 'root' })
export class StampanjeService {
  async stampaj(element: HTMLElement, meta: StampanjeMeta): Promise<void> {
    const wrapper = document.createElement('div');
    // inline-block so the wrapper grows to its content's natural width — wide two-leg
    // brackets would otherwise be clipped at the fixed 297mm A4 width. jsPDF then
    // aspect-fits the captured canvas onto the page.
    wrapper.style.cssText = 'font-family: Segoe UI, sans-serif; padding: 20px; background: white; color: #111; position: absolute; top: 0; left: 0; display: inline-block; min-width: 297mm; z-index: 99999; overflow: visible;';

    // Override dark theme variables so bracket renders with light colors
    const svetlePromenljive: Record<string, string> = {
      '--bg-primary': '#ffffff',
      '--bg-secondary': '#f5f5f5',
      '--bg-tertiary': '#eeeeee',
      '--text-primary': '#111111',
      '--text-secondary': '#333333',
      '--text-disabled': '#666666',
      '--border-color': '#cccccc',
      '--border-light': '#e0e0e0',
      '--accent-gold': '#b8860b',
      '--primary-red': '#c41e3a',
      '--primary-red-light': '#e63946',
    };
    for (const [ime, vrednost] of Object.entries(svetlePromenljive)) {
      wrapper.style.setProperty(ime, vrednost);
    }

    const datumStampe = new Date().toLocaleDateString('sr-RS');

    // Header section with red bottom border
    const zaglavlje = document.createElement('div');
    zaglavlje.style.cssText = 'border-bottom:3px solid #e63946;padding-bottom:12px;margin-bottom:16px;';

    const naslov = document.createElement('h1');
    naslov.style.cssText = 'margin:0 0 6px;font-size:20px;color:#111;';
    naslov.textContent = meta.nazivTurnira;
    zaglavlje.appendChild(naslov);

    const metaDelovi: string[] = [];
    if (meta.datum) metaDelovi.push(`📅 ${meta.datum}`);
    if (meta.lokacija) metaDelovi.push(`📍 ${meta.lokacija}`);
    metaDelovi.push(`🖨 Odštampano: ${datumStampe}`);

    const podNaslov = document.createElement('div');
    podNaslov.style.cssText = 'font-size:12px;color:#555;';
    podNaslov.textContent = metaDelovi.join('   ');
    zaglavlje.appendChild(podNaslov);

    wrapper.appendChild(zaglavlje);

    // Category row
    const kategorijRed = document.createElement('div');
    kategorijRed.style.cssText = 'display:flex;align-items:center;gap:10px;margin-bottom:16px;';

    const bedz = document.createElement('span');
    bedz.style.cssText = 'background:#e63946;color:#fff;font-size:11px;font-weight:700;padding:2px 10px;border-radius:20px;text-transform:uppercase;';
    bedz.textContent = meta.tipKategorije;
    kategorijRed.appendChild(bedz);

    const nazivKatSpan = document.createElement('span');
    nazivKatSpan.style.cssText = 'font-size:15px;font-weight:600;color:#222;';
    nazivKatSpan.textContent = meta.nazivKategorije;
    kategorijRed.appendChild(nazivKatSpan);

    const brojSpan = document.createElement('span');
    brojSpan.style.cssText = 'font-size:12px;color:#888;margin-left:auto;';
    brojSpan.textContent = `${meta.brojTakmicara} takmičara`;
    kategorijRed.appendChild(brojSpan);

    wrapper.appendChild(kategorijRed);

    const klon = element.cloneNode(true) as HTMLElement;
    wrapper.appendChild(klon);

    // The bracket CSS uses rgba(255,255,255,0.x) for borders, dividers and connector
    // lines so they show up on the dark theme; on a white print background they vanish.
    // Inject a scoped override that paints them in dark ink so PDF output is readable.
    const stilZaStampu = document.createElement('style');
    stilZaStampu.textContent = `
      .stampanje-omotac .match-card { border-color: #999 !important; background: #fff !important; }
      .stampanje-omotac .match-divider { background: #ccc !important; }
      .stampanje-omotac .match-pair:not(.no-connector) .match-card::after,
      .stampanje-omotac .match-pair:not(.no-connector)::after,
      .stampanje-omotac .single-bracket .round-col:not(.first-round) .match-card::before {
        background: #555 !important;
      }
      .stampanje-omotac .round-label { color: #333 !important; border-bottom-color: #ccc !important; }
      .stampanje-omotac .slot-name { color: #111 !important; }
      .stampanje-omotac .slot-klub { color: #444 !important; }
      .stampanje-omotac .match-slot.pobednik { background: #fff6d8 !important; border-left-color: #b8860b !important; }
      .stampanje-omotac .match-slot.gubitnik { opacity: 0.6 !important; }
      .stampanje-omotac .bracket-wrapper { overflow: visible !important; }
    `;
    wrapper.appendChild(stilZaStampu);
    wrapper.classList.add('stampanje-omotac');
    document.body.appendChild(wrapper);

    // Wait two paint frames so layout/dimensions are real before html2canvas measures
    // the element. Without this the captured canvas can be 0x0 on the first attempt.
    await new Promise<void>(resolve => requestAnimationFrame(() => requestAnimationFrame(() => resolve())));

    try {
      await this.generisiPdf(wrapper, meta.nazivKategorije);
    } finally {
      document.body.removeChild(wrapper);
    }
  }

  private async generisiPdf(element: HTMLElement, naziv: string): Promise<void> {
    const sanitizovanoIme = naziv.replace(/[/\\:*?"<>|]/g, '-');
    const sirinaPx = Math.ceil(element.getBoundingClientRect().width);
    const visinaPx = Math.ceil(element.getBoundingClientRect().height);

    const { default: html2canvas } = await import('html2canvas');
    const { default: jsPDF } = await import('jspdf');

    const canvas = await html2canvas(element, {
      scale: 2,
      useCORS: true,
      backgroundColor: '#ffffff',
      width: sirinaPx,
      height: visinaPx,
      windowWidth: sirinaPx,
      windowHeight: visinaPx
    });

    const imgData = canvas.toDataURL('image/jpeg', 0.95);

    // Pick orientation based on captured aspect ratio so the bracket fills the page
    // instead of leaving huge margins when content is portrait-shaped on a landscape page.
    const orijentacija: 'portrait' | 'landscape' = canvas.width >= canvas.height ? 'landscape' : 'portrait';
    const pdf = new jsPDF({ unit: 'mm', format: 'a4', orientation: orijentacija });
    const pageW = pdf.internal.pageSize.getWidth();
    const pageH = pdf.internal.pageSize.getHeight();
    const margin = 8;
    const usableW = pageW - margin * 2;
    const usableH = pageH - margin * 2;

    const odnos = canvas.width / canvas.height;
    let renderW = usableW;
    let renderH = usableW / odnos;
    if (renderH > usableH) {
      renderH = usableH;
      renderW = usableH * odnos;
    }
    const offsetX = (pageW - renderW) / 2;
    const offsetY = (pageH - renderH) / 2;

    pdf.addImage(imgData, 'JPEG', offsetX, offsetY, renderW, renderH);

    const blob = pdf.output('blob');
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `${sanitizovanoIme}.pdf`;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    setTimeout(() => URL.revokeObjectURL(url), 1000);
  }
}

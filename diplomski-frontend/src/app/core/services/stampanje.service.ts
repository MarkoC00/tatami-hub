import { Injectable } from '@angular/core';
import html2pdf from 'html2pdf.js';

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
    wrapper.style.cssText = 'font-family: Segoe UI, sans-serif; padding: 20px; color: black; background: white;';
    wrapper.style.position = 'absolute';
    wrapper.style.left = '-9999px';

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
    document.body.appendChild(wrapper);

    try {
      await this.pozoviHtml2pdf(wrapper, meta.nazivKategorije);
    } finally {
      document.body.removeChild(wrapper);
    }
  }

  private pozoviHtml2pdf(element: HTMLElement, naziv: string): Promise<void> {
    const bezbranicaHtml2pdf = naziv.replace(/[/\\:*?"<>|]/g, '-');
    return html2pdf()
      .set({
        margin: 10,
        filename: `${bezbranicaHtml2pdf}.pdf`,
        image: { type: 'jpeg', quality: 0.98 },
        html2canvas: { scale: 2, useCORS: true },
        jsPDF: { unit: 'mm', format: 'a4', orientation: 'landscape' }
      })
      .from(element)
      .save();
  }
}

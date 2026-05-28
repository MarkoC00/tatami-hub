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
    const metaRed = [
      meta.datum ? `📅 ${meta.datum}` : null,
      meta.lokacija ? `📍 ${meta.lokacija}` : null,
      `🖨 Odštampano: ${datumStampe}`
    ].filter(Boolean).join('&nbsp;&nbsp;&nbsp;');

    wrapper.innerHTML = `
      <div style="border-bottom:3px solid #e63946;padding-bottom:12px;margin-bottom:16px;">
        <h1 style="margin:0 0 6px;font-size:20px;color:#111;">${meta.nazivTurnira}</h1>
        <div style="font-size:12px;color:#555;">${metaRed}</div>
      </div>
      <div style="display:flex;align-items:center;gap:10px;margin-bottom:16px;">
        <span style="background:#e63946;color:#fff;font-size:11px;font-weight:700;padding:2px 10px;border-radius:20px;text-transform:uppercase;">${meta.tipKategorije}</span>
        <span style="font-size:15px;font-weight:600;color:#222;">${meta.nazivKategorije}</span>
        <span style="font-size:12px;color:#888;margin-left:auto;">${meta.brojTakmicara} takmičara</span>
      </div>
    `;

    const klon = element.cloneNode(true) as HTMLElement;
    wrapper.appendChild(klon);
    document.body.appendChild(wrapper);

    await this.pozovihHtml2pdf(wrapper, meta.nazivKategorije);

    document.body.removeChild(wrapper);
  }

  private pozovihHtml2pdf(element: HTMLElement, naziv: string): Promise<void> {
    return html2pdf()
      .set({
        margin: 10,
        filename: `${naziv}.pdf`,
        image: { type: 'jpeg', quality: 0.98 },
        html2canvas: { scale: 2, useCORS: true },
        jsPDF: { unit: 'mm', format: 'a4', orientation: 'landscape' }
      })
      .from(element)
      .save();
  }
}

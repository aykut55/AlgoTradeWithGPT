"use strict";
const el = id => document.getElementById(id);
const labels = { Buy: "AL", Sell: "SAT", Mixed: "AL + SAT", Neutral: "Nötr", None: "Eşleşme yok" };
const date = value => value.slice(0, 19).replace("T", " ");
const number = value => value.toLocaleString("tr-TR");
const pageSize = 100;
let runs = [], rows = [], filtered = [], schemas = new Map(), page = 0;
let controller = new AbortController();

function table(id, headings, data) {
    const target = el(id);
    target.replaceChildren();
    const header = target.createTHead().insertRow();
    for (const title of headings) {
        const th = document.createElement("th");
        th.textContent = title;
        header.append(th);
    }
    const body = target.createTBody();
    for (const values of data) {
        const line = body.insertRow();
        for (const value of values) {
            const cell = line.insertCell();
            cell.textContent = value ?? "—";
            if (value === "AL" || value === "SAT") cell.className = value === "AL" ? "up" : "down";
        }
    }
}

function showPage() {
    const start = page * pageSize;
    const slice = filtered.slice(start, start + pageSize);
    const schema = schemas.get(el("alias").value) || (schemas.size === 1 ? schemas.values().next().value : null);
    const headings = ["Sorgu", "Bar", "Tarih ve saat", "Kapanış", "Yön", "Neden",
        schema?.First.Label ?? "Gösterge 1", schema?.Second.Label ?? "Gösterge 2", "Strateji", "Komut"];
    table("details", headings, slice.map(({ Alias, Row }) => {
        const r = Row.Result, columns = schemas.get(Alias);
        const indicator = (key) => (schema ? "" : columns[key].Label + " = ") + r[key].toFixed(4);
        return [Alias, Row.Index, date(Row.Time), Row.Close, labels[r.Direction] ?? r.Direction,
            r.Reason, indicator("First"), indicator("Second"), Row.StrategySignal, Row.AppliedCommand];
    }));
    el("prev").disabled = !page;
    el("next").disabled = start + pageSize >= filtered.length;
    el("count").textContent = slice.length
        ? number(start + 1) + "–" + number(start + slice.length) + " / " + number(filtered.length)
        : "Eşleşme yok";
}

function filter() {
    const alias = el("alias").value, direction = el("direction").value;
    const from = el("from").value, to = el("to").value;
    filtered = rows.filter(({ Alias, Row }) => (!alias || alias === Alias) &&
        (!direction || direction === Row.Result.Direction) &&
        (!from || Row.Time.slice(0, 10) >= from) && (!to || Row.Time.slice(0, 10) <= to));
    page = 0;
    showPage();
}

function describe(row) {
    return row ? date(row.Time) + " · " + (row.Result.Ready ? labels[row.Result.Direction] : "Hazır değil") : "—";
}

async function loadRun() {
    controller.abort();
    controller = new AbortController();
    const { signal } = controller;
    const run = runs.find(r => r.id === el("runs").value);
    el("report").hidden = true;
    el("bar").style.width = "0";
    rows = filtered = [];
    if (!run) {
        el("notice").textContent = "Bu seçim için tamamlanmış sorgu bulunamadı.";
        return;
    }
    const summary = run.summary, results = summary.Results;
    const total = results.reduce((sum, r) => sum + r.Matches, 0);
    el("title").textContent = summary.SymbolName + " · Periyot " + summary.SymbolPeriod + " · " + summary.RunId;
    table("overview", ["Sorgu", "Bar", "Hazır", "Eşleşme", "Oran", "İlk eşleşme", "Son eşleşme", "Geçen bar", "Son bar"],
        results.map(r => [r.Alias, number(r.Bars), number(r.ReadyBars), number(r.Matches),
            r.MatchPercent == null ? "—" : "%" + r.MatchPercent.toFixed(2), describe(r.FirstMatch),
            describe(r.LastMatch), r.BarsSinceMatch, describe(r.LastBar)]));
    schemas = new Map(results.map(r => [r.Alias, r.Schema]));
    el("alias").replaceChildren(new Option("Tüm sorgular", ""), ...results.map(r => new Option(r.Alias, r.Alias)));
    el("direction").replaceChildren(new Option("Tüm yönler", ""),
        ...Object.entries(labels).filter(([key]) => key !== "None").map(([key, text]) => new Option(text, key)));
    el("filters").reset();
    el("report").hidden = false;
    el("filters").hidden = true;
    el("notice").textContent = "Eşleşmeler okunuyor…";
    filter();
    try {
        const response = await fetch("/query-report/matches?id=" + encodeURIComponent(run.id), { signal });
        if (!response.ok) throw new Error("Koşum değişmiş olabilir.");
        const reader = response.body.pipeThrough(new TextDecoderStream()).getReader();
        const loaded = [];
        let tail = "";
        while (true) {
            const { value, done } = await reader.read();
            if (signal.aborted) return;
            const lines = (tail + (value ?? "")).split("\n");
            tail = done ? "" : lines.pop();
            for (const line of lines) if (line.trim()) loaded.push(JSON.parse(line));
            el("bar").style.width = (total ? 100 * loaded.length / total : 100) + "%";
            if (done) break;
        }
        if (loaded.length !== total) throw new Error("Eşleşme sayısı özetle uyuşmuyor.");
        rows = loaded;
        el("notice").textContent = number(total) + " eşleşme okundu.";
        el("filters").hidden = false;
        filter();
    } catch (error) {
        if (!signal.aborted) el("notice").textContent = "Rapor okunamadı. " + error.message + " Yenileyin.";
    }
}

function choose() {
    const kind = el("kind").value;
    el("runs").replaceChildren(...runs.filter(r => !kind || r.kind === kind).map(r =>
        new Option([r.kind === "single" ? "Tekli" : "Çoklu", r.folder === "Current" ? "Güncel" : "Arşiv",
            date(r.started), r.summary.SymbolName, r.summary.SymbolPeriod].join(" · "), r.id)));
    loadRun();
}

async function refresh() {
    controller.abort();
    el("refresh").disabled = true;
    el("kind").disabled = true;
    el("runs").disabled = true;
    try {
        const response = await fetch("/query-report/runs");
        if (!response.ok) throw new Error();
        runs = await response.json();
        choose();
    } catch {
        el("notice").textContent = "Koşum listesi okunamadı. Yenileyin.";
    } finally {
        el("refresh").disabled = el("kind").disabled = el("runs").disabled = false;
    }
}

el("refresh").onclick = refresh;
el("kind").onchange = choose;
el("runs").onchange = loadRun;
el("filters").onchange = filter;
el("filters").onsubmit = e => e.preventDefault();
el("clear").onclick = () => { el("filters").reset(); filter(); };
el("prev").onclick = () => { page--; showPage(); };
el("next").onclick = () => { page++; showPage(); };
refresh();

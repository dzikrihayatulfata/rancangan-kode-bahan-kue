// Encapsulation menggunakan Object State agar tidak mengotori global scope
const WizardApp = {
    idCounter: 1,
    totalInput: 0,
    nodesById: {},
    pendingStack: [],
    currentId: null,
    currentStep: null,

    init() {
        this.resetSemua();
    },

    resetSemua() {
        this.idCounter = 1;
        this.totalInput = 0;
        this.nodesById = { 1: { id: 1, parentId: null, nama: null, children: [], harga: null, order: null } };
        this.pendingStack = [1];
        this.currentId = null;
        this.currentStep = null;

        document.getElementById('hasil-tree').innerHTML = '';
        const jsonArea = document.getElementById('hasil-json');
        if (jsonArea) jsonArea.style.display = 'none';

        const reminderPanel = document.getElementById('reminder-panel');
        if (reminderPanel) reminderPanel.innerHTML = '';

        this.startNext();
    },

    breadcrumbFor(id) {
        const chain = [];
        let pid = this.nodesById[id].parentId;
        while (pid !== null) {
            const p = this.nodesById[pid];
            chain.unshift(p.nama);
            pid = p.parentId;
        }
        return chain;
    },

    startNext() {
        if (this.currentId === null) {
            if (this.pendingStack.length === 0) {
                this.renderDone();
                return;
            }
            this.currentId = this.pendingStack.pop();
            this.currentStep = 'name';
            if (this.nodesById[this.currentId].order === null) {
                this.totalInput++;
                this.nodesById[this.currentId].order = this.totalInput;
            }
        }
        this.renderStep();
    },

    renderStep() {
        const node = this.nodesById[this.currentId];
        const crumbs = this.breadcrumbFor(this.currentId);
        const crumbText = crumbs.length ? crumbs.join(' > ') + ' > ' : '';
        const wizard = document.getElementById('wizard');

        // Menggunakan ES6 Template Literals (Lebih bersih tanpa operator +)
        if (this.currentStep === 'name') {
            wizard.innerHTML = `
                <div class="step-card">
                    <div class="crumb">${crumbText}<span class="current">Input Kategori ke-${node.order}</span></div>
                    <label for="input-val">Nama Kategori / Sub-Kategori</label>
                    <input type="text" id="input-val" placeholder="misal: Tepung Terigu">
                    <div class="error-msg" id="error-msg"></div>
                    <button class="btn" onclick="WizardApp.submitName()">Lanjut</button>
                </div>`;
            document.getElementById('input-val').focus();
        }
        else if (this.currentStep === 'count') {
            wizard.innerHTML = `
                <div class="step-card">
                    <div class="crumb">${crumbText}<span class="current">${this.escapeHtml(node.nama)}</span></div>
                    <label for="input-val">Apakah Kategori "${this.escapeHtml(node.nama)}" memiliki sub-kategori lagi? Berapa jumlahnya? (Isi 0 jika tidak ada)</label>
                    <input type="number" id="input-val" min="0" value="0">
                    <div class="error-msg" id="error-msg"></div>
                    <button class="btn" onclick="WizardApp.submitCount()">Lanjut</button>
                </div>`;
        }
        else if (this.currentStep === 'price') {
            wizard.innerHTML = `
                <div class="step-card leaf">
                    <div class="crumb">${crumbText}<span class="current">${this.escapeHtml(node.nama)}</span></div>
                    <label for="input-val">"${this.escapeHtml(node.nama)}" dideteksi sebagai Produk Akhir. Masukkan harga jualnya (Rp):</label>
                    <input type="number" id="input-val" min="0" value="0">
                    <div class="error-msg" id="error-msg"></div>
                    <button class="btn" onclick="WizardApp.submitHarga()">Simpan & Selesai Cabang</button>
                </div>`;
            document.getElementById('input-val').focus();
        }

        // Tampilkan/perbarui panel pengingat data yang sudah diisi sejauh ini
        this.renderReminder();
    },

    showError(msg) {
        document.getElementById('error-msg').textContent = msg;
    },

    submitName() {
        const val = document.getElementById('input-val').value.trim();
        if (!val) { this.showError('Nama kategori tidak boleh kosong'); return; }
        this.nodesById[this.currentId].nama = val;
        this.currentStep = 'count';
        this.renderStep();
    },

    submitCount() {
        const raw = document.getElementById('input-val').value;
        const val = parseInt(raw);
        const count = (isNaN(val) || val < 0) ? 0 : val;

        if (count === 0) {
            this.currentStep = 'price';
            this.renderStep();
            return;
        }

        const node = this.nodesById[this.currentId];
        const childIds = [];
        for (let i = 0; i < count; i++) {
            this.idCounter++;
            const cid = this.idCounter;
            this.nodesById[cid] = { id: cid, parentId: this.currentId, nama: null, children: [], harga: null, order: null };
            node.children.push(cid);
            childIds.push(cid);
        }
        for (let i = childIds.length - 1; i >= 0; i--) this.pendingStack.push(childIds[i]);

        this.currentId = null;
        this.startNext();
    },

    submitHarga() {
        const raw = document.getElementById('input-val').value;
        const val = parseFloat(raw);
        this.nodesById[this.currentId].harga = (isNaN(val) || val < 0) ? 0 : val;
        this.currentId = null;
        this.startNext();
    },

    renderDone() {
        document.getElementById('wizard').innerHTML = `
            <div class="step-card done">
                <label style="margin:0; color: #2b6cb0;">Selesai! Seluruh struktur pohon kategori berhasil dipetakan.</label>
            </div>`;

        document.getElementById('hasil-tree').innerHTML = '<h3>Pratinjau Struktur:</h3>' + this.buildTreeHtml(1, true);

        const area = document.getElementById('hasil-json');
        if (area) {
            area.style.display = 'block';
            const plainTree = this.buildPlainTree(1);
            area.value = JSON.stringify(plainTree, null, 2);

            // Panggil fungsi kirim data ke C# Controller Anda
            this.kirimKeBackend(plainTree);
        }

        // Kategori sudah final, panel pengingat tidak perlu tampil lagi
        const reminderPanel = document.getElementById('reminder-panel');
        if (reminderPanel) reminderPanel.innerHTML = '';
    },

    buildPlainTree(id) {
        const n = this.nodesById[id];
        return {
            nama: n.nama,
            harga: n.harga,
            subKategori: n.children.map(cid => this.buildPlainTree(cid))
        };
    },

    buildTreeHtml(id, isRoot) {
        const n = this.nodesById[id];
        let html = `<ul class="tree ${isRoot ? 'root' : ''}"><li class="node"><span class="nama">${this.escapeHtml(n.nama)}</span>`;
        if (n.children.length === 0) {
            html += ` <span class="kosong">(Produk, Harga: Rp ${Number(n.harga || 0).toLocaleString('id-ID')})</span>`;
        } else {
            for (const cid of n.children) html += this.buildTreeHtml(cid, false);
        }
        html += '</li></ul>';
        return html;
    },

    // Bangun HTML pratinjau data yang sudah diisi sejauh ini,
    // termasuk cabang yang belum selesai (ditandai "sedang diisi...")
    buildPreviewHtml(id) {
        const n = this.nodesById[id];
        if (!n || n.nama === null) return '';

        let html = `<li class="node"><span class="nama">${this.escapeHtml(n.nama)}</span>`;

        if (n.harga !== null) {
            html += ` <span class="kosong">(Rp ${Number(n.harga).toLocaleString('id-ID')})</span>`;
        } else if (n.children.length > 0) {
            const childHtml = n.children.map(cid => this.buildPreviewHtml(cid)).join('');
            if (childHtml) html += `<ul class="tree">${childHtml}</ul>`;
        } else if (id === this.currentId) {
            html += ` <span class="kosong">(sedang diisi...)</span>`;
        }

        html += '</li>';
        return html;
    },

    // Render ulang panel pengingat setiap kali pindah ke pertanyaan berikutnya
    renderReminder() {
        const panel = document.getElementById('reminder-panel');
        if (!panel) return;

        if (this.nodesById[1].nama === null) {
            panel.innerHTML = '';
            return;
        }

        panel.innerHTML = '<h4 style="margin:0 0 6px;font-size:13px;color:#718096;">Data yang sudah diisi sejauh ini:</h4>'
            + '<ul class="tree root">' + this.buildPreviewHtml(1) + '</ul>';
    },

    escapeHtml(str) {
        const div = document.createElement('div');
        div.textContent = str;
        return div.innerHTML;
    },

    kirimKeBackend(plainTree) {
        // Integrasi AJAX fetch ke ASP.NET MVC Controller Anda
        fetch('/Category/SaveWizardTree', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(plainTree)
        })
        .then(res => {
            if (!res.ok) throw new Error('Gagal menyimpan struktur ke server');
            return res.json();
        })
        .then(data => {
            alert(data.message);
        })
        .catch(err => {
            console.error(err);
            alert('Terjadi kesalahan saat memproses data ke database.');
        });
    }
};

// Jalankan saat dokumen selesai dimuat
document.addEventListener("DOMContentLoaded", () => {
    WizardApp.init();
});
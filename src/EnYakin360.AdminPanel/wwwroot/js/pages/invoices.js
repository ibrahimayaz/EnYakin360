function invoicePage() {
    return {
        search: '',
        showDetail: false, detail: null,
        filterRow(fields, q) {
            if (!q) return true;
            const t = q.toLowerCase();
            return fields.some(f => f && f.toLowerCase().includes(t));
        },
        fmt(v) {
            return new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY', minimumFractionDigits: 2 }).format(v);
        },
        async openDetail(id) {
            const res = await fetch('/Invoices/Get?id=' + id);
            const json = await res.json();
            if (json.success) { this.detail = json.data; this.showDetail = true; }
            else { Toast.fire({ icon: 'error', title: json.message }); }
        }
    };
}

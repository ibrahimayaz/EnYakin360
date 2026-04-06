function listingPage() {
    return {
        searchText: '', filterStatus: '', filterType: '',
        detailModal: false, detail: {},
        filterRow(title, category, status, requestType) {
            const s = this.searchText.toLowerCase();
            if (s && !title.toLowerCase().includes(s) && !category.toLowerCase().includes(s)) return false;
            if (this.filterStatus && status !== this.filterStatus) return false;
            if (this.filterType && requestType !== this.filterType) return false;
            return true;
        },
        async showDetail(id) {
            const res = await fetch(`/Listings/Get?id=${id}`);
            const d = await res.json();
            if (d.success) { this.detail = d.data; this.detailModal = true; }
            else { Toast.fire({ icon: 'error', title: d.message }); }
        },
        cancelListing(id) {
            Swal.fire({ title: 'Bu ilanı iptal etmek istiyor musunuz?', icon: 'warning', showCancelButton: true, confirmButtonColor: '#f43f5e', confirmButtonText: 'İptal Et', cancelButtonText: 'Vazgeç', reverseButtons: true
            }).then(async (r) => {
                if (r.isConfirmed) {
                    const data = await submitForm('/Listings/Cancel', { id });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

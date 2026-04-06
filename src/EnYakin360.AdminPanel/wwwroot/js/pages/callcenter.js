function dispatchPage() {
    return {
        searchText: '', filterStatus: '',
        detailModal: false, detail: {},
        filterRow(customer, phone, category, status) {
            const s = this.searchText.toLowerCase();
            if (s && !customer.toLowerCase().includes(s) && !phone.toLowerCase().includes(s) && !category.toLowerCase().includes(s)) return false;
            if (this.filterStatus && status !== this.filterStatus) return false;
            return true;
        },
        async showDetail(id) {
            const res = await fetch(`/CallCenter/Get?id=${id}`);
            const d = await res.json();
            if (d.success) { this.detail = d.data; this.detailModal = true; }
            else { Toast.fire({ icon: 'error', title: d.message }); }
        },
        updateStatus(id) {
            Swal.fire({ title: 'Durum Güncelle', input: 'select', inputOptions: { 'Assigned': 'Atandı', 'Completed': 'Tamamlandı', 'Cancelled': 'İptal Edildi' }, inputPlaceholder: 'Durum seçin', showCancelButton: true, confirmButtonText: 'Güncelle', cancelButtonText: 'İptal', reverseButtons: true, inputValidator: v => !v && 'Bir durum seçmelisiniz.'
            }).then(async (r) => {
                if (r.isConfirmed) {
                    const data = await submitForm('/CallCenter/UpdateStatus', { id, status: r.value });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

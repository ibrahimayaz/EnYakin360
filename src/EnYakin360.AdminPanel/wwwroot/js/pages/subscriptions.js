function subscriptionPage() {
    return {
        search: '', statusFilter: '', periodFilter: '',
        showDetail: false, detail: null,
        filterRow(fields, q) {
            if (!q) return true;
            const t = q.toLowerCase();
            return fields.some(f => f && f.toLowerCase().includes(t));
        },
        async openDetail(id) {
            const res = await fetch('/Subscriptions/Get?id=' + id);
            const json = await res.json();
            if (json.success) { this.detail = json.data; this.showDetail = true; }
            else { Toast.fire({ icon: 'error', title: json.message }); }
        },
        cancelSubscription(id) {
            Swal.fire({
                title: 'Aboneliği İptal Et',
                text: 'Bu aboneliği iptal etmek istediğinize emin misiniz?',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#dc2626',
                confirmButtonText: 'İptal Et',
                cancelButtonText: 'Vazgeç',
                reverseButtons: true
            }).then(async (result) => {
                if (result.isConfirmed) {
                    const res = await submitForm('/Subscriptions/Cancel', { id });
                    if (res.success) { Toast.fire({ icon: 'success', title: res.message || 'Abonelik iptal edildi.' }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: res.message || 'Bir hata oluştu.' }); }
                }
            });
        }
    };
}

function complaintPage() {
    return {
        searchText: '', filterStatus: '', showDetail: false, detail: null,
        filterRow(ticket, subject, person, status) {
            const s = this.searchText.toLowerCase();
            if (s && !ticket.toLowerCase().includes(s) && !subject.toLowerCase().includes(s) && !person.toLowerCase().includes(s)) return false;
            if (this.filterStatus && status !== this.filterStatus) return false;
            return true;
        },
        async openDetail(id) {
            const res = await fetch(`/Complaints/Get?id=${id}`);
            const data = await res.json();
            if (data.success) { this.detail = data.data; this.showDetail = true; }
        },
        updateStatus(id, status) {
            Swal.fire({
                title: status === 'Resolved' ? 'Şikayeti Çöz' : 'Şikayeti Reddet',
                input: 'textarea', inputLabel: 'Açıklama (opsiyonel)', inputPlaceholder: 'Çözüm notunuz...',
                showCancelButton: true, confirmButtonColor: status === 'Resolved' ? '#22c55e' : '#f43f5e',
                confirmButtonText: status === 'Resolved' ? 'Çöz' : 'Reddet', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (result) => {
                if (result.isConfirmed) {
                    const data = await submitForm('/Complaints/UpdateStatus', { id, status, resolution: result.value || '' });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

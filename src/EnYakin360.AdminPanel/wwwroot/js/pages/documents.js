function docPage() {
    return {
        searchText: '', filterStatus: '',
        filterRow(provider, docType, status) {
            const s = this.searchText.toLowerCase();
            if (s && !provider.toLowerCase().includes(s) && !docType.toLowerCase().includes(s)) return false;
            if (this.filterStatus && status !== this.filterStatus) return false;
            return true;
        },
        approveDoc(id) {
            Swal.fire({ title: 'Belgeyi onaylamak istiyor musunuz?', icon: 'question', showCancelButton: true, confirmButtonColor: '#22c55e', confirmButtonText: 'Onayla', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (r) => {
                if (r.isConfirmed) {
                    const data = await submitForm('/Documents/Approve', { id });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        },
        rejectDoc(id) {
            Swal.fire({ title: 'Belgeyi Reddet', input: 'textarea', inputLabel: 'Red sebebi', inputPlaceholder: 'Red sebebini yazın...', inputValidator: v => !v && 'Red sebebi zorunludur.', showCancelButton: true, confirmButtonColor: '#f43f5e', confirmButtonText: 'Reddet', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (r) => {
                if (r.isConfirmed) {
                    const data = await submitForm('/Documents/Reject', { id, reason: r.value });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

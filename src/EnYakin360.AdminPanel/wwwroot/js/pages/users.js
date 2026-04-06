function userPage() {
    return {
        searchText: '', filterType: '', filterActive: '',
        detailModal: false, detail: {},
        filterRow(name, phone, email, type, active) {
            const s = this.searchText.toLowerCase();
            if (s && !name.toLowerCase().includes(s) && !phone.toLowerCase().includes(s) && !email.toLowerCase().includes(s)) return false;
            if (this.filterType && type !== this.filterType) return false;
            if (this.filterActive !== '' && active !== this.filterActive) return false;
            return true;
        },
        async showDetail(id) {
            const res = await fetch(`/Users/Get?id=${id}`);
            const d = await res.json();
            if (d.success) { this.detail = d.data; this.detailModal = true; }
            else { Toast.fire({ icon: 'error', title: d.message }); }
        },
        toggleActive(id, isActive) {
            const action = isActive ? 'pasif' : 'aktif';
            Swal.fire({ title: `Kullanıcıyı ${action} yapmak istiyor musunuz?`, icon: 'question', showCancelButton: true, confirmButtonText: 'Evet', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (r) => {
                if (r.isConfirmed) {
                    const data = await submitForm('/Users/ToggleActive', { id });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

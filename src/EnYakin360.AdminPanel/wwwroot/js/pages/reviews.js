function reviewPage() {
    return {
        searchText: '', filterRating: '', filterRole: '',
        detailModal: false, detail: {},
        filterRow(reviewer, target, role, rating) {
            const s = this.searchText.toLowerCase();
            if (s && !reviewer.toLowerCase().includes(s) && !target.toLowerCase().includes(s)) return false;
            if (this.filterRating && rating !== this.filterRating) return false;
            if (this.filterRole && role !== this.filterRole) return false;
            return true;
        },
        async showDetail(id) {
            const res = await fetch(`/Reviews/Get?id=${id}`);
            const d = await res.json();
            if (d.success) { this.detail = d.data; this.detailModal = true; }
            else { Toast.fire({ icon: 'error', title: d.message }); }
        },
        deleteReview(id) {
            Swal.fire({
                title: 'Silmek istediğinize emin misiniz?',
                text: 'Bu değerlendirme kalıcı olarak silinecektir.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#f43f5e',
                cancelButtonColor: '#6b7280',
                confirmButtonText: 'Evet, Sil',
                cancelButtonText: 'İptal',
                reverseButtons: true
            }).then(async (result) => {
                if (result.isConfirmed) {
                    const data = await submitForm('/Reviews/Delete', { id });
                    if (data.success) {
                        Toast.fire({ icon: 'success', title: data.message || 'Başarıyla silindi.' });
                        setTimeout(() => location.reload(), 1000);
                    } else {
                        Toast.fire({ icon: 'error', title: data.message || 'Bir hata oluştu.' });
                    }
                }
            });
        }
    };
}

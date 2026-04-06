function discountPage() {
    return {
        showModal: false, isEdit: false, saving: false,
        searchText: '', filterStatus: '', filterType: '',
        form: { id: '', code: '', discountType: 'Percentage', discountValue: 0, validFrom: '', validUntil: '', maxUsageCount: 100, minimumOrderAmount: 0, isActive: true },
        filterRow(code, type, status) {
            const s = this.searchText.toLowerCase();
            if (s && !code.toLowerCase().includes(s)) return false;
            if (this.filterStatus && status !== this.filterStatus) return false;
            if (this.filterType && type !== this.filterType) return false;
            return true;
        },
        openCreate() {
            this.isEdit = false;
            this.form = { id: '', code: '', discountType: 'Percentage', discountValue: 0, validFrom: '', validUntil: '', maxUsageCount: 100, minimumOrderAmount: 0, isActive: true };
            this.showModal = true;
        },
        async openEdit(id) {
            const res = await fetch(`/DiscountCodes/Get?id=${id}`);
            const data = await res.json();
            if (data.success) {
                this.isEdit = true;
                this.form = { id: data.data.id, code: data.data.code, discountType: data.data.discountType, discountValue: data.data.discountValue, validFrom: data.data.validFrom?.split('T')[0] || '', validUntil: data.data.validUntil?.split('T')[0] || '', maxUsageCount: data.data.maxUsageCount, minimumOrderAmount: data.data.minimumOrderAmount || 0, isActive: data.data.isActive };
                this.showModal = true;
            }
        },
        async save() {
            if (!this.form.code.trim()) { Toast.fire({ icon: 'warning', title: 'Kod zorunludur.' }); return; }
            this.saving = true;
            try {
                const url = this.isEdit ? '/DiscountCodes/Edit' : '/DiscountCodes/Create';
                const data = await submitForm(url, this.form);
                if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                else { Toast.fire({ icon: 'error', title: data.message }); }
            } catch { Toast.fire({ icon: 'error', title: 'Bir hata oluştu.' }); }
            this.saving = false;
        },
        deleteItem(id, name) {
            Swal.fire({ title: 'Silmek istediğinize emin misiniz?', html: `<b>${name}</b> kodu silinecektir.`, icon: 'warning', showCancelButton: true, confirmButtonColor: '#f43f5e', cancelButtonColor: '#6b7280', confirmButtonText: 'Evet, Sil', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (result) => {
                if (result.isConfirmed) {
                    const data = await submitForm('/DiscountCodes/Delete', { id });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

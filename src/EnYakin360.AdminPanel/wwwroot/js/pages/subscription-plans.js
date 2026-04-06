function planPage() {
    return {
        showModal: false, isEdit: false, saving: false, searchText: '', filterStatus: '',
        form: { id: '', name: '', slug: '', description: '', monthlyPrice: 0, yearlyPrice: 0, monthlyListingQuota: 10, featuredListingQuota: 0, photoUploadLimit: 5, sortOrder: 0, commissionRate: 0, isPhoneNumberVisible: false, hasStatisticsAccess: false, hasCallCenterAccess: false, isActive: true },
        filterCard(name, isActive) {
            const s = this.searchText.toLowerCase();
            if (s && !name.toLowerCase().includes(s)) return false;
            if (this.filterStatus === 'active' && isActive !== true) return false;
            if (this.filterStatus === 'passive' && isActive !== false) return false;
            return true;
        },
        openCreate() {
            this.isEdit = false;
            this.form = { id: '', name: '', slug: '', description: '', monthlyPrice: 0, yearlyPrice: 0, monthlyListingQuota: 10, featuredListingQuota: 0, photoUploadLimit: 5, sortOrder: 0, commissionRate: 0, isPhoneNumberVisible: false, hasStatisticsAccess: false, hasCallCenterAccess: false, isActive: true };
            this.showModal = true;
        },
        async openEdit(id) {
            const res = await fetch(`/SubscriptionPlans/Get?id=${id}`);
            const d = await res.json();
            if (d.success) {
                this.isEdit = true;
                const p = d.data;
                this.form = { id: p.id, name: p.name, slug: p.slug || '', description: p.description || '', monthlyPrice: p.monthlyPrice, yearlyPrice: p.yearlyPrice, monthlyListingQuota: p.monthlyListingQuota, featuredListingQuota: p.featuredListingQuota, photoUploadLimit: p.photoUploadLimit, sortOrder: p.sortOrder, commissionRate: p.commissionRate, isPhoneNumberVisible: p.isPhoneNumberVisible, hasStatisticsAccess: p.hasStatisticsAccess, hasCallCenterAccess: p.hasCallCenterAccess, isActive: p.isActive };
                this.showModal = true;
            }
        },
        async save() {
            if (!this.form.name.trim()) { Toast.fire({ icon: 'warning', title: 'Plan adı zorunludur.' }); return; }
            this.saving = true;
            try {
                const url = this.isEdit ? '/SubscriptionPlans/Edit' : '/SubscriptionPlans/Create';
                const data = await submitForm(url, this.form);
                if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                else { Toast.fire({ icon: 'error', title: data.message }); }
            } catch { Toast.fire({ icon: 'error', title: 'Bir hata oluştu.' }); }
            this.saving = false;
        },
        deleteItem(id, name) {
            Swal.fire({ title: 'Silmek istediğinize emin misiniz?', html: `<b>${name}</b> planı silinecektir.`, icon: 'warning', showCancelButton: true, confirmButtonColor: '#f43f5e', cancelButtonColor: '#6b7280', confirmButtonText: 'Evet, Sil', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (result) => {
                if (result.isConfirmed) {
                    const data = await submitForm('/SubscriptionPlans/Delete', { id });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

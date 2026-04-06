function categoryPage() {
    return {
        showModal: false,
        isEdit: false,
        saving: false,
        searchText: '',
        filterStatus: '',
        filterEmergency: '',
        form: { id: 0, name: '', slug: '', iconUrl: '', description: '', isEmergency: false, isActive: true, sortOrder: 0 },
        init() {},
        filterRow(name, slug, isActive, isEmergency) {
            const s = this.searchText.toLowerCase();
            if (s && !name.toLowerCase().includes(s) && !slug.toLowerCase().includes(s)) return false;
            if (this.filterStatus === 'active' && isActive !== true) return false;
            if (this.filterStatus === 'passive' && isActive !== false) return false;
            if (this.filterEmergency === 'yes' && isEmergency !== true) return false;
            if (this.filterEmergency === 'no' && isEmergency !== false) return false;
            return true;
        },
        openCreate() {
            this.isEdit = false;
            this.form = { id: 0, name: '', slug: '', iconUrl: '', description: '', isEmergency: false, isActive: true, sortOrder: 0 };
            this.showModal = true;
        },
        async openEdit(id) {
            const res = await fetch(`/ServiceCategories/Get?id=${id}`);
            const data = await res.json();
            if (data.success) {
                this.isEdit = true;
                this.form = { id: data.data.id, name: data.data.name, slug: data.data.slug || '', iconUrl: data.data.iconUrl || '', description: data.data.description || '', isEmergency: data.data.isEmergency, isActive: data.data.isActive, sortOrder: data.data.sortOrder };
                this.showModal = true;
            }
        },
        async save() {
            if (!this.form.name.trim()) { Toast.fire({ icon: 'warning', title: 'Kategori adı zorunludur.' }); return; }
            this.saving = true;
            try {
                const url = this.isEdit ? '/ServiceCategories/Edit' : '/ServiceCategories/Create';
                const data = await submitForm(url, this.form);
                if (data.success) {
                    Toast.fire({ icon: 'success', title: data.message });
                    setTimeout(() => location.reload(), 1000);
                } else {
                    Toast.fire({ icon: 'error', title: data.message });
                }
            } catch { Toast.fire({ icon: 'error', title: 'Bir hata oluştu.' }); }
            this.saving = false;
        },
        deleteItem(id, name) {
            Swal.fire({
                title: 'Silmek istediğinize emin misiniz?',
                html: `<b>${name}</b> kategorisi silinecektir.`,
                icon: 'warning', showCancelButton: true, confirmButtonColor: '#f43f5e', cancelButtonColor: '#6b7280',
                confirmButtonText: 'Evet, Sil', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (result) => {
                if (result.isConfirmed) {
                    const data = await submitForm('/ServiceCategories/Delete', { id });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

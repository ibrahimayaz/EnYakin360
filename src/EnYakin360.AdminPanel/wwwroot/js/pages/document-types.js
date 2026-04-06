function docTypePage() {
    return {
        showModal: false, isEdit: false, saving: false, searchText: '', filterRequired: '',
        form: { id: 0, name: '', description: '', isRequired: false, isActive: true, sortOrder: 0 },
        filterRow(name, isRequired) {
            if (this.searchText && !name.toLowerCase().includes(this.searchText.toLowerCase())) return false;
            if (this.filterRequired === 'yes' && isRequired !== true) return false;
            if (this.filterRequired === 'no' && isRequired !== false) return false;
            return true;
        },
        openCreate() {
            this.isEdit = false;
            this.form = { id: 0, name: '', description: '', isRequired: false, isActive: true, sortOrder: 0 };
            this.showModal = true;
        },
        async openEdit(id) {
            const res = await fetch(`/DocumentTypes/Get?id=${id}`);
            const data = await res.json();
            if (data.success) {
                this.isEdit = true;
                this.form = { id: data.data.id, name: data.data.name, description: data.data.description || '', isRequired: data.data.isRequired, isActive: data.data.isActive, sortOrder: data.data.sortOrder };
                this.showModal = true;
            }
        },
        async save() {
            if (!this.form.name.trim()) { Toast.fire({ icon: 'warning', title: 'Ad zorunludur.' }); return; }
            this.saving = true;
            try {
                const url = this.isEdit ? '/DocumentTypes/Edit' : '/DocumentTypes/Create';
                const data = await submitForm(url, this.form);
                if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                else { Toast.fire({ icon: 'error', title: data.message }); }
            } catch { Toast.fire({ icon: 'error', title: 'Bir hata oluştu.' }); }
            this.saving = false;
        },
        deleteItem(id, name) {
            Swal.fire({
                title: 'Silmek istediğinize emin misiniz?',
                html: `<b>${name}</b> belge türü silinecektir.`,
                icon: 'warning', showCancelButton: true, confirmButtonColor: '#f43f5e', cancelButtonColor: '#6b7280',
                confirmButtonText: 'Evet, Sil', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (result) => {
                if (result.isConfirmed) {
                    const data = await submitForm('/DocumentTypes/Delete', { id });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

function providerDetailPage() {
    return {
        activeTab: 'overview',
        showEditModal: false, saving: false,
        editId: null,
        form: { companyName: '', description: '', providerType: 'Individual', taxNumber: '', workingHoursStart: '', workingHoursEnd: '', vehiclePlate: '', vehicleInfo: '' },

        openEditModal(id, companyName, description, providerType, taxNumber, vehiclePlate, vehicleInfo, workStart, workEnd) {
            this.editId = id;
            this.form.companyName = companyName || '';
            this.form.description = description || '';
            this.form.providerType = providerType || 'Individual';
            this.form.taxNumber = taxNumber || '';
            this.form.vehiclePlate = vehiclePlate || '';
            this.form.vehicleInfo = vehicleInfo || '';
            this.form.workingHoursStart = workStart || '';
            this.form.workingHoursEnd = workEnd || '';
            this.showEditModal = true;
        },

        async saveProvider() {
            if (!this.form.companyName.trim()) {
                Toast.fire({ icon: 'error', title: 'Firma adı zorunludur.' });
                return;
            }
            this.saving = true;
            try {
                const data = await submitForm('/Providers/Update', { id: this.editId, ...this.form });
                if (data.success) {
                    Toast.fire({ icon: 'success', title: data.message });
                    setTimeout(() => location.reload(), 1000);
                } else {
                    Toast.fire({ icon: 'error', title: data.message || 'Bir hata oluştu.' });
                }
            } catch {
                Toast.fire({ icon: 'error', title: 'Bir hata oluştu.' });
            } finally {
                this.saving = false;
            }
        },

        approveProvider(id) {
            Swal.fire({ title: 'Sağlayıcıyı onaylamak istiyor musunuz?', icon: 'question', showCancelButton: true, confirmButtonColor: '#22c55e', confirmButtonText: 'Onayla', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (r) => {
                if (r.isConfirmed) {
                    const data = await submitForm('/Providers/Approve', { id });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        },

        rejectProvider(id) {
            Swal.fire({ title: 'Sağlayıcıyı Reddet', input: 'textarea', inputLabel: 'Red sebebi', inputPlaceholder: 'Red sebebini yazın...', inputValidator: v => !v && 'Red sebebi zorunludur.', showCancelButton: true, confirmButtonColor: '#f43f5e', confirmButtonText: 'Reddet', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (r) => {
                if (r.isConfirmed) {
                    const data = await submitForm('/Providers/Reject', { id, reason: r.value });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        },

        suspendProvider(id) {
            Swal.fire({ title: 'Sağlayıcıyı askıya almak istiyor musunuz?', icon: 'warning', showCancelButton: true, confirmButtonColor: '#f59e0b', confirmButtonText: 'Askıya Al', cancelButtonText: 'İptal', reverseButtons: true
            }).then(async (r) => {
                if (r.isConfirmed) {
                    const data = await submitForm('/Providers/Suspend', { id });
                    if (data.success) { Toast.fire({ icon: 'success', title: data.message }); setTimeout(() => location.reload(), 1000); }
                    else { Toast.fire({ icon: 'error', title: data.message }); }
                }
            });
        }
    };
}

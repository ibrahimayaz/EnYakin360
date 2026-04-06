// Global CSRF token for AJAX
const csrfToken = document.querySelector('input[name="__RequestVerificationToken"]')?.value;

// SweetAlert2 Toast preset
const Toast = Swal.mixin({
    toast: true,
    position: 'top-end',
    showConfirmButton: false,
    timer: 5000,
    timerProgressBar: true,
    customClass: { popup: 'swal2-toast-above-nav' },
    didOpen: (toast) => {
        toast.parentElement.style.zIndex = 9999999;
        toast.onmouseenter = Swal.stopTimer;
        toast.onmouseleave = Swal.resumeTimer;
    }
});

// Global confirm delete helper
function confirmDelete(url, itemName) {
    Swal.fire({
        title: 'Silmek istediğinize emin misiniz?',
        html: `<b>${itemName}</b> kalıcı olarak silinecektir.`,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#f43f5e',
        cancelButtonColor: '#6b7280',
        confirmButtonText: 'Evet, Sil',
        cancelButtonText: 'İptal',
        reverseButtons: true
    }).then((result) => {
        if (result.isConfirmed) {
            fetch(url, {
                method: 'POST',
                headers: { 'RequestVerificationToken': csrfToken, 'Content-Type': 'application/json' }
            }).then(r => r.json()).then(data => {
                if (data.success) {
                    Toast.fire({ icon: 'success', title: data.message || 'Başarıyla silindi.' });
                    setTimeout(() => location.reload(), 1000);
                } else {
                    Toast.fire({ icon: 'error', title: data.message || 'Bir hata oluştu.' });
                }
            }).catch(() => Toast.fire({ icon: 'error', title: 'Bir hata oluştu.' }));
        }
    });
}

// Global form submit helper
function submitForm(url, formData, method = 'POST') {
    return fetch(url, {
        method: method,
        headers: { 'RequestVerificationToken': csrfToken, 'Content-Type': 'application/json' },
        body: JSON.stringify(formData)
    }).then(r => r.json());
}

// Show TempData toast messages
function showTempDataToast(icon, title) {
    if (title) {
        Toast.fire({ icon: icon, title: title });
    }
}

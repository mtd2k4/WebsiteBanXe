// AutoPro Showroom - SweetAlert2 Global Integration
window.AutoProSwal = {
    toast: function (icon, title) {
        if (typeof Swal === 'undefined') return;
        const Toast = Swal.mixin({
            toast: true,
            position: 'top-end',
            showConfirmButton: false,
            timer: 3800,
            timerProgressBar: true,
            didOpen: (toast) => {
                toast.addEventListener('mouseenter', Swal.stopTimer);
                toast.addEventListener('mouseleave', Swal.resumeTimer);
            }
        });
        Toast.fire({
            icon: icon || 'success',
            title: title
        });
    },

    popup: function (icon, title, htmlText) {
        if (typeof Swal === 'undefined') return;
        Swal.fire({
            icon: icon || 'success',
            title: title,
            html: htmlText,
            confirmButtonText: 'Đã hiểu',
            confirmButtonColor: '#dc2626',
            customClass: {
                popup: 'rounded-4 shadow-lg border-0'
            }
        });
    },

    confirmDelete: function (event, formEl, itemName) {
        event.preventDefault();
        if (typeof Swal === 'undefined') {
            if (confirm('Xác nhận xóa ' + (itemName || 'mục này') + '?')) formEl.submit();
            return false;
        }
        Swal.fire({
            title: 'Xác nhận xóa dữ liệu?',
            html: 'Bạn có chắc chắn muốn xóa <strong>' + (itemName || 'mục đã chọn') + '</strong>?<br/><small class="text-muted">Thao tác này sẽ cập nhật trực tiếp vào cơ sở dữ liệu.</small>',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#dc2626',
            cancelButtonColor: '#475569',
            confirmButtonText: '<i class="bi bi-trash3-fill me-1"></i>Đồng ý xóa',
            cancelButtonText: 'Hủy bỏ',
            reverseButtons: true,
            customClass: {
                popup: 'rounded-4 shadow-lg border-0'
            }
        }).then((result) => {
            if (result.isConfirmed) {
                formEl.submit();
            }
        });
        return false;
    }
};

document.addEventListener('DOMContentLoaded', function () {
    // Hiệu ứng loading SweetAlert2 khi gửi các biểu mẫu đặt xe, đặt cọc Stripe, lái thử, dịch vụ
    document.querySelectorAll('form.swal-loading-form').forEach(function (form) {
        form.addEventListener('submit', function () {
            if (typeof Swal !== 'undefined' && form.checkValidity()) {
                const loadingTitle = form.getAttribute('data-loading-title') || 'Đang xử lý yêu cầu...';
                const loadingText = form.getAttribute('data-loading-text') || 'Hệ thống đang lưu dữ liệu và gửi Email xác nhận tự động (SMTP).';
                Swal.fire({
                    title: loadingTitle,
                    html: loadingText,
                    allowOutsideClick: false,
                    allowEscapeKey: false,
                    didOpen: () => {
                        Swal.showLoading();
                    },
                    customClass: {
                        popup: 'rounded-4 shadow-lg border-0'
                    }
                });
            }
        });
    });
});

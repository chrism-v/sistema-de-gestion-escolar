// Funciones globales para el Sistema de Gestión Escolar

$(document).ready(function () {
    // Inicializar tooltips
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Inicializar popovers
    var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    var popoverList = popoverTriggerList.map(function (popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });

    // Auto-hide alerts después de 5 segundos
    setTimeout(function () {
        $('.alert').not('.alert-permanent').fadeOut('slow');
    }, 5000);

    // Formatear campos de moneda
    $('.currency-input').on('input', function () {
        var value = this.value.replace(/[^\d.]/g, '');
        var formattedValue = parseFloat(value).toLocaleString('en-US', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
        if (!isNaN(parseFloat(value))) {
            this.value = formattedValue;
        }
    });

    // Confirmar eliminaciones
    $('.btn-delete').on('click', function (e) {
        if (!confirm('¿Está seguro de que desea eliminar este registro?')) {
            e.preventDefault();
        }
    });

    // Loading state para formularios
    $('form').on('submit', function () {
        var submitBtn = $(this).find('button[type="submit"]');
        submitBtn.addClass('btn-loading').prop('disabled', true);

        // Restaurar botón después de 10 segundos en caso de error
        setTimeout(function () {
            submitBtn.removeClass('btn-loading').prop('disabled', false);
        }, 10000);
    });

    // Validación en tiempo real
    $('.form-control, .form-select').on('blur', function () {
        if (this.checkValidity()) {
            $(this).removeClass('is-invalid').addClass('is-valid');
        } else {
            $(this).removeClass('is-valid').addClass('is-invalid');
        }
    });

    // Búsqueda en tablas
    $('#searchTable').on('keyup', function () {
        var value = $(this).val().toLowerCase();
        $('#dataTable tbody tr').filter(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
        });
    });

    // Cambiar número de resultados por página
    $('#pageSize').on('change', function () {
        var pageSize = $(this).val();
        var url = new URL(window.location.href);
        url.searchParams.set('pageSize', pageSize);
        url.searchParams.set('page', 1);
        window.location.href = url.toString();
    });
});

// Funciones utilitarias
function formatDate(date, format = 'dd/mm/yyyy') {
    if (!date) return '';

    var d = new Date(date);
    var day = ('0' + d.getDate()).slice(-2);
    var month = ('0' + (d.getMonth() + 1)).slice(-2);
    var year = d.getFullYear();

    switch (format) {
        case 'dd/mm/yyyy':
            return day + '/' + month + '/' + year;
        case 'yyyy-mm-dd':
            return year + '-' + month + '-' + day;
        case 'dd-mm-yyyy':
            return day + '-' + month + '-' + year;
        default:
            return day + '/' + month + '/' + year;
    }
}

function formatNumber(num, decimals = 2) {
    if (!num) return '0.00';
    return parseFloat(num).toLocaleString('en-US', {
        minimumFractionDigits: decimals,
        maximumFractionDigits: decimals
    });
}

function showAlert(message, type = 'info', duration = 5000) {
    var alertClass = 'alert-' + type;
    var iconClass = type === 'success' ? 'fa-check-circle' :
        type === 'danger' ? 'fa-exclamation-circle' :
            type === 'warning' ? 'fa-exclamation-triangle' : 'fa-info-circle';

    var alertHtml = `
        <div class="alert ${alertClass} alert-dismissible fade show" role="alert">
            <i class="fas ${iconClass} me-2"></i>${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    `;

    $('#alert-container').html(alertHtml);

    if (duration > 0) {
        setTimeout(function () {
            $('.alert').fadeOut('slow');
        }, duration);
    }
}

function confirmAction(message, callback) {
    if (confirm(message)) {
        callback();
    }
}

// Funciones específicas para el sistema
function exportToExcel(tableId, filename) {
    var table = document.getElementById(tableId);
    if (!table) {
        showAlert('Tabla no encontrada', 'danger');
        return;
    }

    var wb = XLSX.utils.table_to_book(table);
    XLSX.writeFile(wb, filename + '.xlsx');
}

function printTable(tableId) {
    var table = document.getElementById(tableId);
    if (!table) {
        showAlert('Tabla no encontrada', 'danger');
        return;
    }

    var printWindow = window.open('', '', 'height=600,width=800');
    printWindow.document.write('<html><head><title>Imprimir</title>');
    printWindow.document.write('<link rel="stylesheet" href="/css/bootstrap.min.css">');
    printWindow.document.write('</head><body>');
    printWindow.document.write(table.outerHTML);
    printWindow.document.write('</body></html>');
    printWindow.document.close();
    printWindow.print();
}

// Validaciones específicas
function validateDUI(dui) {
    var duiPattern = /^\d{8}-\d{1}$/;
    return duiPattern.test(dui);
}

function validateEmail(email) {
    var emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailPattern.test(email);
}

function validatePhone(phone) {
    var phonePattern = /^\d{4}-\d{4}$/;
    return phonePattern.test(phone);
}

// Formatters automáticos
function formatDUI(input) {
    var value = input.value.replace(/\D/g, '');
    if (value.length >= 8) {
        value = value.substring(0, 8) + '-' + value.substring(8, 9);
    }
    input.value = value;
}

function formatPhone(input) {
    var value = input.value.replace(/\D/g, '');
    if (value.length >= 4) {
        value = value.substring(0, 4) + '-' + value.substring(4, 8);
    }
    input.value = value;
}

// Funciones para manejo de estados de asistencia
function updateAttendanceStats() {
    var total = $('.estado-select').length;
    var presente = $('.estado-select option[value="Presente"]:selected').length;
    var ausente = $('.estado-select option[value="Ausente"]:selected').length;
    var justificado = $('.estado-select option[value="Justificado"]:selected').length;

    $('#stat-total').text(total);
    $('#stat-presente').text(presente);
    $('#stat-ausente').text(ausente);
    $('#stat-justificado').text(justificado);

    if (total > 0) {
        var porcentajePresente = (presente / total * 100).toFixed(1);
        $('#stat-porcentaje').text(porcentajePresente + '%');
    }
}

// Auto-save para formularios largos
var autoSaveTimeout;
function enableAutoSave(formId, interval = 30000) {
    var form = document.getElementById(formId);
    if (!form) return;

    var inputs = form.querySelectorAll('input, select, textarea');
    inputs.forEach(function (input) {
        input.addEventListener('change', function () {
            clearTimeout(autoSaveTimeout);
            autoSaveTimeout = setTimeout(function () {
                saveFormData(formId);
            }, 2000);
        });
    });

    // Auto-save periódico
    setInterval(function () {
        saveFormData(formId);
    }, interval);
}

function saveFormData(formId) {
    var form = document.getElementById(formId);
    if (!form) return;

    var formData = new FormData(form);
    var data = {};

    for (var pair of formData.entries()) {
        data[pair[0]] = pair[1];
    }

    localStorage.setItem('autoSave_' + formId, JSON.stringify(data));
    showAlert('Datos guardados automáticamente', 'info', 2000);
}

function loadFormData(formId) {
    var savedData = localStorage.getItem('autoSave_' + formId);
    if (!savedData) return;

    var data = JSON.parse(savedData);
    var form = document.getElementById(formId);
    if (!form) return;

    Object.keys(data).forEach(function (key) {
        var input = form.querySelector('[name="' + key + '"]');
        if (input) {
            input.value = data[key];
        }
    });

    showAlert('Datos restaurados desde guardado automático', 'warning', 3000);
}

function clearAutoSave(formId) {
    localStorage.removeItem('autoSave_' + formId);
}

// Funciones para reportes
function generateChart(canvasId, data, type = 'pie') {
    var ctx = document.getElementById(canvasId);
    if (!ctx) return;

    var config = {
        type: type,
        data: data,
        options: {
            responsive: true,
            plugins: {
                legend: {
                    position: 'bottom',
                },
                title: {
                    display: true,
                    text: 'Estadísticas de Asistencia'
                }
            }
        }
    };

    new Chart(ctx, config);
}

// Event listeners específicos del sistema
document.addEventListener('DOMContentLoaded', function () {
    // Formatear campos DUI
    document.querySelectorAll('input[data-format="dui"]').forEach(function (input) {
        input.addEventListener('input', function () {
            formatDUI(this);
        });
    });

    // Formatear campos teléfono
    document.querySelectorAll('input[data-format="phone"]').forEach(function (input) {
        input.addEventListener('input', function () {
            formatPhone(this);
        });
    });

    // Actualizar estadísticas de asistencia
    document.querySelectorAll('.estado-select').forEach(function (select) {
        select.addEventListener('change', function () {
            updateAttendanceStats();
        });
    });

    // Confirmar acciones peligrosas
    document.querySelectorAll('[data-confirm]').forEach(function (element) {
        element.addEventListener('click', function (e) {
            var message = this.getAttribute('data-confirm');
            if (!confirm(message)) {
                e.preventDefault();
            }
        });
    });
});

// Exportar funciones globales
window.SistemaEscolar = {
    formatDate,
    formatNumber,
    showAlert,
    confirmAction,
    exportToExcel,
    printTable,
    validateDUI,
    validateEmail,
    validatePhone,
    formatDUI,
    formatPhone,
    updateAttendanceStats,
    enableAutoSave,
    saveFormData,
    loadFormData,
    clearAutoSave,
    generateChart
};

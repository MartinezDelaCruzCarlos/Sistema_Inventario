// --- FUNCIONES DE SOPORTE DE UI Y DOM ---

// Mantiene el seguimiento de la pestaña actual
let currentTab = 'dashboard';

// Función genérica para mostrar mensajes al usuario
function showMessage(containerId, message, type, autoHide = false) {
    const container = document.getElementById(containerId);
    if (!container) return;

    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type}`;
    alertDiv.textContent = message;
    
    // Limpia el contenido previo del contenedor si no es autoHide
    if (!autoHide) {
         container.innerHTML = '';
    }
    container.appendChild(alertDiv);

    if (autoHide) {
        setTimeout(() => {
            alertDiv.remove();
        }, 3000);
    }
}

// Función para obtener los datos de un formulario por name
function getFormData(formElement) {
    const formData = new FormData(formElement);
    const data = {};
    for (const [key, value] of formData.entries()) {
        data[key] = value;
    }
    return data;
}

// Función para llenar los elementos <select>
function fillSelect(elementId, dataArray) {
    const select = document.getElementById(elementId);
    if (!select) return;
    
    select.innerHTML = '<option value="" disabled selected>Seleccione...</option>';
    dataArray.forEach(item => {
        const option = document.createElement('option');
        option.value = item;
        option.textContent = item;
        select.appendChild(option);
    });
}

// Función para cambiar de pestaña (copiada de su index.html)
function switchTab(tabId, menuItem) {
    document.querySelectorAll('.tab-content').forEach(el => el.style.display = 'none');
    document.getElementById(tabId).style.display = 'block';

    document.querySelectorAll('.nav-item').forEach(el => el.classList.remove('active'));
    menuItem.classList.add('active');

    currentTab = tabId;

    // Lógica para recargar vistas al cambiar
    if (tabId === 'inventario') {
        mostrarStock();
    }
    // if (tabId === 'dashboard') {
    //     loadDashboard();
    // }
}


// --- LÓGICA DE AUTOCOMPLETADO (Adaptación del original) ---

function initAutocomplete(inputId) {
    const input = document.getElementById(inputId);
    let currentFocus;
    
    input.addEventListener("input", function(e) {
        const val = this.value;
        closeAllLists();
        if (!val) return false;
        currentFocus = -1;
        
        const container = document.createElement("div");
        container.setAttribute("id", this.id + "autocomplete-list");
        container.setAttribute("class", "autocomplete-items");
        container.classList.add("autocomplete-container"); 
        this.parentNode.appendChild(container);

        // Filtrar usando el productList global de main.js
        window.productList.forEach(p => {
            if (p.label.toUpperCase().includes(val.toUpperCase())) {
                const item = document.createElement("div");
                
                // Texto y resaltado (copiado de su lógica original)
                const startIndex = p.label.toUpperCase().indexOf(val.toUpperCase());
                const endIndex = startIndex + val.length;
                item.innerHTML = p.label.substring(0, startIndex) +
                                 "<strong>" + p.label.substring(startIndex, endIndex) + "</strong>" +
                                 p.label.substring(endIndex);
                
                item.innerHTML += "<input type='hidden' value='" + p.codigo + "'>";
                
                item.addEventListener("click", function(e) {
                    const codigo = this.getElementsByTagName("input")[0].value;
                    input.value = codigo;
                    
                    // Si es el campo de movimiento, actualiza el stock
                    if (inputId === 'movimientoCodigoProducto') {
                        obtenerStockActual(codigo);
                    }

                    closeAllLists();
                });
                container.appendChild(item);
            }
        });
    });

    // ... (restos de la lógica de autocompletado para teclado, etc. deben ser copiados del index.html original) ...
    // Se asume que el resto de las funciones auxiliares (closeAllLists, addActive, removeActive) están aquí.

    function closeAllLists(elmnt) {
        // Cierra todas las listas de autocompletado
        document.querySelectorAll(".autocomplete-items").forEach(el => {
            if (elmnt !== el && elmnt !== input) {
                el.parentNode.removeChild(el);
            }
        });
    }

    // Inicializa los campos de autocompletado al cargar el DOM
    initAutocomplete('movimientoCodigoProducto'); 
    initAutocomplete('historialCodigoProducto');
}


// --- INICIALIZACIÓN FINAL ---
document.addEventListener('DOMContentLoaded', () => {
    // Configurar autocompletado
    initAutocomplete('movimientoCodigoProducto');
    initAutocomplete('historialCodigoProducto');

    // Asignar eventos a los formularios
    document.getElementById('formProducto').addEventListener('submit', function(e) {
        e.preventDefault();
        registrarProducto();
    });

    document.getElementById('formMovimiento').addEventListener('submit', function(e) {
        e.preventDefault();
        registrarMovimiento();
    });

    // Asignar evento al botón de exportación
    document.getElementById('btnExportarMovimientos').addEventListener('click', exportarReporteMovimientos);

    // Asignar eventos de cambio de pestaña (asumiendo que los botones existen)
    // Ejemplo: document.getElementById('nav-inventario').addEventListener('click', (e) => switchTab('inventario', e.currentTarget));
});

// Nota: Las funciones 'registrarProducto', 'registrarMovimiento', 'mostrarStock', 
// 'obtenerStockActual', 'exportarReporteMovimientos' son llamadas desde main.js
// pero deben ser accesibles globalmente (window.funcion o definidas en main.js 
// antes de la llamada de util.js).
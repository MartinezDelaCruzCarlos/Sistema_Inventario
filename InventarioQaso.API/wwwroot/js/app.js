/* ==========================================================
   SECCIÓN 1: FUNCIONES DE UTILIDAD (Para manipular el HTML)
   ========================================================== */

/**
 * Función genérica para llenar los selectores (dropdowns)
 * @param {string} selectId - El ID del elemento <select> en el HTML.
 * @param {Array<object>} data - La lista de objetos JSON recibida de la API.
 */
function populateSelect(selectId, data) {
    const select = document.getElementById(selectId);
    
    // Si el SELECT no existe, detenemos la ejecución para evitar errores.
    if (!select) {
        console.error(`Error: El elemento con ID "${selectId}" no se encontró en el DOM.`);
        return;
    }
    
    // Limpiar opciones previas
    select.innerHTML = ''; 
    
    // Crear la opción por defecto ("Seleccione...")
    let defaultOption = document.createElement('option');
    defaultOption.value = '';
    defaultOption.textContent = 'Seleccione...';
    select.appendChild(defaultOption);

    // Llenar con datos de la API
    data.forEach(item => {
        let option = document.createElement('option');
        // Asume que la API devuelve un campo 'Id' (el valor) y un campo 'Nombre' (el texto)
        option.value = item.Id; 
        option.textContent = item.Nombre;
        select.appendChild(option);
    });
}


/* ==========================================================
   SECCIÓN 2: INICIALIZACIÓN (Llamadas a la API al cargar la página)
   ========================================================== */

// Esta función se llama desde el atributo onload="initializeApp()" en la etiqueta <body> de index.html
async function initializeApp() {
    console.log("Inicializando aplicación y cargando datos...");
    
    // 1. Cargar Unidades de Medida
    try {
        const urlUnidad = '/api/Utilidades/UnidadMedida';
        const response = await fetch(urlUnidad);
        const unidades = await response.json();
        
        // **IMPORTANTE:** Reemplace 'selectUnidadMedida' con el ID real de su SELECT en el HTML
        populateSelect('selectUnidadMedida', unidades); 

    } catch (error) {
        console.error('Error al cargar Unidades de Medida. Verifique el endpoint /api/Utilidades/UnidadMedida', error);
    }

    // 2. Cargar Grupos
    try {
        const urlGrupo = '/api/Utilidades/Grupo';
        const response = await fetch(urlGrupo);
        const grupos = await response.json();
        
        // **IMPORTANTE:** Reemplace 'selectGrupo' con el ID real de su SELECT en el HTML
        populateSelect('selectGrupo', grupos); 

    } catch (error) {
        console.error('Error al cargar Grupos. Verifique el endpoint /api/Utilidades/Grupo', error);
    }
    
    // Aquí iría el resto de las llamadas a la API que tenía antes (ej. cargar la tabla de productos)
}

/* ==========================================================
   SECCIÓN 3: OTRAS FUNCIONES (Ej. manejo de eventos y lógica)
   ========================================================== */

// Aquí irían sus funciones para registrar productos, limpiar formularios, etc.
// function registrarProducto() { ... }
// function limpiarFormulario() { ... }
// ...
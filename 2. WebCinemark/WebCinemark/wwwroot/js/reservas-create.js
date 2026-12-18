document.addEventListener("DOMContentLoaded", () => {
    const tipoReserva = document.getElementById("CodigoTipoReserva");
    const precioUnitario = document.getElementById("precioUnitario");
    const montoEstimado = document.getElementById("montoEstimado");
    const checkboxes = document.querySelectorAll(
        'input[name="CodigosAsiento"]'
    );

    if (!tipoReserva || !precioUnitario || !montoEstimado) {
        return;
    }

    const moneda = new Intl.NumberFormat("es-PE", {
        style: "currency",
        currency: "PEN"
    });

    function actualizarMonto() {
        const opcion = tipoReserva.selectedOptions[0];
        const precio = Number(opcion?.dataset.precio ?? 0);
        const cantidad = document.querySelectorAll(
            'input[name="CodigosAsiento"]:checked'
        ).length;

        precioUnitario.textContent = precio > 0
            ? moneda.format(precio)
            : "Selecciona un tipo";

        montoEstimado.textContent = moneda.format(precio * cantidad);
    }

    tipoReserva.addEventListener("change", actualizarMonto);

    checkboxes.forEach(checkbox => {
        checkbox.addEventListener("change", actualizarMonto);
    });

    actualizarMonto();
});
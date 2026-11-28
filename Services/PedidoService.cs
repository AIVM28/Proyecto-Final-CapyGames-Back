
using Proyecto_Final_CapyGames_Back.DTOs;
using Proyecto_Final_CapyGames_Back.Models;
using Proyecto_Final_CapyGames_Back.Repositories;

namespace Proyecto_Final_CapyGames_Back.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ICarritoRepository _carritoRepository;
    private readonly ICarritoService _carritoService;
    private readonly IDetalleCarritoService _detalleCarritoService;
    private readonly IProductoRepository _productoRepository;
    private readonly IDireccionRepository _direccionRepository;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        ICarritoRepository carritoRepository,
        ICarritoService carritoService,
        IDetalleCarritoService detalleCarritoService,
        IProductoRepository productoRepository,
        IDireccionRepository direccionRepository)
    {
        _pedidoRepository = pedidoRepository;
        _carritoRepository = carritoRepository;
        _carritoService = carritoService;
        _detalleCarritoService = detalleCarritoService;
        _productoRepository = productoRepository;
        _direccionRepository = direccionRepository;
    }

    // Crear pedido y procesar checkout
    public PedidoRespuestaDto CrearPedido(
        int usuarioId,
        CrearPedidoDto solicitud)
    {
        string metodoPago = NormalizarMetodoPago(solicitud.MetodoPago);

        // Validar que la dirección pertenezca al usuario
        var direccion = _direccionRepository.ObtenerPorId(
            solicitud.DireccionId,
            usuarioId
        );

        if (direccion == null)
        {
            throw new KeyNotFoundException(
                "La dirección no existe o no pertenece al usuario."
            );
        }

        // Obtener carrito con sus artículos relacionados
        var carritoRespuesta = _carritoService.ObtenerCarrito(usuarioId);

        if (!carritoRespuesta.Items.Any())
        {
            throw new InvalidOperationException(
                "El carrito está vacío."
            );
        }

        var carrito = _carritoRepository.ObtenerPorUsuario(usuarioId);

        if (carrito == null)
        {
            throw new InvalidOperationException(
                "No se encontró el carrito del usuario."
            );
        }

        decimal subtotal = 0m;

        var productosPedido = new List<(DetalleCarritoRespuestaDto Item, Producto Producto)>();

        // Validar productos y calcular subtotal antes de modificar datos
        foreach (var item in carritoRespuesta.Items)
        {
            var producto = _productoRepository.ObtenerPorId(
                item.ProductoId
            );

            if (producto == null || !producto.Activo || producto.Stock <= 0)
            {
                throw new InvalidOperationException(
                    "Uno de los productos ya no está disponible."
                );
            }

            if (producto.Stock < item.Cantidad)
            {
                throw new InvalidOperationException(
                    $"Stock insuficiente para {producto.Nombre}."
                );
            }

            subtotal += producto.Precio * item.Cantidad;

            productosPedido.Add((item, producto));
        }

        decimal costoEnvio = subtotal < 999m ? 99m : 0m;

        var detallesPedido = productosPedido.Select(elemento =>
            new DetallePedido
            {
                ProductoId = elemento.Producto.Id,
                Producto = elemento.Producto,
                Cantidad = elemento.Item.Cantidad,
                PrecioUnitario = elemento.Producto.Precio,
                Subtotal = elemento.Producto.Precio * elemento.Item.Cantidad
            }
        ).ToList();

        var pedido = new Pedido
        {
            UsuarioId = usuarioId,
            DireccionId = direccion.Id,
            Fecha = DateTime.UtcNow,
            Subtotal = subtotal,
            CostoEnvio = costoEnvio,
            Total = subtotal + costoEnvio,
            MetodoPago = metodoPago,
            Estado = "Pendiente",
            DetallesPedido = detallesPedido
        };

        // Descontar y guardar el inventario
        foreach (var elemento in productosPedido)
        {
            var producto = elemento.Producto;

            producto.Stock -= elemento.Item.Cantidad;

            bool actualizado = _productoRepository.Actualizar(
                producto.Id,
                producto
            );

            if (!actualizado)
            {
                throw new InvalidOperationException(
                    "No se pudo actualizar el inventario."
                );
            }
        }

        // Guardar pedido en JSON
        var pedidoGuardado = _pedidoRepository.Agregar(pedido);

        pedidoGuardado.Folio = pedidoGuardado.Id;

        _pedidoRepository.GuardarCambios();

        // Vaciar los artículos del carrito
        foreach (var item in carritoRespuesta.Items)
        {
            bool eliminado = _detalleCarritoService.Eliminar(
                item.Id,
                carrito.Id
            );

            if (!eliminado)
            {
                throw new InvalidOperationException(
                    "No se pudo vaciar el carrito."
                );
            }
        }

        _carritoRepository.ActualizarFecha(
            carrito.Id,
            DateTime.UtcNow
        );

        var pedidoFinal = _pedidoRepository.ObtenerPorId(
            pedidoGuardado.Id
        );

        return CrearRespuesta(pedidoFinal ?? pedidoGuardado);
    }

    // Consultar pedidos del usuario
    public List<PedidoRespuestaDto> ObtenerPorUsuario(int usuarioId)
    {
        return _pedidoRepository.ObtenerPorUsuario(usuarioId)
            .Select(CrearRespuesta)
            .ToList();
    }

    // Consultar detalle de un pedido del usuario
    public PedidoRespuestaDto? ObtenerDetalle(int id, int usuarioId)
    {
        var pedido = _pedidoRepository.ObtenerPorIdUsuario(
            id,
            usuarioId
        );

        return pedido == null ? null : CrearRespuesta(pedido);
    }

    // Cancelar pedido pendiente del cliente
    public bool Cancelar(int id, int usuarioId)
    {
        var pedido = _pedidoRepository.ObtenerPorIdUsuario(
            id,
            usuarioId
        );

        if (pedido == null)
        {
            return false;
        }

        if (pedido.Estado != "Pendiente")
        {
            throw new InvalidOperationException(
                "Solamente se pueden cancelar pedidos pendientes."
            );
        }

        RestaurarInventario(pedido);

        pedido.Estado = "Cancelado";

        _pedidoRepository.GuardarCambios();

        return true;
    }

    // Consultar pedidos para administración
    public List<PedidoRespuestaDto> ObtenerTodosAdmin(string? estado)
    {
        string? estadoNormalizado = string.IsNullOrWhiteSpace(estado)
            ? null
            : NormalizarEstado(estado);

        return _pedidoRepository.ObtenerTodos(estadoNormalizado)
            .Select(CrearRespuesta)
            .ToList();
    }

    // Actualizar estado administrativo
    public bool ActualizarEstadoAdmin(int id, string estado)
    {
        string nuevoEstado = NormalizarEstado(estado);

        var pedido = _pedidoRepository.ObtenerPorId(id);

        if (pedido == null)
        {
            return false;
        }

        bool transicionValida = pedido.Estado switch
        {
            "Pendiente" => nuevoEstado is "Pagado" or "Cancelado",
            "Pagado" => nuevoEstado is "Enviado" or "Cancelado",
            "Enviado" => nuevoEstado == "Entregado",
            _ => false
        };

        if (!transicionValida)
        {
            throw new InvalidOperationException(
                $"No se puede cambiar de {pedido.Estado} a {nuevoEstado}."
            );
        }

        if (nuevoEstado == "Cancelado")
        {
            RestaurarInventario(pedido);
        }

        pedido.Estado = nuevoEstado;

        _pedidoRepository.GuardarCambios();

        return true;
    }

    // Obtener indicadores administrativos
    public ResumenAdminDto ObtenerResumenAdmin()
    {
        var pedidos = _pedidoRepository.ObtenerTodos();
        var productos = _productoRepository.ObtenerTodos();

        decimal ventas = pedidos
            .Where(p => p.Estado is "Pagado" or "Enviado" or "Entregado")
            .Sum(p => p.Total);

        return new ResumenAdminDto
        {
            TotalPedidos = pedidos.Count,
            VentasTotales = ventas,
            ProductosStockBajo = productos.Count(p => p.Stock <= 5)
        };
    }

    // Devolver inventario de un pedido cancelado
    private void RestaurarInventario(Pedido pedido)
    {
        foreach (var detalle in pedido.DetallesPedido)
        {
            var producto = _productoRepository.ObtenerPorId(
                detalle.ProductoId
            );

            if (producto == null)
            {
                throw new InvalidOperationException(
                    "No se encontró un producto del pedido."
                );
            }

            producto.Stock += detalle.Cantidad;

            bool actualizado = _productoRepository.Actualizar(
                producto.Id,
                producto
            );

            if (!actualizado)
            {
                throw new InvalidOperationException(
                    "No se pudo restaurar el inventario."
                );
            }
        }
    }

    // Construir respuesta pública del pedido
    private PedidoRespuestaDto CrearRespuesta(Pedido pedido)
    {
        return new PedidoRespuestaDto
        {
            Id = pedido.Id,
            Folio = pedido.Folio,
            DireccionId = pedido.DireccionId,
            Fecha = pedido.Fecha,
            Subtotal = pedido.Subtotal,
            CostoEnvio = pedido.CostoEnvio,
            Total = pedido.Total,
            MetodoPago = pedido.MetodoPago,
            Estado = pedido.Estado,

            Detalles = pedido.DetallesPedido.Select(d =>
            {
                var producto = d.Producto
                    ?? _productoRepository.ObtenerPorId(d.ProductoId);

                return new DetallePedidoRespuestaDto
                {
                    ProductoId = d.ProductoId,
                    NombreProducto = producto?.Nombre ?? "Producto",
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.Subtotal
                };
            }).ToList()
        };
    }

    // Normalizar los métodos de pago permitidos
    private string NormalizarMetodoPago(string metodoPago)
    {
        return metodoPago.Trim().ToLowerInvariant() switch
        {
            "tarjeta" => "Tarjeta",
            "transferencia" => "Transferencia",
            "pago contra entrega" => "Pago contra entrega",
            _ => throw new ArgumentException(
                "Método de pago no válido."
            )
        };
    }

    // Validar los estados de pedido
    private string NormalizarEstado(string estado)
    {
        return estado.Trim().ToLowerInvariant() switch
        {
            "pendiente" => "Pendiente",
            "pagado" => "Pagado",
            "enviado" => "Enviado",
            "entregado" => "Entregado",
            "cancelado" => "Cancelado",
            _ => throw new ArgumentException(
                "Estado de pedido no válido."
            )
        };
    }
}

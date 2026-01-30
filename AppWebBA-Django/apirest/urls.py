from django.urls import path
from .views import autenticar, obtener_equipos_en_bodega, obtener_guias_despacho, consultar_productos_disponibles, reservar_producto

urlpatterns = [
    path('autenticar/<tipousu>/<username>/<password>', autenticar, name="autenticar"),
    path('obtener_equipos_en_bodega', obtener_equipos_en_bodega, name='obtener_equipos_en_bodega'),
    path('obtener_guias_despacho', obtener_guias_despacho, name='obtener_guias_despacho'),
    path('consultar_productos_disponibles', consultar_productos_disponibles, name='consultar_productos_disponibles'),
    path('reservar_producto', reservar_producto, name='reservar_producto'),
    #path('obtener_productos', obtener_productos, name='obtener_productos'),
]
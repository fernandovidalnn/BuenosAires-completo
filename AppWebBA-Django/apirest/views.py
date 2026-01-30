from rest_framework.decorators import api_view
from django.views.decorators.csrf import csrf_exempt
from django.http import JsonResponse
from django.contrib.auth import authenticate
from core.models import PerfilUsuario
from django.db import connection

@csrf_exempt
@api_view(['GET'])
def autenticar(request, tipousu, username, password):
    user = authenticate(username=username, password=password)
    if user:
        perfil = PerfilUsuario.objects.get(user=user)
        nombre = f'{user.first_name} {user.last_name}'
        tipo = perfil.tipousu
        if tipo in [tipousu, 'Administrador']:
            return JsonResponse({'Autenticado': True, 'NombreUsuario': nombre, 'TipoUsuario': tipo, 'Mensaje': ''})
        msg = f'La cuenta de usuario {nombre} es del perfil {tipo}, por lo que no puede ingresar al sistema'
    else:
        nombre, tipo, msg = '', '', 'La cuenta o la contraseña no coinciden con un usuario válido'
    return JsonResponse({'Autenticado': False, 'NombreUsuario': nombre, 'TipoUsuario': tipo, 'Mensaje': msg})

def obtener_equipos_en_bodega(request):  # ← Agrega "request"
    with connection.cursor() as cursor:
        cursor.execute("EXEC SP_OBTENER_EQUIPOS_EN_BODEGA")
        rows = cursor.fetchall()
        columns = [col[0] for col in cursor.description]
        data = [dict(zip(columns, row)) for row in rows]

    return JsonResponse(data, safe=False)

from django.views.decorators.csrf import csrf_exempt
from django.http import JsonResponse
from django.db import connection
import json

@csrf_exempt
def obtener_guias_despacho(request):
    if request.method == 'GET':
        # ✅ Ya estaba bien: consultar guías
        with connection.cursor() as cursor:
            cursor.execute("EXEC SP_OBTENER_GUIAS_DE_DESPACHO")
            rows = cursor.fetchall()
            columns = [col[0] for col in cursor.description]
            data = [dict(zip(columns, row)) for row in rows]
        return JsonResponse(data, safe=False)

    elif request.method == 'POST':
        # ✅ Solo modificamos esta parte para actualizar y luego devolver la lista
        try:
            data = json.loads(request.body)
            nro_gd = data.get('nroGD')
            estado = data.get('estadoGD')

            if nro_gd is None or estado is None:
                return JsonResponse({'error': 'Faltan parámetros'}, status=400)

            # Ejecuta el procedimiento de actualización
            with connection.cursor() as cursor:
                cursor.execute("EXEC SP_ACTUALIZAR_ESTADO_GUIA_DESPACHO %s, %s", [nro_gd, estado])

            # ✅ En lugar de retornar {"mensaje": ...}, retornamos la lista actualizada
            with connection.cursor() as cursor:
                cursor.execute("EXEC SP_OBTENER_GUIAS_DE_DESPACHO")
                rows = cursor.fetchall()
                columns = [col[0] for col in cursor.description]
                data = [dict(zip(columns, row)) for row in rows]

            return JsonResponse(data, safe=False)

        except Exception as e:
            return JsonResponse({'error': str(e)}, status=500)

    else:
        return JsonResponse({'error': 'Método no permitido'}, status=405)


@csrf_exempt
def consultar_productos_disponibles(request):
    if request.method == 'GET':
        with connection.cursor() as cursor:
            cursor.execute("EXEC SP_OBTENER_EQUIPOS_ANWO")
            rows = cursor.fetchall()
            columns = [col[0] for col in cursor.description]
            data = [dict(zip(columns, row)) for row in rows]
        return JsonResponse(data, safe=False)
    else:
        return JsonResponse({'error': 'Método no permitido'}, status=405)


import sys
import traceback

import sys
import traceback

@csrf_exempt
def reservar_producto(request):
    if request.method == 'POST':
        try:
            data = json.loads(request.body)
            print("📥 JSON recibido:", data, file=sys.stdout)

            nro_serie = data.get('nro_serie')
            print("➡ nro_serie extraído:", nro_serie, file=sys.stdout)

            if not nro_serie:
                print("⚠ Falta nro_serie", file=sys.stdout)
                return JsonResponse({'error': 'Falta el parámetro nro_serie'}, status=400)

            with connection.cursor() as cursor:
                cursor.execute("EXEC SP_RESERVAR_EQUIPO_ANWO %s", [nro_serie])
                print("✅ Procedimiento ejecutado OK", file=sys.stdout)

            return JsonResponse({'mensaje': f'Producto {nro_serie} reservado correctamente'}, status=200)

        except Exception as e:
            print("❌ Excepción atrapada en except:", str(e), file=sys.stdout)
            traceback.print_exc(file=sys.stdout)
            return JsonResponse({'error': str(e)}, status=500)
    else:
        return JsonResponse({'error': 'Método no permitido'}, status=405)


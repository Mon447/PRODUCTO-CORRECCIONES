using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PRODUCTO_CORRECCIONES
{
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public double Calificacion { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Nombre: {Nombre}, Edad: {Edad}, Calificación: {Calificacion:F2}";
        }
    }


    public class Repositorio<T>
    {
        private T[] _items;
        private int _conteo;
        private const int CAPACIDAD_MAXIMA = 10;

        public Repositorio()
        {
            _items = new T[CAPACIDAD_MAXIMA];
            _conteo = 0;
        }

        public int Count => _conteo;

        public T GetItem(int index)
        {
            if (index >= 0 && index < _conteo)
            {
                return _items[index];
            }
            throw new IndexOutOfRangeException("Índice fuera de rango del repositorio.");
        }

        public bool Agregar(T item)
        {
            if (_conteo < CAPACIDAD_MAXIMA)
            {
                _items[_conteo] = item;
                _conteo++;
                return true;
            }
            return false;
        }

        public bool Eliminar(int indice)
        {
            if (indice >= 0 && indice < _conteo)
            {
                for (int i = indice; i < _conteo - 1; i++)
                {
                    _items[i] = _items[i + 1];
                }

                _items[_conteo - 1] = default(T);
                _conteo--;
                return true;
            }
            return false;
        }

        public double CalcularPromedioCalificaciones()
        {
            if (_conteo == 0) return 0.0;

            if (typeof(T) != typeof(Estudiante))
            {
                throw new InvalidOperationException("Esta operación solo es válida para la clase Estudiante.");
            }

            double sumaCalificaciones = 0;

            PropertyInfo prop = typeof(T).GetProperty("Calificacion");

            if (prop == null || prop.PropertyType != typeof(double))
            {

                throw new InvalidOperationException("El tipo T no tiene la propiedad 'Calificacion' de tipo double.");
            }

            for (int i = 0; i < _conteo; i++)
            {

                double calif = (double)prop.GetValue(_items[i]);
                sumaCalificaciones += calif;
            }

            return sumaCalificaciones / _conteo;
        }

        public T BuscarRecursivo(int idBuscar, int indiceActual, int limite)
        {
            
            if (indiceActual >= limite)
            {
                return default(T); 
            }

            T item = GetItem(indiceActual);

            PropertyInfo propId = typeof(T).GetProperty("Id");

           
            if (propId != null && propId.PropertyType == typeof(int))
            {
             
                int currentId = (int)propId.GetValue(item);

                if (currentId == idBuscar)
                {
                    return item;
                }
            }
          
            return BuscarRecursivo(idBuscar, indiceActual + 1, limite);
        }
    }
}

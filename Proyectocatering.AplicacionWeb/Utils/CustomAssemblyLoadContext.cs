using System;
using System.Reflection;
using System.Runtime.Loader;

namespace Proyectocatering.AplicacionWeb.Utils
{
    public class CustomAssemblyLoadContext : AssemblyLoadContext
    {
        // Método para cargar la DLL nativa desde una ruta absoluta
        public IntPtr LoadUnmanagedLibrary(string absolutePath)
        {
            return LoadUnmanagedDll(absolutePath);
        }

        // Sobrescribir para indicarle cómo cargar la DLL no administrada
        protected override IntPtr LoadUnmanagedDll(string unmanagedDllPath)
        {
            return LoadUnmanagedDllFromPath(unmanagedDllPath);
        }

        // No necesitamos cargar assemblies administrados, así que devolvemos null
        protected override Assembly Load(AssemblyName assemblyName)
        {
            return null;
        }
    }
}

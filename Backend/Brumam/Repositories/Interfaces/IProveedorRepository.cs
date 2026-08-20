using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IProveedorRepository
    {
        Task<List<Proveedor>> GetProveedor();
        Task<Proveedor> GetProveedorById(int id);
        Task<Proveedor> PostProveedor(Proveedor proveedor);
        Task<Proveedor> PutProveedor(Proveedor proveedor);
        Task<Proveedor> DeleteProveedor(int id);
    }
}

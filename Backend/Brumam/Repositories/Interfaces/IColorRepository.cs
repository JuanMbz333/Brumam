using Brumam.Entidades;

namespace Brumam.Repositories.Interfaces
{
    public interface IColorRepository
    {
        Task<List<Color>> GetColor();
        Task<Color> GetColorById(int id);
        Task<Color> PostColor(Color color);
        Task<Color> PutColor(Color color);
        Task<Color> DeleteColor(int id);
    }
}
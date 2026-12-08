using Microsoft.EntityFrameworkCore;

namespace OnlineElectronicsStore.Platform.Infrastructure.Persistence;

/// <summary>
/// Модуль приносит в общий AppDbContext свои конфигурации сущностей и начальные данные.
/// Сам контекст о сущностях модулей ничего не знает.
/// </summary>
public interface IModelBuilderContributor
{
    void Contribute(ModelBuilder modelBuilder);
}

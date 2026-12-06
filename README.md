# CodePetShop – Shop Application

Onion Architecture prinsipi ilə yazılmış C# konsol tətbiqi (kateqoriya və məhsulların idarəsi).

## Struktur
| Layer | Məzmun |
|---|---|
| **Domain** | `BaseEntity`, `Category`, `Product` modelləri |
| **Repository** | `AppDbContext<T>` (yaddaşdakı siyahılar), `BaseRepository<T>`, `CategoryRepository`, `ProductRepository` |
| **Service** | `CategoryService`, `ProductService` (biznes məntiqi), `Helpers/Constants`, `Helpers/Enums`, `Helpers/Exceptions`, `Helpers/Extensions` |
| **PetShop** | `Program.cs` (menyu), `Controllers` (konsol giriş/çıxış) |

## Menyu (1–15, 0 = çıxış)
1 Kateqoriya yarat · 2 Kateqoriyanı yenilə · 3 Kateqoriyanı sil · 4 Kateqoriyanı Id ilə göstər · 5 Ada görə sırala · 6 Ada görə axtar · 7 Bütün kateqoriyalar
8 Məhsul yarat · 9 Məhsulu yenilə · 10 Məhsulu sil · 11 Məhsulu Id ilə göstər · 12 Ada görə axtar · 13 Kateqoriya adına görə filtr · 14 Qiymətə görə sırala · 15 Bütün məhsullar

## İşə salmaq
```
cd PetShop
dotnet run
```

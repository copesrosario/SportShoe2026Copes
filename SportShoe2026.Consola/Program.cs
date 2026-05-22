using Microsoft.Extensions.DependencyInjection;
using SportShoe2026.Entities;
using SportShoe2026.loC;
using SportShoe2026.Service.DTOs.Brand;
using SportShoe2026.Service.DTOs.Sport;
using SportShoe2026.Service.DTOs.SportShoe;
using SportShoe2026.Service.Interfaces;

namespace SportShoe2026.Consola
{
    internal class Program
    {
        static IServiceProvider provider = DependencyInyectionContainer.Configure();
        static void Main(string[] args)
        {
            do
            {
                Console.WriteLine("== SportShoe 2026 ==");
                Console.WriteLine("1.Brands");
                Console.WriteLine("2.Sports");
                Console.WriteLine("3.Sizes");
                Console.WriteLine("4.SportShoes");
                Console.WriteLine("0.Exit");
                Console.Write("Select an option: ");
                var option = Console.ReadLine();
                switch (option)
                {
                    case "1":
                        BrandsMenu();
                        break;
                    case "2":
                        SportsMenu();
                        break;
                    case "3":
                        SizesMenu();
                        break;
                    case "4":
                        SportShoesMenu();
                        break;
                    case "0":
                        return;
                    default:
                        break;
                }
            } while (true);
        }

        private static void SportShoesMenu()
        {
            using var scope = provider.CreateScope();

            var service =
                scope.ServiceProvider
                    .GetRequiredService<ISportShoeService>();       

            var brandService =
                scope.ServiceProvider
                    .GetRequiredService<IBrandService>();

            var sizeService =
                scope.ServiceProvider
                    .GetRequiredService<ISizeService>();

            var sportService =
                scope.ServiceProvider
                    .GetRequiredService<ISportService>();

            do
            {
                Console.Clear();

                Console.WriteLine("SPORT SHOES");
                Console.WriteLine("1 - List The Shoes");
                Console.WriteLine("2 - Add The Shoes");
                Console.WriteLine("3 - Update The Shoes");
                Console.WriteLine("4 - Delete The Shoes");
                Console.WriteLine("5 - Details The Shoes");
                Console.WriteLine("6 - Filters & Reports");
                Console.WriteLine("0 - Back");

                Console.Write("Option: ");

                var op = Console.ReadLine();

                switch (op)
                {
                    case "1":
                        ListSportShoes(service);
                        break;

                    case "2":
                        AddSportShoe(service, brandService, sizeService, sportService);
                        break;

                    case "3":
                        UpdateSportShoe(service, brandService, sizeService, sportService);
                        break;

                    case "4":
                        DeleteSportShoe(service);
                        break;

                    case "5":
                        SportShoeDetails(service);
                        break;
                    case "6":
                        FiltersMenu(service, brandService, sportService, sizeService);
                        break;

                    case "0":
                        return;
                }

            } while (true);
        }

        private static void FiltersMenu(ISportShoeService service, IBrandService brandService, ISportService sportService, ISizeService sizeService)
        {
            Console.Clear();

            Console.WriteLine("FILTERS");
            Console.WriteLine();

            Console.WriteLine("1 - Filter By Brand");
            Console.WriteLine("2 - Filter By Sport");
            Console.WriteLine("3 - Filter By Size");

            Console.WriteLine("4 - Order By Model");
            Console.WriteLine("5 - Order By Price");
            Console.WriteLine("6 - Order By Brand");

            Console.WriteLine("0 - Back");

            var op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    FilterByBrand(service, brandService);
                    break;

                case "2":
                    FilterBySport(service, sportService);
                    break;

                case "3":
                    FilterBySize(service, sizeService);
                    break;

                case "4":
                    ShowOrderedByModel(service);
                    break;

                case "5":
                    ShowOrderedByPrice(service);
                    break;

                case "6":
                    ShowOrderedByBrand(service);
                    break;

                case "0":
                    return;
            }

            while


            (true) ;
        }

        private static void ShowOrderedByBrand(ISportShoeService service)
        {
            Console.Clear();

            Console.WriteLine("SHOES ORDERED BY BRAND");
            Console.WriteLine();

            var result = service.OrderByBrand();

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
                return;
            }

            ShowSportShoes(result.Value!);

            Console.ReadLine();
        }

        private static void ShowOrderedByPrice(ISportShoeService service)
        {
            Console.Clear();

            Console.WriteLine("SHOES BY PRICE");
            Console.WriteLine();

            var result = service.OrderByPrice();

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
                return;
            }

            ShowSportShoes(result.Value!);

            Console.ReadLine();
        }
        private static void ShowOrderedByModel(ISportShoeService service)
        {
            Console.Clear();

            Console.WriteLine("SHOES ORDERED BY MODEL");
            Console.WriteLine();

            var result = service.OrderByModel();

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
                return;
            }

            ShowSportShoes(result.Value!);

            Console.ReadLine();
        }

        private static void FilterBySize(ISportShoeService service, ISizeService sizeService)
        {
            Console.Clear();

            Console.WriteLine("FILTER BY SIZE");
            Console.WriteLine();

            ShowSizes(sizeService);

            Console.WriteLine();

            Console.Write("Select Size Id: ");

            int sizeId = int.Parse(
                Console.ReadLine()!);

            var result =
                service.GetBySize(sizeId);

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
                return;
            }

            ShowSportShoes(result.Value!);

            Console.ReadLine();
        }
        private static void FilterBySport(ISportShoeService service, ISportService sportService)
        {
            Console.Clear();

            Console.WriteLine("FILTER BY SPORT");
            Console.WriteLine();

            ShowSports(sportService);

            Console.WriteLine();

            Console.Write("Select Sport Id: ");

            int sportId = int.Parse(Console.ReadLine()!);

            var result = service.GetBySport(sportId);

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
                return;
            }

            ShowSportShoes(result.Value!);

            Console.ReadLine();
        }

        private static void FilterByBrand(ISportShoeService service, IBrandService brandService)
        {
            Console.Clear();

            Console.WriteLine("FILTER BY BRAND");
            Console.WriteLine();

            ShowBrands(brandService);

            Console.WriteLine();

            Console.Write("Select Brand Id: ");

            int brandId = int.Parse(Console.ReadLine()!);

            var result = service.GetByBrand(brandId);

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
                return;
            }

            ShowSportShoes(result.Value!);

            Console.ReadLine();
        }



        private static void SportShoeDetails(ISportShoeService service)
        {
            Console.Clear();

            ListSportShoes(service);

            Console.WriteLine();

            Console.Write("Select Sport Shoe Id: ");

            int id = int.Parse(Console.ReadLine()!);

            var result = service.GetDetails(id);

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
                return;
            }

            var shoe = result.Value!;

            Console.WriteLine();
            Console.WriteLine($"Model: {shoe.Model}");

            Console.WriteLine($"Brand: {shoe.BrandName}");

            Console.WriteLine($"Sport: {shoe.SportName}");

            Console.WriteLine($"Size: {shoe.SizeNumber}");

            Console.WriteLine($"Price: {shoe.Price}");

            Console.ReadLine();
        }

        private static void DeleteSportShoe(ISportShoeService service)
        {
            Console.Clear();

            ListSportShoes(service);

            Console.WriteLine();

            Console.Write("Select Id Sport Shoe : ");

            int id = int.Parse(
                Console.ReadLine()!);

            var result = service.Delete(id);

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine(
                    "Deleted correctly Shoee");
            }
            Console.ReadLine();
        }

        private static void UpdateSportShoe(ISportShoeService service, IBrandService brandService, ISizeService sizeService, ISportService sportService)
        {
            Console.Clear();
            ListSportShoes(service);
            Console.Write("Select Id Sport Shoe : ");
            int id = int.Parse(Console.ReadLine()!);

            var resultDto = service.GetForUpdate(id);

            if (resultDto.IsFailure)
            {
                ShowErrors(resultDto.Errors);
                return;
            }

            var dto = resultDto.Value!;

            Console.Write($"Model ({dto.Model}): ");

            var model = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(model))
            {
                dto.Model = model;
            }

            Console.Write($"Price ({dto.Price}): ");

            if (decimal.TryParse(
                Console.ReadLine(),
                out decimal price))
            {
                dto.Price = price;
            }

            var result = service.Update(dto);

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Updated correctly Shoe!!");
            }
            Console.ReadLine();
        }

        private static void AddSportShoe(ISportShoeService service, IBrandService brandService, ISizeService sizeService, ISportService sportService)
        {
            Console.Clear();
            Console.WriteLine("Add New Shoe");

            var dto = new SportShoeCreateDto();

            Console.Write("Add The Model: ");
            dto.Model = Console.ReadLine()!;

            Console.Write("Add The Price: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.WriteLine("Invalid price! try again.");
                return;
            }
            dto.Price = price;




            Console.WriteLine("GENRES");
            var genreResult = service.GetGenres();
            if (genreResult.IsSuccess)
            {
                foreach (var genre in genreResult.Value!)
                {
                    Console.WriteLine($"{genre.GenreId} - {genre.GenreName}");
                }
            }
            Console.Write("Select Gender ID: ");
            dto.GenreId = int.Parse(Console.ReadLine()!);


            Console.WriteLine("BRANDS");
            var brandResult = brandService.GetAll();
            if (brandResult.IsSuccess)
            {
                foreach (var brand in brandResult.Value!)
                {
                    Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
                }
            }
            Console.Write("Select Brand ID: ");
            dto.BrandId = int.Parse(Console.ReadLine()!);


            Console.WriteLine("BRANDS");
            var sizeResult = sizeService.GetAll();
            if (sizeResult.IsSuccess)
            {
                foreach (var size in sizeResult.Value!)
                {
                    Console.WriteLine($"{size.SizeId} | {size.Number}");
                }
            }
            Console.Write("Select Size ID: ");
            dto.SizeId = int.Parse(Console.ReadLine()!);

            Console.Write("Description: ");
            dto.Description = Console.ReadLine()!;


            Console.WriteLine("SPORTS");
            var sportResult = sportService.GetAll();
            if (sportResult.IsSuccess)
            {
                foreach (var sport in sportResult.Value!)
                {
                    Console.WriteLine($"{sport.SportId} | {sport.SportName}");
                }
            }
            Console.Write("Select Sport ID: ");
            dto.SportId = int.Parse(Console.ReadLine()!);


            var result = service.Add(dto);

            if (result.IsFailure)
            {

                ShowErrors(result.Errors);
            }
            else
            {
                Console.WriteLine("Shoe successfully added!");
            }

            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        private static void ListSportShoes(ISportShoeService service)
        {
            var result = service.GetAll();

            if (result.IsFailure)
            {
                ShowErrors(result.Errors);
                return;
            }

            ShowSportShoes(result.Value!);

            Console.WriteLine();
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        private static void ShowSportShoes(List<SportShoeListDto> sportShoe)
        {
            Console.Clear();

            Console.WriteLine(
                $"{"ID",-5}" +
                $"{"MODEL",-25}" +
                $"{"BRAND",-18}" +
                $"{"SPORT",-18}" +
                $"{"SIZE",-8}" +
                $"{"PRICE",-12}");

            foreach (var shoe in sportShoe)
            {
                Console.WriteLine(
                    $"{shoe.SportShoeId,-5}" +
                    $"{shoe.Model,-25}" +
                    $"{shoe.BrandName,-18}" +
                    $"{shoe.SportName,-18}" +
                    $"{shoe.SizeNumber,-8}" +
                    $"{shoe.Price,-12:C}");
            }
        }

        private static void SizesMenu()
        {
            using (var scoped = provider.CreateScope())
            {
                var service = scoped.ServiceProvider.GetRequiredService<ISizeService>();
                do
                {
                    Console.Clear();
                    Console.WriteLine("== SIZES! ==");
                    Console.WriteLine("1. List of Sizes");
                    Console.WriteLine("2. Update Size");
                    Console.WriteLine("0. Back to main Menu");
                    Console.Write("Select an option: ");
                    var option = Console.ReadLine();
                    switch (option)
                    {
                        case "1":
                            ListSizes(service);
                            break;
                        case "2":
                            UpdateSizes(service);
                            break;
                        case "0":
                            Console.WriteLine("Existing..");
                            return;
                        default:
                            break;
                    }
                } while (true);

            }
        }

        private static void UpdateSizes(ISizeService service)
        {
            Console.Clear();
            Console.WriteLine("Update a Size: ");
            ShowSizes(service);
            Console.WriteLine("Select the Id of the size to update: ");

            var sizeId = int.Parse(Console.ReadLine()!);

            var sizeResult = service.GetForUpdate(sizeId);
            if (sizeResult.IsFailure)
            {
                ShowErrors(sizeResult.Errors);

                return;
            }
            var sizeToUpdate = sizeResult.Value;
            Console.WriteLine($"Size to Update: {sizeToUpdate!.Number}");
            Console.Write("New Size (ENTER to keep the same): ");
            var inputSize = Console.ReadLine();
            var newSize = !string
                .IsNullOrWhiteSpace(inputSize)
                ? decimal.Parse(inputSize) : sizeToUpdate.Number;
            Console.Write("Confirm the changes? (y/n): ");
            var response = Console.ReadLine();
            if (response!.ToLower() == "y")
            {
                sizeToUpdate.Number = newSize;

                var result = service.Update(sizeToUpdate);
                if (!result.IsSuccess)
                {
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine(error);
                    }
                }
                else
                {
                    Console.WriteLine("Size successfully updated!!");
                }
            }
            else
            {
                Console.WriteLine("Cancelled by user!!");
            }
            Console.WriteLine("Key to continue.");
            Console.ReadLine();
        }

        private static void ListSizes(ISizeService service)
        {
            Console.Clear();
            Console.WriteLine("List of Sizes");
            ShowSizes(service);
            Console.WriteLine("Press any key to continue");
            Console.ReadLine();
        }

        private static void ShowSizes(ISizeService service)
        {
            var sizesResult = service.GetAll();
            if (sizesResult.IsFailure)
            {
                ShowErrors(sizesResult.Errors);
                return;
            }
            var sizes = sizesResult.Value;
            foreach (var size in sizes!)
            {
                Console.WriteLine($"ID:{size.SizeId,4} Size:{size.Number,-20}");
            }
        }

        private static void SportsMenu()
        {
            using (var scoped = provider.CreateScope())
            {
                var service = scoped.ServiceProvider.GetRequiredService<ISportService>();
                do
                {
                    Console.Clear();
                    Console.WriteLine("== Sports! ==");
                    Console.WriteLine("1. List of Sports");
                    Console.WriteLine("2. Add Sport");
                    Console.WriteLine("3. Update Sport");
                    Console.WriteLine("4. Delete Sport");
                    Console.WriteLine("0. Back to main Menu");
                    Console.Write("Select an option: ");
                    var option = Console.ReadLine();
                    switch (option)
                    {
                        case "1":
                            ListSports(service);
                            break;
                        case "2":
                            AddSports(service);
                            break;
                        case "3":
                            UpdateSports(service);
                            break;
                        case "4":
                            DeleteSports(service);
                            break;
                        case "0":
                            Console.WriteLine("Existing..");
                            return;
                        default:
                            break;
                    }
                } while (true);

            }
        }

        private static void DeleteSports(ISportService service)
        {
            Console.Clear();
            Console.WriteLine("Delete a Sport: ");
            Console.WriteLine("List of Available Sports");
            ShowSports(service);

            Console.Write("Select the Id of the sport to delete: ");
            var sportId = int.Parse(Console.ReadLine()!);

            var sportResult = service.GetById(sportId);
            if (sportResult.IsFailure)
            {
                ShowErrors(sportResult.Errors);
                return;
            }
            var sportToDelete = sportResult.Value;
            Console.Write($"Are you sure to delete {sportToDelete!.SportName} (y/n)?");
            var response = Console.ReadLine();
            if (response!.ToLower() == "y")
            {
                var result = service.Delete(sportToDelete.SportId);
                if (!result.IsFailure)
                {
                    ShowErrors(result.Errors);
                }
                else
                {
                    Console.WriteLine("Sport successfully deleted!!");
                }
            }
            else
            {
                Console.WriteLine("Cancelled by user!!");
            }

            Console.WriteLine("Key to continue.");
            Console.ReadLine();
        }

        private static void UpdateSports(ISportService service)
        {
            Console.Clear();
            Console.WriteLine("Update a Sport: ");
            ShowSport(service);
            Console.WriteLine("Select the Id of the sport to update: ");

            var sportId = int.Parse(Console.ReadLine()!);

            var sportResult = service.GetForUpdate(sportId);
            if (sportResult.IsFailure)
            {
                ShowErrors(sportResult.Errors);
                return;
            }
            var sportToUpdate = sportResult.Value;
            Console.WriteLine($"Sport to Update: {sportToUpdate!.SportName}");
            Console.Write("New Sport Name (ENTER to keep the same): ");
            var inputSportName = Console.ReadLine();
            var newSportName = !string
                .IsNullOrWhiteSpace(inputSportName)
                ? inputSportName : sportToUpdate.SportName;
            Console.Write("Confirm the changes? (y/n): ");
            var response = Console.ReadLine();
            if (response!.ToLower() == "y")
            {
                sportToUpdate.SportName = newSportName;

                var result = service.Update(sportToUpdate);
                if (!result.IsSuccess)
                {
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine(error);
                    }
                }
                else
                {
                    Console.WriteLine("Sport successfully updated!!");
                }
            }
            else
            {
                Console.WriteLine("Cancelled by user!!");
            }
            Console.WriteLine("Key to continue.");
            Console.ReadLine();
        }

        private static void ShowSport(ISportService service)
        {
            var sportsResult = service.GetAll();
            if (sportsResult.IsFailure)
            {
                ShowErrors(sportsResult.Errors);
                return;
            }
            var sports = sportsResult.Value;
            foreach (var sport in sports!)
            {
                Console.WriteLine($"ID:{sport.SportId,4} Sport:{sport.SportName,-20}");
            }
        }

        private static void AddSports(ISportService service)
        {
            Console.Clear();
            Console.WriteLine("Add a new Sport: ");
            Console.WriteLine("The name of the sport: ");
            var sportName = Console.ReadLine();

            var sportDto = new SportCreateDto
            {
                SportName = sportName!
            };
            var result = service.Add(sportDto);
            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"Error: {error}");
                }
            }
            else
            {
                Console.WriteLine("Sport added successfully!! ");
            }
            Console.WriteLine("Press any key to continue.");
            Console.ReadLine();

        }

        private static void ListSports(ISportService service)
        {
            Console.Clear();
            Console.WriteLine("List of Sports");
            ShowSports(service);
            Console.WriteLine("Press any key to continue");
            Console.ReadLine();
        }

        private static void ShowSports(ISportService service)
        {
            var sportsResult = service.GetAll();
            if (sportsResult.IsFailure)
            {
                ShowErrors(sportsResult.Errors);
                return;
            }
            var sports = sportsResult.Value;
            foreach (var sport in sports!)
            {
                Console.WriteLine($"ID:{sport.SportId,4} Sport:{sport.SportName,-20}");
            }

        }

        private static void BrandsMenu()
        {
            using (var scoped = provider.CreateScope())
            {
                var service = scoped.ServiceProvider.GetRequiredService<IBrandService>();
                do
                {
                    Console.Clear();
                    Console.WriteLine("== Brands ==");
                    Console.WriteLine("1. List of Brands");
                    Console.WriteLine("2. Add Brand");
                    Console.WriteLine("3. Update Brand");
                    Console.WriteLine("4. Delete Brand");

                    Console.WriteLine("0. Back to main Menu");
                    Console.Write("Select an option: ");
                    var option = Console.ReadLine();
                    switch (option)
                    {
                        case "1":
                            ListBrands(service);
                            break;
                        case "2":
                            AddBrands(service);
                            break;
                        case "3":
                            UpdateBrands(service);
                            break;
                        case "4":
                            DeleteBrands(service);
                            break;
                        case "0":
                            Console.WriteLine("Existing..");
                            return;
                        default:
                            break;
                    }
                } while (true);

            }
        }

        private static void DeleteBrands(IBrandService service)
        {
            Console.Clear();
            Console.WriteLine("Delete a Brand: ");
            Console.WriteLine("List of Available Brands");
            ShowBrands(service);

            Console.Write("Select the Id of the brand to delete: ");
            var brandId = int.Parse(Console.ReadLine()!);

            var brandResult = service.GetById(brandId);
            if (brandResult.IsFailure)
            {
                ShowErrors(brandResult.Errors);
                return;
            }
            var brandToDelete = brandResult.Value;
            Console.Write($"Are you sure to delete {brandToDelete!.BrandName} (y/n)?");
            var response = Console.ReadLine();
            if (response!.ToLower() == "y")
            {
                var result = service.Delete(brandToDelete.BrandId);
                if (!result.IsFailure)
                {
                    ShowErrors(result.Errors);
                }
                else
                {
                    Console.WriteLine("Brand successfully deleted!!");
                }
            }
            else
            {
                Console.WriteLine("Cancelled by user!!");
            }

            Console.WriteLine("Key to continue.");
            Console.ReadLine();
        }



        private static void UpdateBrands(IBrandService service)
        {
            Console.Clear();
            Console.WriteLine("Update a Brand: ");
            ShowBrands(service);
            Console.WriteLine("Select the Id of the brand to update: ");

            var brandId = int.Parse(Console.ReadLine()!);

            var brandResult = service.GetForUpdate(brandId);
            if (brandResult.IsFailure)
            {
                ShowErrors(brandResult.Errors);
                return;
            }
            var brandToUpdate = brandResult.Value;
            Console.WriteLine($"Brand to Update: {brandToUpdate!.BrandName}");
            Console.Write("New Brand Name (ENTER to keep the same): ");
            var inputBrandName = Console.ReadLine();
            var newBrandName = !string
                .IsNullOrWhiteSpace(inputBrandName)
                ? inputBrandName : brandToUpdate.BrandName;
            Console.Write("Confirm the changes? (y/n): ");
            var response = Console.ReadLine();
            if (response!.ToLower() == "y")
            {
                brandToUpdate.BrandName = newBrandName;

                var result = service.Update(brandToUpdate);
                if (!result.IsSuccess)
                {
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine(error);
                    }
                }
                else
                {
                    Console.WriteLine("Brand successfully updated!!");
                }
            }
            else
            {
                Console.WriteLine("Cancelled by user!!");
            }
            Console.WriteLine("Key to continue.");
            Console.ReadLine();
        }




        private static void AddBrands(IBrandService service)
        {
            Console.Clear();
            Console.WriteLine("Add a new Brand: ");
            Console.WriteLine("The name of the brand: ");
            var brandName = Console.ReadLine();

            var brandDto = new BrandCreateDto
            {
                BrandName = brandName!
            };
            var result = service.Add(brandDto);
            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"Error: {error}");
                }
            }
            else
            {
                Console.WriteLine("Brand added successfully!! ");
            }
            Console.WriteLine("Press any key to continue.");
            Console.ReadLine();

        }



        private static void ListBrands(IBrandService service)
        {
            Console.Clear();
            Console.WriteLine("List of Brands: ");
            ShowBrands(service);
            Console.WriteLine("Press any key to continue...");
            Console.ReadLine();
        }

        private static void ShowBrands(IBrandService service)
        {
            var brandsResult = service.GetAll();
            if (brandsResult.IsFailure)
            {
                ShowErrors(brandsResult.Errors);
                return;
            }
            var brands = brandsResult.Value;
            foreach (var brand in brands!)
            {
                Console.WriteLine($"ID:{brand.BrandId,4} Brand:{brand.BrandName,-30}");
            }
        }

        private static void ShowErrors(List<string> errors)
        {
            foreach (var error in errors)
            {
                Console.WriteLine(error);
            }
            Console.WriteLine("Press any key to continue...");
        }
    }
}


